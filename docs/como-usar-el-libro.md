# Cómo usar el libro

!!! warning "Estado actual"
    El libro es navegable, pero los módulos todavía no pueden ejecutarse.
    Los comandos de tests y las instrucciones específicas se publicarán con M1.

## Organiza tu recorrido

1. Completa M0 y M1 para preparar tu forma de trabajo y el entorno Unity.
2. Realiza V1, X1 y A1 para conocer los tres bloques.
3. Elige electivos según tus intereses y sus prerrequisitos.

Se recomienda un módulo por semana durante la ayudantía. Puedes recuperar
actividades por tu cuenta o avanzar más rápido según el hardware disponible.
No necesitas contar con un teléfono propio compatible con AR.

## Trabaja en cada módulo

Lee el objetivo y los criterios de aceptación antes de comenzar. Cada módulo
tendrá un checkpoint A de setup (5–10 minutos) y un checkpoint B de resultado
(10–15 minutos), dentro de la hora de actividad.

Ejecuta los tests del módulo antes de entregar. Si usas IA, registra lo que
preguntaste, lo que utilizaste y cómo lo verificaste en `ai-log.md`.

## Valida en hardware

Puedes avanzar con los simuladores previstos en el plan. Para que los puntos
de un bloque VR, AR o MR cuenten en su totalidad, debes realizar al menos una
validación en un dispositivo real de ese bloque. Coordina su uso con el ayudante.
Los cuestionarios se aplicarán donde la experiencia perceptual sea evaluable.

El ayudante registra la validación aplicando `validated:device` al PR del módulo.
Una validación del bloque permite sumar los 2 puntos de este criterio en cada
módulo aprobado de ese bloque, incluidos los entregados anteriormente. Sin esa
validación, esos 2 puntos no se suman; el resto de la rúbrica no cambia.
El registro solo cuenta si el label fue aplicado por un ayudante autorizado.

## Rúbricas del preludio

M0 y M1 se realizan en el computador y no requieren validación en un visor
ni cuestionarios de los bloques.

| Módulo | Criterio | Puntos | Evidencia |
|---|---|---|---|
| M0 | Tests pasando: bug corregido | 6 | Tests automatizados |
| M0 | Calidad del registro de uso de IA | 4 | Revisión del ayudante |
| M1 | Tests pasando: estructura del proyecto | 6 | Tests automatizados |
| M1 | Demo del checkpoint B en XR Device Simulator | 3 | Label `validated:demo` aplicado por el ayudante |
| M1 | `ai-log.md` presente y no vacío | 1 | Comprobación automática |

En M1 debes demostrar que puedes mover el rig, lanzar un raycast desde el
controlador virtual y agarrar el cubo. El dashboard y los tests de módulos
todavía no están implementados; esta tabla describe los criterios aprobados.

## Entrega y solicita apoyo

Trabaja en el **repositorio privado de la edición** que indique el equipo
docente, con nombre `idi3185-xr-labs-<año>-<semestre>`. El repositorio público
es la plantilla del libro y no recibe entregas de estudiantes.

Crea `student/<usuario-github>/<modulo-id>` desde `main` al comenzar el módulo
y abre un PR a `main` con la etiqueta `module:<id>`. **El PR no se mergea**:
permanece abierto como registro de tu entrega, con los resultados de CI y las
validaciones. Al cerrar el semestre, se cierra sin merge. El flujo completo
se probará con M1 antes de habilitar entregas.

Si te bloqueas, revisa [resolución de problemas](apendices/troubleshooting.md),
consulta al ayudante o abre un Issue en el repositorio privado de la edición.
Las solicitudes de acceso a soluciones también se hacen allí mediante el
template correspondiente.

Las soluciones y notas internas se mantienen en un repositorio privado separado.
