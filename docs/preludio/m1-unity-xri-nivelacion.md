# M1 — Nivelación Unity + XRI Simulator

!!! warning "Piloto en construcción"
    Este tutorial es un borrador para revisión. Las escenas del starter y de la solución
    están generadas y los ocho tests automatizados pasan sobre la solución.
    La comprobación interactiva inicial fue reportada como correcta.
    La app de macOS con IL2CPP también fue comprobada.
    El piloto de CI positivo/negativo se validó con un runner temporal en Mac.
    Faltan publicación y revisión docente del tutorial y el flujo de entrega. El módulo aún no está publicado
    como actividad aprobada para estudiantes.

!!! info "Metadatos"
    - **Nivel:** básico
    - **Duración estimada:** 60 minutos, con herramientas y paquetes descargados
    - **Dispositivo:** computador propio con mouse y teclado
    - **Puntos:** 10
    - **Obligatoriedad:** obligatorio
    - **Semana recomendada:** 2 — actividad práctica
    - **Prerrequisitos:** M0 y entorno de Unity preparado

## Objetivo

Configurar una escena XR y comprender cómo sus componentes se conectan para
convertir una entrada en interacción. Al terminar podrás mover el punto de vista
y los controladores simulados, apuntar al cubo y agarrarlo, usando Unity 6 LTS
y XR Interaction Toolkit sin necesitar un visor.

## Conceptos clave

| Concepto | En esta actividad |
|---|---|
| Scene / GameObject | La escena reúne objetos; la jerarquía define sus relaciones |
| Component | Añade comportamiento a un objeto, como Camera o Rigidbody |
| XR Origin | Relaciona las poses de los dispositivos con el espacio del mundo |
| Input Action | Describe una entrada; habilitarla permite que los componentes la lean |
| Interactor / Interactable | El controlador propone interacciones y el cubo las recibe |
| Raycast | Consulta física que determina qué collider encuentra un rayo |
| Rigidbody / Collider | Movimiento físico y forma usada en las colisiones |

Referencias del paquete: [XRI 3.3](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.3/manual/index.html)
y [XR Device Simulator](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.3/manual/xr-device-simulator-overview.html).

## Criterios de aceptación

1. La escena M1 está habilitada para build y contiene un XR Origin con cámara
   seguida mediante Input System y acciones habilitadas.
2. Hay un XR Device Simulator activo y dos controladores con rayos e input de Select.
3. El cubo tiene collider, Rigidbody y XR Grab Interactable compatibles con los rayos.
4. Los tests verifican el raycast, la selección, el seguimiento y la liberación.
5. Demuestras el checkpoint B al ayudante y entregas tu `ai-log.md`.

**M1 no requiere visor real ni cuestionarios de los bloques.**

## Setup

Clona el repositorio privado de tu edición, crea desde `main` la rama
`student/<usuario-github>/m1` y abre `modules/m1/starter/` con Unity
**6000.3.30f1**. Guarda la escena como `Assets/Scenes/M1.unity`.

Para reproducir el entorno desde cero, crea un proyecto 3D con Built-in Render
Pipeline en esa versión del editor, configura **Active Input Handling** como
**Input System Package (New)** y usa las versiones siguientes. El starter ya
incluye los paquetes y samples para dedicar la hora a la configuración.

| Paquete | Versión del piloto |
|---|---|
| XR Interaction Toolkit | 3.3.2 |
| Input System | 1.20.1 |
| XR Core Utilities | 2.6.0 |
| Mathematics | 1.3.3 |
| Shader Graph | 17.3.0 |
| Unity UI | 2.0.0 |
| Unity Test Framework | 1.6.0 |

En Package Manager → XR Interaction Toolkit → Samples, importa **Starter Assets**
y **XR Device Simulator (Legacy)**. Esta actividad usa ese simulador. Las acciones
se encuentran en `Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/`.

Consulta [preparación del entorno](../apendices/setup-entorno.md) y
[licencias](../apendices/licencias.md) si falta alguna herramienta.

## Guía paso a paso

### Paso 1 — Reconocer la escena y los componentes (5 minutos)

Identifica suelo, mesa, cubo y cámara de previsualización. Selecciona el cubo y
observa Transform, Mesh Renderer y Box Collider. Cambia una posición y deshazla
para distinguir un cambio en el Inspector de un cambio de comportamiento.

En C#, una clase define un componente; cada objeto puede tener su propia instancia.
Los componentes propios suelen heredar de `MonoBehaviour`. `Start` sirve para la
inicialización antes del primer frame y `Update` se ejecuta por frame mientras el
componente está activo. `[SerializeField]` permite guardar una referencia o valor
privado y configurarlo en el Inspector. No necesitas escribir un sistema XR nuevo.

### Paso 2 — Preparar el origen y la cámara (12 minutos)

Crea un objeto vacío llamado `XR Origin (XR Rig)` y añade **XR Origin**. Dentro,
crea `Camera Offset` con posición local `(0, 1.6, 0)`. Añade una cámara hija de
`Camera Offset`, con Camera, Audio Listener y **Tracked Pose Driver (Input System)**.
Retira de la escena la cámara de previsualización para mantener una sola cámara activa.

En XR Origin asigna la cámara y `Camera Offset`, y configura **Requested Tracking
Origin Mode: Device** y **Camera Y Offset: 1.6**. Usa una posición inicial del
origen `(0, 0, 0)` y una distancia de near clipping de cámara de aproximadamente `0.05`.

En el Tracked Pose Driver de la cámara, usa referencias de las acciones de
`XRI Default Input Actions`:

| Entrada | Referencia |
|---|---|
| Position | `XRI Head/Position` |
| Rotation | `XRI Head/Rotation` |
| Tracking State | `XRI Head/Tracking State` |

Añade **Input Action Manager** al origen y agrega el asset completo
`XRI Default Input Actions` a su lista. Una referencia correcta no habilita por
sí sola todas las acciones que los componentes necesitan.

### Paso 3 — Configurar los controladores y los rayos (15 minutos)

Crea `Left Controller` y `Right Controller` como hijos de `Camera Offset`.
Añade a cada uno un Tracked Pose Driver. Repite la configuración de tracking
con `XRI Left/Position`, `Rotation`, `Tracking State`, y sus equivalentes `XRI Right`.

Crea un objeto **XR Interaction Manager** en la raíz de la escena. Añade a cada
controlador un **XR Ray Interactor**, directamente o en un hijo. Configura:

- El mismo Interaction Manager en ambos rayos.
- Línea recta y distancia máxima de aproximadamente 5 metros.
- Interaction Layer Mask que incluya la layer de interacción del cubo.
- Select con Input Source Mode de referencia a una acción.

| Mano | Select: acción de botón | Select: valor |
|---|---|---|
| Izquierda | `XRI Left Interaction/Select` | `XRI Left Interaction/Select Value` |
| Derecha | `XRI Right Interaction/Select` | `XRI Right Interaction/Select Value` |

Añade **XR Interactor Line Visual** para ver el rayo; usa un material compatible
con Built-in Render Pipeline. No confundas physics layers con interaction layers:
unas filtran consultas físicas y las otras qué interactor puede interactuar con el cubo.

### Paso 4 — Simular dispositivos y hacer agarrable el cubo (10 minutos)

Arrastra el prefab `XR Device Simulator` del sample a la raíz de la escena.
Usa una sola instancia: no combines esa instancia explícita con una segunda
instanciación automática desde Project Settings.

En el cubo conserva el Box Collider como collider normal, añade **Rigidbody**
con gravedad y sin Is Kinematic inicialmente, y añade **XR Grab Interactable**.
Asigna el Interaction Manager y comprueba la compatibilidad de interaction layers.
Para el piloto, usa movimiento **Kinematic** del grab y un Attach Ease In Time de 0.
La opción de movimiento durante grab no es lo mismo que dejar el Rigidbody
cinemático permanentemente antes de seleccionar el objeto.

Los eventos de XRI, como `selectEntered` y `selectExited`, notifican cuándo cambia
la interacción. Un listener puede responder a ellos sin buscar continuamente si
se presionó una tecla. Los campos UnityEvent se pueden conectar en el Inspector;
no cambies el input central de XRI por un `Input.GetKey` para simular un grab.

### Paso 5 — Probar y corregir (13 minutos)

Guarda la escena e inclúyela en la lista de escenas del Build Profile activo.
Pulsa Play y haz clic en **Game** para que reciba teclado y mouse.

| Acción | Controles del sample |
|---|---|
| Cambiar dispositivo seleccionado | Tab; mira cuál indica el HUD |
| Manipular temporalmente la cabeza | Botón derecho del mouse |
| Manipular controlador izquierdo / derecho | Shift izquierdo / barra espaciadora |
| Mover el dispositivo seleccionado | WASD; consulta el HUD para los ejes restantes |
| Alternar traslación y rotación del mouse | R |
| Agarrar con el controlador seleccionado | Mantener G; soltar para liberar |

Apunta al cubo y comprueba que puedes agarrarlo, moverlo y dejarlo caer sobre la
mesa. Si no hay movimiento, separa tracking, foco de Game y selección del dispositivo.
Si el rayo funciona pero el grab no, revisa Select, habilitación de acciones,
Interaction Manager y las layers antes de reconstruir el rig.

### Paso 6 — Registrar y entregar (5 minutos)

Completa `ai-log.md`, ejecuta los tests y prepara la demostración. Guarda antes
de cerrar el editor. Si no utilizaste IA, regístralo en el archivo junto con la
comprobación que hiciste; no dejes un registro vacío o copiado de otra persona.

## Validación

### Checkpoint A — Setup inicial

En los primeros 5–10 minutos, verifica versión, paquetes, samples y escena sin
errores de compilación. El starter puede fallar tests de aceptación porque el
setup XR todavía está incompleto: esos fallos son el trabajo del módulo.

### Checkpoint B — Resultado

Demuestra durante los últimos 10–15 minutos, incluidos en los pasos finales,
movimiento del punto de vista/controlador, raycast sobre el cubo, grab, movimiento
y liberación. Explica qué componente lee el input y qué componente recibe la selección.
El ayudante aplica `validated:demo` a tu PR después de observar la demostración.
No se utiliza `validated:device` en este módulo.

## Tests automatizados

Con el editor del proyecto cerrado, desde la raíz del repositorio:

```bash
bash modules/m1/run-tests.sh
```

El script ejecuta EditMode y PlayMode y conserva XML y logs en
`modules/m1/starter/test-results/M1/`. Debe encontrar tests y obtener resultados
positivos; salir sin XML o sin tests no cuenta como aprobado.

También puedes abrir **Test Runner** desde Window y ejecutar las suites M1.
Guarda antes tu escena. Los tests automatizados ejercitan XRI, pero no comprueban
que domines las teclas del simulador: eso se demuestra en el checkpoint B.

## Guía de uso de IA sugerida

Úsala para interpretar un error, explicar qué componente falta o formular una
hipótesis sobre un input sin respuesta. Pide pasos de diagnóstico antes de
aceptar cambios amplios en la jerarquía o en los paquetes.

Debes comprender tú la cadena de input y tracking, la diferencia entre interactor
e interactuable y el papel de la física. Documenta en `ai-log.md` qué preguntaste,
qué usaste o descartaste y cómo verificaste el resultado.

## Si te traba

1. Revisa [resolución de problemas](../apendices/troubleshooting.md).
2. Pregunta al ayudante durante la ayudantía.
3. Abre un Issue con `help-wanted` en el repositorio privado de la edición.
4. Si necesitas la solución después de intentarlo, usa el template de solicitud.

## Entregable

- Código, escena, `.meta`, manifest y lockfile en tu rama `student/<usuario>/m1`
  del repositorio privado de la edición.
- `ai-log.md` propio presente y no vacío.
- PR a `main` con label `module:m1`. **No se mergea**; registra tu entrega.
- Checkpoint B demostrado y label `validated:demo` aplicado por el ayudante.

## Puntos y rúbrica

| Criterio | Puntos | Evaluación |
|---|---|---|
| Tests pasando: estructura y comportamiento del proyecto | 6 | Automática |
| Checkpoint B demostrado en XR Device Simulator | 3 | Ayudante: `validated:demo` |
| `ai-log.md` presente y no vacío | 1 | Automática |
| **Total** | **10** | |

El registro de IA se evalúa independientemente: si falta o está vacío, pierde
solo su punto. Los tests de estructura y comportamiento se ejecutan igualmente.

No se exige visor real ni cuestionario SUS/NASA-TLX.
