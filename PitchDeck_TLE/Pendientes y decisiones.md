# The Last Engineer: pendientes y decisiones

## 1. Antes de exponer

1. Instalar `Alien-Encounters-Regular.ttf` en la computadora de la exposición. La fuente no permite incrustarse en el archivo (su licencia marca "Restricted"). Los textos usan Bahnschrift, que viene con Windows 10 y 11. En Mac o en Google Slides las dos se reemplazan por otras: en ese caso, usar el PDF.
2. Abrir el `.pptx` en PowerPoint y pasarlo completo una vez, con clic en el video de la diapositiva 11.
3. Cargar los videos pendientes (sección 2).

## 2. Recursos audiovisuales pendientes

En cada diapositiva hay un marcador multimedia vacío sobre el marco. Clic en su ícono, o seleccionarlo y usar Insertar > Video, y elegir el archivo. Al insertarlo, el video tapa la textura y la etiqueta. Grabar en 16:9, 1920 x 1080, MP4 (H.264).

| Diapositiva | Clip | Qué tiene que verse | Duración |
|---|---|---|---|
| 7 | Nodo | Se conecta el Nodo y se activa una puerta o plataforma | 6 a 8 s |
| 8 | Casimir Resonance | Choque, carga amarilla, se atraviesa, se retira la energía | 8 a 10 s |
| 9 (grande) | Broglie Distortion | Oscilación A/B y objeto fijo al retirar la energía | 8 a 10 s |
| 9 (chico) | Teletransporte | El ingeniero pasa de una plataforma a otra | 3 a 5 s |
| 10 | Dash de la Backpack | Cruce de un hueco | 3 a 5 s |
| 12 | Puzzle completo | Una sala resuelta combinando mecánicas | 10 a 15 s |
| 11 | Reparación (ya incluido, conviene regrabar) | La limpieza completa, hasta que la máquina funciona | 8 a 12 s |

El clip incluido en la 11 se recortó de `videosGifs/Prueba 1.webm`. Dura 4 segundos y no muestra el final de la limpieza.

**Capturas a renovar:** las viñetas Descubre, Manipula y Resuelve (diapositiva 4) vienen del pitch anterior y miden 426 x 240 píxeles. Se nota al proyectar.

## 3. Información que necesita confirmación

- **Teletransporte:** en el proyecto de Unity requiere el Nodo con energía violeta (`PlatformTeleport.cs`). Confirmar que sea la regla final.
- **Casimir y el jugador:** en el código, el jugador atraviesa un objeto amarillo solo si lleva un Nodo amarillo. El guion lo cuenta así.
- **`background.webp`:** se presenta como imagen del entorno del juego (diapositiva 13). Confirmar que es una captura y no un render promocional.
- **Roles y fotos del equipo:** no figuran porque no estaban en el material.
- **Estado del proyecto:** la diapositiva 21 está oculta. Falta completar los próximos pasos y validar los datos del pitch anterior.
- **Referentes (19):** las columnas se reescribieron sin la trama anterior (el ex compañero, el viaje en el tiempo).
- **Modelo de negocio (20):** está marcado como propuesta sujeta a validación.
- **Escritura de "Matias" y "Julian":** se respetó sin tilde, como en el brief.
- **Ilustración `Gemini_Generated_Image`:** aparece en las diapositivas 5 y 16. Consultar si la escuela pide declarar imágenes generadas con IA.

## 4. Decisiones de diseño

- **Idea rectora:** la amenaza es la herramienta. La plantean las diapositivas 2 y 3, la demuestran las mecánicas y la fija el afiche tipográfico de la 14.
- **El color como código:** cian es energía estable, amarillo es Casimir, violeta es Broglie. Amarillo y violeta no identifican ninguna otra mecánica.
- **Motivos propios:** el Nodo dibujado con formas nativas, las viñetas inclinadas, la trama de semitonos y los paneles de esquina cortada del HUD del juego.
- **De Alice: Asylum** se tomó el principio editorial (imagen dominante, texto integrado, diagrama con emblema central), no su estética ni su densidad.
- **Tipografía:** Alien Encounters no tiene tildes, ñ, ¿ ni ¡. Por eso se usa en títulos que no las necesitan, y los textos con acentos van en Bahnschrift. Algunos títulos del brief se reformularon por esta razón:
  - "¿Qué es The Last Engineer?" pasó a "Rompe las reglas / Repara la realidad"
  - "Una energía que desafía la realidad" pasó a "La realidad deja de obedecer"
  - "Devuelve la vida a la estación" queda como mensaje, bajo el título "Repara la maquinaria"
  - "Un entorno, múltiples posibilidades" pasó a "Un entorno con muchas posibilidades"
  - "Dirección de arte" pasó a "La luz cuenta las reglas"
  - "Una experiencia diferente" pasó a la USP completa, como afiche
- **Arte y gameplay:** las diapositivas 2, 4, 11 y 13 rotulan qué es captura, video o ilustración. La sala de la 12 está marcada como ejemplo conceptual.

## 5. Revisión contra "Sintetización videojuegos.pdf"

| Criterio | Dónde se cumple |
|---|---|
| Logline de gameplay centrado en acciones | 4, texto completo en 18 |
| Logline narrativo sin spoilers | 3, texto completo en 18 |
| Sintetización con género, perspectiva y diferencial | 2, texto completo en 18 |
| Key Features no numeradas, jerárquicas y filtradas, después de generar interés | 5 |
| Sinopsis sin desenlace | Notas de la 3 y diapositiva 18 |
| Participación activa del jugador | Verbos en segunda persona en todo el deck |
| Sin depender de otros juegos | Los referentes aparecen solo en el anexo 19 |
