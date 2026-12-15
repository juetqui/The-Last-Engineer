# Sistema de diálogos

Diálogos por zonas (triggers) con efecto máquina de escribir, cola por prioridad y bloqueo de
movimiento opcional. Pensado para que Level Design cree y ubique diálogos **sin tocar código**.

---

## 1. Arquitectura

```
 DialogueData (SO, solo lectura)          InputManager (PlayerInputs)
        │  lo referencia                         │ UI/Click
        ▼                                        ▼
 DialogueTrigger ──Request(DialogueRequest)──► DialogueManager ──ShowLine/Open/Close──► DialogueUI
  (zona + estado      ◄──Started / Ended────     (estado global,                          │
   de runtime)                                    cola, input)                             ▼
                                                     │                             DialogueTypewriter
                                                     │ SetMovementBlocked(bool)    (TMP + audio)
                                                     ▼
                                     IDialogueMovementBlocker
                                     └ DialogueMovementBlockRelay ──UnityEvent<bool>──► PlayerController.SetDialogueCanMove
```

| Pieza | Responsabilidad | Por qué existe |
|---|---|---|
| `DialogueLine` | Datos de una línea (nombre, texto, retrato, sonido, velocidad, espera, modo). | Pedido. |
| `DialogueData` | ScriptableObject con la lista de líneas. Sin estado mutable. | Pedido. Reutilizable en N triggers/escenas. |
| `DialogueRequest` | "Pedido" de reproducción: datos + prioridad + bloqueo + callbacks. | Separa el estado de runtime del asset; el trigger lo reutiliza (cero basura). Permite pedir diálogos desde código. |
| `DialogueTrigger` | Detecta al Player, uso único, cooldown, delay, salida, UnityEvents. | Pedido. |
| `DialogueManager` | Un diálogo a la vez: arranca, secuencia, avanza, cancela, cola, prioridades, input, eventos. | Pedido. |
| `DialogueUI` | Vista: nombre, retrato, indicador, fade con CanvasGroup. | Pedido. No conoce triggers ni input. |
| `DialogueTypewriter` | Escritura con `maxVisibleCharacters`, pausas de puntuación, sonido con pitch aleatorio. | Separado de la UI (SRP): es reutilizable en carteles, terminales, etc. |
| `IDialogueMovementBlocker` + `DialogueMovementBlockRelay` | Bloqueo de movimiento sin depender del Player. | El relay se conecta por Inspector a `PlayerController.SetDialogueCanMove`, que además cambia el mapa Player por el de UI. |
| `DialoguePlayerMarker` | Marca la raíz del Player. | El Player del proyecto es *Untagged*: el tag no sirve. |
| `Rules/` (`Dialogue.Rules.asmdef`) | Lógica pura: arbitraje de conflictos, cola prioridad+FIFO, timing del typewriter, cooldown. | Convención del repo: reglas testeables en EditMode sin escena. |
| `Editor/DialogueSystemCreator` | Menú que crea Manager + UI ya cableados. | Evita armar 10 objetos a mano. |

**Design:** sin patrones extra — un Manager por escena con `Instance` (mismo enfoque que
`InputManager`/`PlayerController`), comunicación por C# events + UnityEvents, y una única interfaz
(`IDialogueMovementBlocker`) porque es el punto de integración con un sistema externo.

### Flujo de una línea

1. `ShowLine` → el Typewriter asigna el texto **una vez**, `maxVisibleCharacters = 0`, y revela.
2. Input mientras escribe → `Complete()` (muestra todo, no avanza).
3. Terminada la escritura, según el *Advance Mode* del `DialogueData` (vale para todas sus líneas):
   - **Automatic**: espera `Delay Before Advance` (adelantable con input si *Allow Skipping Automatic Lines*).
   - **Manual**: espera `Delay Before Advance` sin aceptar input, muestra el indicador y espera input.
4. Sin más líneas → `Completed`, se libera el movimiento, se arranca el siguiente de la cola o se hace fade out.

---

## 2. Scripts

| Archivo | Assembly |
|---|---|
| `Data/DialogueLine.cs`, `Data/DialogueData.cs` | Assembly-CSharp |
| `Runtime/DialogueManager.cs`, `DialogueTrigger.cs`, `DialogueRequest.cs`, `DialogueEnums.cs`, `IDialogueMovementBlocker.cs`, `DialogueMovementBlockRelay.cs`, `DialoguePlayerMarker.cs` | Assembly-CSharp |
| `UI/DialogueUI.cs`, `UI/DialogueTypewriter.cs` | Assembly-CSharp |
| `Rules/*.cs` | `Dialogue.Rules` (auto-referenciado) |
| `Editor/DialogueSystemCreator.cs` | Assembly-CSharp-Editor |
| `Assets/Tests/EditMode/DialogueRulesTests.cs` | `Glitch.Rules.Tests` (se le agregó la referencia a `Dialogue.Rules`) |

Todo vive en el namespace `DialogueSystem`.

---

## 3. Carpetas

```
Assets/Scripts/Dialogue/
├── Data/          DialogueLine, DialogueData
├── Runtime/       Manager, Trigger, Request, enums, bloqueo de movimiento, marker
├── UI/            DialogueUI, DialogueTypewriter
├── Rules/         Lógica pura + Dialogue.Rules.asmdef
├── Editor/        DialogueSystemCreator (menú)
├── Examples/      DLG_Example_Tutorial.asset
└── README.md
```

Para el contenido de cada nivel se recomienda:

```
Assets/Scriptable Objects/Dialogues/
├── Tutorial/      DLG_TUT_Movement, DLG_TUT_Nodes...
├── Level01/       DLG_L01_Intro, DLG_L01_Door...
└── Shared/        DLG_Generic_Locked...
Assets/Art/UI/Dialogue/   retratos, marco, indicador
Assets/Audio/UI/Dialogue/ sonidos de tipeo
```

Convención de nombres: `DLG_<Zona>_<Descripción>`.

---

## 4. Jerarquía de la UI

La crea el menú **GameObject › Dialogue › Dialogue System (Manager + UI)**:

```
DialogueSystem                    DialogueManager
└── DialogueCanvas                Canvas (Overlay, sort 50) · CanvasScaler (1920x1080, match 0.5)
    │                             AudioSource (2D, sin Play On Awake) · DialogueUI
    └── DialoguePanel             RectTransform (abajo, 64% del ancho) · Image · CanvasGroup
        │                         HorizontalLayoutGroup
        ├── Portrait              Image (Preserve Aspect) · LayoutElement 160x160   [inactivo]
        ├── Content               VerticalLayoutGroup · LayoutElement (flexible)
        │   ├── SpeakerName       TextMeshProUGUI (bold, amarillo)
        │   └── DialogueText      TextMeshProUGUI · LayoutElement · DialogueTypewriter
        └── AdvanceIndicator      Image (rombo) · LayoutElement (Ignore Layout)       [inactivo]
```

Reglas: ningún gráfico es *Raycast Target* y el CanvasGroup no bloquea raycasts, así el panel no
interfiere con el juego ni con otros menús. No hace falta `GraphicRaycaster`.
El retrato y la placa del nombre se ocultan solos cuando la línea no los tiene; el layout se reacomoda.

---

## 5. Puesta en marcha (paso a paso)

1. Volver a Unity y esperar la compilación.
2. En la escena del nivel: **GameObject › Dialogue › Dialogue System (Manager + UI)**.
   La escena necesita un `InputManager` (viene en `NEW Player.prefab`): de ahí sale el input de avance.
   Recomendado: convertirlo en prefab (`Assets/Prefabs/UI/DialogueSystem.prefab`) y ponerlo en cada escena.
3. Asignar un sonido en `DialogueText › DialogueTypewriter › Default Typing Sound` y, si se usa el
   AudioMixer, el *Output* del AudioSource de `DialogueCanvas` al grupo de UI/SFX.
4. Abrir el prefab `Assets/Prefabs/Level/NEW Player.prefab` y en la raíz agregar:
   - `DialoguePlayerMarker`.
   - `DialogueMovementBlockRelay` → en *On Can Move Changed (Boolean)* `+`, arrastrar la raíz del
     Player, elegir **PlayerController › Dynamic bool › SetDialogueCanMove**.
5. Crear diálogos: Project › clic derecho › **Create › Dialogue › Dialogue Data**.
6. Crear zonas: GameObject vacío › `Box Collider` (*Is Trigger*) › `DialogueTrigger` › asignar el
   diálogo. El gizmo celeste muestra el área (gris cuando ya se usó).
   Solo cuentan los colliders sólidos del Player: sus triggers (rangos de detección) se ignoran.
7. Play.

---

## 6. Input System

Las líneas se pasan con **UI/Click** de `PlayerInputs` (click izquierdo, gamepad South), leída de
`InputManager.click`.

- Mientras un diálogo retiene al Player, `PlayerController.SetDialogueCanMove` apaga el mapa **Player**
  y enciende el de **UI**: no hay movimiento, cámara, dash, interacción ni Set/Take. Al terminar vuelve
  el mapa Player. Es el mismo cambio que usa la limpieza del reactor.
- Un diálogo **Manual siempre retiene al Player**, aunque *Block Player Movement* esté apagado: sin el
  mapa de UI no habría forma de pasarlo. Esa opción solo cuenta en diálogos Automatic.
- Por eso el `DialogueMovementBlockRelay` del Player es obligatorio para los diálogos Manual.
- Los Automatic que no retienen al Player no se pueden adelantar con input.
- El menú de pausa también escucha UI/Pause, así que se puede pausar durante un diálogo.
- *Input Grace Time* (0.15 s) ignora el input justo al empezar un diálogo.

---

## 7. Ejemplo de DialogueData

`Examples/DLG_Example_Tutorial.asset` (*Advance Mode*: Manual, uno solo para todo el diálogo):

| # | Speaker | Texto | Speed | Delay |
|---|---|---|---|---|
| 0 | ARIA | Sistema en línea. Bienvenido, ingeniero. | 0 (default) | 0.2 |
| 1 | ARIA | Los `<color=#FFD54F>nodos</color>` transportan carga. Levantá uno y llevalo hasta una `<b>conexión</b>` para abrir la puerta. | 0 | 0.2 |
| 2 | ARIA | Podés seguir moviéndote mientras hablo... | 25 | 0.2 |
| 3 | *(vacío)* | `<i>[Conexión detectada en el sector 2]</i>` | 60 | 0.2 |

- *Speed 0* = velocidad por defecto del Typewriter (40 cps).
- *Delay* en Manual = tiempo mínimo antes de aceptar el input (evita saltear por accidente); con
  valores altos el botón parece no responder. En Automatic = tiempo que la línea queda en pantalla.
- Línea sin speaker → la placa del nombre se oculta (útil para mensajes del sistema).

---

## 8. Ejemplo de trigger

**Tutorial de nodos** (se muestra una vez, cancela si te vas):

| Campo | Valor |
|---|---|
| Dialogue | `DLG_Example_Tutorial` |
| Priority | 0 |
| Activate On Enter | ✔ |
| Play Once | ✔ |
| Consume Only When Completed | ✔ (si se va antes de terminar, se repite al volver) |
| Cooldown | 2 |
| Start Delay | 0.3 |
| Detection Mode | Marker |
| On Player Exit | Cancel |
| Block Player Movement | ✘ (es Manual: retiene al jugador igual) |
| On Dialogue Completed | `PuzzleHint.SetActive(true)` |

**Alerta de historia** (interrumpe tutoriales, bloquea al jugador):
Priority `10`, Play Once ✔, On Player Exit `Continue`, Block Player Movement ✔, y en el Manager
*Conflict Policy* = `Interrupt If Higher Priority` con *Queue When Not Interrupting* ✔.

**Activación manual** (sin zona): *Activate On Enter* ✘ y llamar `DialogueTrigger.Play()` desde
cualquier UnityEvent (ej. al abrir una puerta o al conectar un nodo).

---

## 9. Conectar con otros sistemas

**Sin código (UnityEvents del trigger):** *On Dialogue Started / Completed / Cancelled* → activar
objetos, abrir puertas, iniciar un Timeline (`PlayableDirector.Play`), encender luces, llamar
`DialogueTrigger.Play()` de otro trigger para encadenar diálogos.

**Desde código (eventos globales del Manager):**

```csharp
using DialogueSystem;
using UnityEngine;

public class DialogueHudHider : MonoBehaviour
{
    [SerializeField] private CanvasGroup _hud;

    private DialogueManager _manager;

    private void Start()
    {
        _manager = DialogueManager.Instance;
        if (_manager == null) return;
        _manager.DialogueStarted += OnStarted;
        _manager.DialogueEnded += OnEnded;
    }

    private void OnDestroy()
    {
        if (_manager == null) return;
        _manager.DialogueStarted -= OnStarted;
        _manager.DialogueEnded -= OnEnded;
    }

    private void OnStarted(DialogueRequest request) => _hud.alpha = 0f;
    private void OnEnded(DialogueRequest request, DialogueEndReason reason) => _hud.alpha = 1f;
}
```

Eventos disponibles: `DialogueStarted`, `LineStarted(request, index, line)`, `LineTyped(request, index)`,
`DialogueEnded(request, reason)`, `MovementBlockChanged(bool)`.

**Pedir un diálogo desde código** (ej. al morir 3 veces en un puzzle):

```csharp
private DialogueRequest _hint;

private void Awake() => _hint = new DialogueRequest(_hintDialogue, priority: 5, blockMovement: false, source: this);

private void ShowHint()
{
    if (DialogueManager.Instance != null) DialogueManager.Instance.Request(_hint);
}
```

Reutilizar el mismo `DialogueRequest` evita basura y evita duplicados (el Manager ignora un pedido
que ya está activo o en cola).

**Bloqueo de movimiento con otro controlador:** implementar `IDialogueMovementBlocker` y llamar
`DialogueManager.Instance.RegisterMovementBlocker(this)` en `Start` /
`UnregisterMovementBlocker(this)` en `OnDestroy`, o usar el relay con UnityEvents.

---

## 10. Casos de prueba

Automáticos (EditMode, `DialogueRulesTests`): política de conflictos, orden prioridad+FIFO, cola
llena/duplicados, timing de puntuación, sonido en espacios, uso único y cooldown.
Correr en **Window › General › Test Runner › EditMode**.

Manuales (Play Mode):

| # | Caso | Pasos | Esperado |
|---|---|---|---|
| 1 | Activación básica | Entrar a un trigger | Fade in, texto se escribe con sonido |
| 2 | Completar | Presionar Advance mientras escribe | Texto completo al instante, no avanza |
| 3 | Avanzar | Presionar Advance con texto completo | Siguiente línea; en la última, fade out |
| 4 | Indicador | Diálogo Manual | El rombo aparece solo al terminar de escribir y pasado el *Delay* |
| 5 | Automáticas | Diálogo Automatic | Cada línea avanza sola tras el delay; sin indicador |
| 6 | Rich Text | Línea con `<color>` y `<b>` | Los tags nunca se ven, el formato se respeta mientras escribe |
| 7 | Sonido | Texto con espacios y `\n` | No suena en espacios ni saltos; el pitch varía |
| 8 | Varios colliders | El Player (CharacterController + Capsule) entra | Una sola activación |
| 9 | Play Once | Entrar, salir, volver | No se repite (o sí, si se canceló y *Consume Only When Completed*) |
| 10 | Cooldown | Trigger repetible, cooldown 3 | No se repite antes de 3 s desde que terminó |
| 11 | Salida con Cancel | Salir a mitad | Se cierra, se invoca *On Dialogue Cancelled*, movimiento liberado |
| 12 | Salida durante Start Delay | Salir antes del delay | Nunca aparece |
| 13 | Cola | Dos triggers solapados, policy Queue | El segundo aparece al terminar el primero |
| 14 | Cola + salida | Salir del 2.º (Cancel) mientras espera en cola | Se quita de la cola sin mostrarse |
| 15 | Interrupción | Policy Interrupt, entrar a uno de prioridad mayor | El actual se corta (*Cancelled* con motivo Interrupted) y arranca el nuevo |
| 16 | Ignore | Policy Ignore, segundo trigger | Se descarta; el trigger vuelve a estar listo |
| 17 | Bloqueo | Diálogo Manual, o Automatic con *Block Player Movement* ✔ | El Player no se mueve; al terminar o cancelar, vuelve a moverse |
| 18 | Input del Player | Avanzar con click izquierdo / South, también la última línea | No dashea, no interactúa, no toma ni pone nodos |
| 19 | Pausa | Abrir el menú de pausa durante un diálogo y cerrarlo | Abre, los clicks del menú no pasan líneas y al cerrar se sigue avanzando el diálogo. Si la pausa usa `Time.timeScale = 0`, el texto se congela y sigue al volver (o sigue escribiendo si el Typewriter usa tiempo no escalado) |
| 20 | Desactivar trigger | Desactivar el GameObject del trigger durante su diálogo | Se cancela, nada queda trabado |
| 21 | Cambio de escena | Cargar otra escena a mitad de diálogo | Sin errores en consola |
| 22 | Datos inválidos | Trigger sin DialogueData o diálogo sin texto | Warning en consola, no se rompe |
| 23 | Sin Manager | Trigger en escena sin DialogueSystem | Error claro en consola, no excepción |
| 24 | Muerte/respawn | Morir dentro de un trigger con Cancel | Al teletransportarse sale del collider y se cancela |
| 25 | Rangos del Player | Acercarse hasta que solo las esferas trigger del Player toquen la zona | No se activa; arranca recién cuando entra el cuerpo |

### Cosas a tener en cuenta
- `PlayerCinematicState` llama `SetCanMove(true)` al terminar una cinemática: si una cinemática
  termina durante un diálogo que bloquea, el Player recupera el movimiento. Evitar solaparlos o
  bloquear desde la cinemática.
- Si el panel se desactiva desde afuera (`SetActive(false)`) el Typewriter se detiene; usar siempre
  el fade del CanvasGroup.
- *Debug › Log State Changes* en el Manager imprime inicio, cola, descarte y fin de cada diálogo.
