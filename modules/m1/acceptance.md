# Criterios de aceptación — M1

**Estado:** las escenas están generadas y los ocho tests pasan sobre la solución.
El starter falla en los cinco criterios de configuración XR previstos. La comprobación interactiva inicial fue reportada como correcta;
CI, publicación y revisión docente siguen pendientes; el módulo aún no está aprobado.

## Estructura del proyecto — 6 puntos

Los tests del piloto deberán comprobar que la configuración y los componentes
necesarios para el objetivo existen y están conectados. El estudiante debe:

- Usar el proyecto y las versiones que se fijen con el piloto Unity 6 LTS.
- Configurar XR Interaction Toolkit y XR Device Simulator.
- Tener una escena con XR Origin y controladores virtuales configurados.
- Configurar un ray interactor desde el controlador virtual.
- Configurar un cubo agarrable y los componentes de interacción y física necesarios.

Los seis tests EditMode y dos PlayMode están en `tests/`. Deben pasar sobre la
solución y fallar sobre los criterios todavía no configurados del starter.
La presencia de componentes no sustituye la demostración del comportamiento.

## Checkpoint B en simulador — 3 puntos

El ayudante debe observar que el estudiante puede:

1. Mover el rig con mouse y teclado en XR Device Simulator.
2. Lanzar un raycast desde un controlador virtual.
3. Agarrar el cubo.

El ayudante aplica `validated:demo` al PR como evidencia de esta revisión.
El dashboard deberá aceptar el label solo si lo aplicó una cuenta de la lista
de ayudantes autorizados. Este criterio no usa `validated:device`.

## Registro de IA — 1 punto

El archivo `ai-log.md` debe estar presente y no vacío. Si falta o está vacío,
se descuenta solo este punto: los tests se preparan y ejecutan igualmente.
La comprobación automática no reemplaza que el estudiante comprenda y pueda explicar lo que entregó.

## Entrega

Rama `student/<usuario-github>/m1` en el repositorio privado de la edición,
PR a `main` con label `module:m1`. El PR queda abierto, sin merge, con los
resultados correspondientes al último commit.

M1 no requiere visor real ni cuestionario SUS/NASA-TLX.
