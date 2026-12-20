# Room Overview Mode (Modo de Observación de Sala)

Vista alternativa Top Down de la sala actual. El jugador queda inmóvil, la cámara hace un blend a una
vista alta y estática que encuadra toda la sala, y con el mismo botón vuelve a la vista isométrica.

## Arquitectura

| Pieza | Tipo | Responsabilidad |
|---|---|---|
| `RoomOverviewController` | MonoBehaviour (1 por escena) | Escucha `ToggleRoomOverview`, valida estados incompatibles, bloquea/libera al jugador, mueve la cámara de observación, controla el blend y las interrupciones. |
| `RoomOverviewConfig` | MonoBehaviour (1 por sala) | Volumen de la sala (detección), encuadre, lente, transición, oclusión y gizmos. El volumen es la unión de sus cajas `RoomOverviewBox` (o una caja única propia si no tiene). |
| `RoomOverviewBox` | MonoBehaviour (1 por caja, en hijos de la sala) | Una caja orientada del volumen; sigue posición, rotación y escala de su transform. Máximo 8 por sala. |
| `RoomOverviewStateMachine` | C# puro (`Camera.Rules`) | Estados `Normal → EnteringOverview → Overview → ExitingOverview` y su timer. Rechaza transiciones simultáneas. |
| `RoomOverviewFramingRules` | C# puro (`Camera.Rules`) | Matemática de encuadre (`OrientedBox`): distancia/orthographic size para que todas las cajas de la sala entren en cuadro; pertenencia, volumen y bounds de la unión. |
| `ShadowsOnlyRendererOverride` | C# puro | Oculta techos poniéndolos en `ShadowsOnly` y restaura su modo original. |
| `RoomOverviewHud` | MonoBehaviour | Fade de un indicador “cómo volver” según el estado. |

Integración con lo existente:

- **Cámaras (Cinemachine 3):** una `CinemachineCamera` dedicada y estática. Al entrar se coloca en el
  shot de la sala y su prioridad sube por encima de la cámara viva (mínimo 15; vivo + 1 si una
  cinemática dejó la de gameplay en 20). Al salir vuelve a 0 y el Brain regresa solo a la cámara de
  gameplay, intacta (nunca se modifica). Duración y curva por sala se aplican con
  `CinemachineCore.GetBlendOverride`, encadenado igual que `RoomCameraSwitcher`.
- **Input:** acción `Player/ToggleRoomOverview`. El jugador se bloquea con
  `InputHandler.AddGameplayBlocker(owner)` (set por dueño), no con `SetCanMove` ni `DisableInputs`,
  que son flags únicos compartidos que cinemáticas, diálogo y respawn reactivan sin condición. Los
  action maps no se tocan, así que el toggle sigue habilitado durante el modo.
- **Habitaciones:** no existe un sistema de salas (los triggers de confiners se eliminaron el
  2026-12-01). Cada `RoomOverviewConfig` se registra al habilitarse y al presionar el botón se busca
  la sala con alguna caja que contiene al jugador (la de menor volumen sumado si hay solapamiento).
  Sin búsquedas por frame.
- **Tiempo:** nunca se usa `Time.timeScale`. El timer usa el mismo reloj que el Brain, así que en
  pausa (timeScale 0) la transición se congela junto con el blend.

## Compatibilidad

| Sistema | Comportamiento |
|---|---|
| Movimiento / dash / interact / set / take | Bloqueados por el gameplay blocker. Al bloquear se cancela cualquier hold de Interact en curso. |
| Teleport / disolución / estado cinemático | No se puede entrar; si aparecen durante el modo, vuelve con blend. |
| Diálogo que bloquea movimiento | No se puede entrar; si empieza durante el modo, vuelve con blend. No se toca `SetCanMove`. |
| Inspección / ReactorCleaning | Cambian el action map a UI y/o `SetCanMove(false)`: el toggle no llega o el modo sale solo. |
| Pausa | El map PauseUI deshabilita el toggle; timeScale 0 congela la transición. |
| Muerte | `OnDied` → corte inmediato a la cámara de gameplay (el respawn pan sigue igual). |
| Cambio de escena | `LevelLoader.OnLoading` y `OnDisable` → restauración inmediata (jugador, techos, cámara). |
| Animaciones | Con input cero el jugador queda en idle; su posición y rotación no cambian. |
| Aire / dash | No se puede entrar si no está en el piso o está dasheando. |

## Configurar el Input System

La acción ya está en `Assets/Scripts/Core/Insfrastructure/Services/Inputs/PlayerInputs.inputactions`:

- Map `Player`, acción `ToggleRoomOverview` (Button).
- `<Gamepad>/buttonNorth` (grupo Gamepad): Triángulo en PlayStation, Y en Xbox.
- `<Keyboard>/q` (grupo Keyboard&Mouse). Tab no se usó porque ya está asignado a `Debug`.

Para cambiar bindings: abrir el asset, seleccionar `ToggleRoomOverview`, editar el binding y
**Save Asset**. El wrapper `PlayerInputs.cs` se regenera solo (Generate C# Class está activo).
El script nunca referencia teclas.

Prompt del HUD: en el asset `InputPromptDatabase` agregar una entrada con acción `RoomOverview` y los
sprites por dispositivo.

## Configurar las cámaras

1. En la escena (o en `CameraContainer.prefab`), crear `GameObject > Cinemachine > Cinemachine Camera`
   y nombrarla `CM Room Overview`.
   - Sin Follow ni LookAt. Position Control y Rotation Control en **None** (la cámara es estática).
   - Priority: **0** (el controlador también la fuerza a 0 en Awake).
   - Lens: Near/Far Clip con alcance suficiente para la altura (ej. Far 500).
2. Crear un GameObject `RoomOverviewController` y agregarle el componente:
   - **Brain:** el `CinemachineBrain` de la cámara principal (vacío = lo busca solo).
   - **Overview Camera:** `CM Room Overview`.
   - **Minimum Priority:** 15 (encima de gameplay 10, debajo de cinemáticas 20).
3. Proyección: por defecto **perspectiva con FOV angosto** (30–45), que se ve casi ortográfica y hace
   blend suave con la cámara isométrica. Para ortográfica real por sala: activar **Lens Mode
   Override** en el `CinemachineBrain`; tener en cuenta que Cinemachine cambia la proyección a mitad
   del blend (hay un salto visible).
4. Indicador (opcional): en el Canvas del HUD, un objeto con `CanvasGroup` + `RoomOverviewHud`
   (asignar el controlador), con un texto “Volver” y una `Image` con `InputPromptIcon` en acción
   `RoomOverview`.

## Configurar cada habitación

1. Crear un GameObject vacío en la sala (`RoomOverview_Sala12`) y agregar `RoomOverviewConfig`.
2. **Room volume:** el volumen es la unión de una o más cajas, que juntas deben cubrir el piso jugable
   y la altura de la sala (los puntos donde puede pararse el jugador). Las cajas cian siempre se ven.
   - **Sala rectangular:** alcanza con `Room Center` y `Room Size` del propio config (sigue la rotación
     y escala del objeto).
   - **Sala con forma compleja (L, T, pasillos en diagonal…):** agregar hijos vacíos con el componente
     `RoomOverviewBox`, uno por caja, y ubicarlos con Move / Rotate / Scale (cada uno rota libre) o con
     su `Center` / `Size`. En cuanto la sala tiene al menos un `RoomOverviewBox` hijo, `Room Center` y
     `Room Size` se ignoran. Para partir de la caja actual: menú contextual del config >
     **Convert Room Box To Child**.
   - Máximo **8 cajas** por sala (los shaders prueban 8 por píxel); las que sobran se ignoran con un
     aviso. Las cajas de un config anidado en la jerarquía pertenecen a ese config, no al de arriba.
   - Las cajas se pueden solapar. Para elegir entre dos salas que contienen al jugador se compara el
     volumen sumado de sus cajas (el solape cuenta doble; solo importa con salas anidadas).
3. **Framing** (con el objeto seleccionado se ven la posición de la cámara, la línea al foco, el
   foco en rojo y el frustum que cubre):
   - `Pitch`: 90 = cenital puro; 70–85 conserva lectura de alturas y paredes.
   - `Yaw` (+ `Yaw Relative To Room`): orientación de la vista.
   - `Focus Point` / `Focus Offset`: centro del encuadre (vacío = centro de los bounds de todas las cajas).
   - `Auto Fit Distance` on: se aleja lo justo para ver todas las cajas (`Padding` agrega margen).
     Off: usa `Height` (altura sobre el foco).
4. **Camera Anchor** (opcional): un GameObject vacío hijo; si se asigna, la cámara toma su posición
   y rotación exactas (ignora Framing). Útil para encuadres a mano: posicionarlo con la vista de
   escena (`GameObject > Align With View`).
5. **Lens:** proyección, FOV u orthographic size (auto-fit o manual).
6. **Transition:** duración de entrada/salida y curva (0–1). Duración 0 = corte.
7. **Occlusion:** arrastrar los renderers de techos/vigas/pisos superiores que tapan la vista. Se
   ocultan sin perder sus sombras y se restauran al salir; no se modifica ningún asset ni material.
8. **Outside the room:** con `Hide Outside Room` activo (por defecto), durante la observación solo se ve
   lo que está dentro de alguna caja cian (más `Outside Margin` alrededor de cada caja, si querés dejar
   visibles las paredes del borde). Las cajas llegan a los shaders como el array global
   `_OverviewBoxesWorldToLocal[8]`; los slots sin usar mapean todo afuera. Funciona en dos capas:
   - **Shaders con el nodo `SG_FloorDither`** (S_Objects, FillerShader, S_Connections, familia Glitch,
     láseres…): recortan por píxel lo que queda fuera de la caja, con un fundido en dither que sigue
     la curva de la transición. Implementado en `FloorDither.hlsl` (`_OverviewBoxWorldToLocal`,
     `_OverviewClip`).
   - **Cualquier otro renderer** (URP Lit, partículas, VFX) cuyos bounds quedan totalmente afuera se
     oculta entero recién cuando la cámara terminó de llegar, y vuelve apenas empieza la salida.
     Mientras tanto la pasada de pantalla completa (abajo) los funde progresivamente a negro, así que
     el cambio no se nota. Sin ese feature instalado, estos objetos aparecen/desaparecen de golpe al
     final/inicio de la transición.
   - **Canvas en World Space** (p. ej. el anillo de `MNT_ReceptorLaser`): misma regla que los
     renderers, según el rect del Canvas, pero se deshabilita el componente `Canvas` y se vuelve a
     habilitar al salir (un Canvas no es un `Renderer` ni escribe profundidad).
   En ambos casos lo de afuera sigue proyectando sombras, así que la iluminación de la sala no cambia.
   Limitación: un objeto con URP Lit que cruza el borde de la caja se ve entero (no se puede recortar
   sin el nodo); para recortarlo, pasarlo a S_Objects.
   - **Fondo (cielo, niebla FOG, todo lo demás):** se funde a `Outside Color` del controlador (negro
     por defecto) con una pasada de pantalla completa. Configuración única en el Editor:
     1. Crear un material: `Create > Material`, nombre `M_RoomOverviewBlackout`, shader
        `Hidden/TheLastEngineer/RoomOverviewBlackout` (`Art-2/Shaders/ShaderScript/S_RoomOverviewBlackout.shader`).
     2. Abrir `Assets/RenderPipeline/TheLastEngineerHQ_Renderer` (el renderer de la calidad Ultra) >
        `Add Renderer Feature` > **Full Screen Pass Renderer Feature**. Nombre: `Room Overview Blackout`.
     3. En el feature: **Pass Material** = `M_RoomOverviewBlackout`, **Injection Point** = *Before
        Rendering Post Processing* (el bloom de la sala se derrama sobre el negro; *After* da un negro
        puro), **Fetch Color Buffer** activado, **Requirements** = *Depth*.
     4. El pipeline `TheLastEngineerHQ` ya tiene *Depth Texture* activado. Si se juega con otra calidad,
        repetir el paso 2-3 en su renderer y activar *Depth Texture* en su pipeline asset.
     Un píxel con geometría se conserva si esa geometría está sobre la planta de la caja (vista desde
     arriba, a cualquier altura); así las salas vecinas nunca se cuelan. Un píxel sin geometría (cielo,
     vacío, o un láser/brillo transparente sobre ellos) se conserva si el rayo de la cámara pasa por la
     planta a media altura de la caja. Las paredes internas se ven del color de su tapa: si es negra,
     parecen franjas negras; eso es arte, no el modo (probarlo con `Outside Color` en rojo).
     Sin el feature, el modo funciona igual pero el fondo queda visible. Fuera del modo el pase es una
     copia simple (costo mínimo de una pasada de pantalla completa).
9. `Overview Available` en off desactiva el modo en esa sala (el botón no hace nada ahí).

Una sala sin config, con tamaño inválido o con el modo desactivado no activa el modo ni bloquea al
jugador. Para diagnosticar, activar `Debug Logs` en el controlador: loguea por qué se ignoró el botón.

## Casos de prueba

Automáticos (EditMode, Test Runner): `RoomOverviewStateMachineTests`, `RoomOverviewFramingRulesTests`.

Manuales (Play Mode):

1. En una sala configurada, presionar Triángulo/Y/Q: la cámara sube con blend y el jugador no se mueve.
2. Con el modo activo, mover stick, dash, interact, set y take: nada ocurre; el personaje queda en idle.
3. Presionar el toggle de nuevo: vuelve con blend; el control vuelve recién al terminar.
4. Presionar repetidamente durante cada transición: se ignora, nunca quedan blends encadenados.
5. Mantener Interact sobre un objeto y entrar al modo: el hold se cancela.
6. Fuera de toda caja, o en una sala con `Overview Available` off: el botón no hace nada.
7. Salas anidadas: dentro de la chica se usa la chica.
8. Saltando, dasheando, en teleport o durante un diálogo que bloquea: no entra.
9. Diálogo que empieza durante el modo: la cámara vuelve sola y el jugador sigue bloqueado por el
   diálogo hasta que termina (no se reactiva el movimiento antes).
10. Pausa durante la transición y durante el modo: se congela; al reanudar continúa y el toggle sigue.
11. Morir durante el modo (láser): corte a la cámara de gameplay, respawn normal.
12. Cambiar de escena desde la pausa durante el modo: la escena nueva arranca con el jugador libre.
13. Techos de la lista: desaparecen en la vista y vuelven al salir, la iluminación no cambia.
14. Gamepad y teclado: el prompt del HUD muestra el glifo correcto.
15. Después de una cinemática (gameplay a prioridad 20): el modo sigue mostrando la vista aérea.
16. Sala en L con dos `RoomOverviewBox` (una rotada): entra desde cualquiera de las dos cajas, encuadra
    ambas, y con `Outside Color` en rojo solo queda rojo lo que está fuera de las dos.
17. Sala sin `RoomOverviewBox` hijos: se comporta igual que antes (usa `Room Center` / `Room Size`).

## Mejoras futuras (fuera de la implementación actual)

- Ocultar los prompts de interacción del HUD durante el modo.
- Paneo/zoom limitado dentro de la vista de observación.
- Resaltar interactuables del puzzle (outline/X-Ray) mientras se observa.
- Detección de oclusión automática (raycasts cámara→interactuables) en lugar de la lista manual.
- Permitir revertir una transición a mitad de camino en vez de ignorar el botón.
- Herramienta de editor: botón “Preview en Game View” y “crear anchor desde la vista actual”.
- Sonido de entrada/salida, suscribiéndose a `StateChanged`.
