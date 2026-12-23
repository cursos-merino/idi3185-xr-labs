# CI del piloto M1

**Estado: piloto positivo/negativo validado con runner temporal en Mac. La ruta
Linux de este workflow sigue bloqueada por autenticación HTTP 401 de Unity.**

La solución completa aprobó 6/6 EditMode y 2/2 PlayMode en GitHub Actions.
El starter incompleto ejecutó los ocho casos y fue rechazado como se esperaba.
La configuración temporal del Mac se mantiene en el repo privado de soluciones
y solo admite los dos PRs ficticios del piloto. No habilita entregas reales
en un runner personal. Los requisitos Linux siguientes describen una ruta
preparada que todavía necesita resolver la activación.

El workflow `module-tests.yml` se activa en PRs a `main` desde ramas
`student/<usuario>/m1`, dentro del mismo repositorio privado de edición.
No ejecuta entregas en el repositorio público del libro ni acepta forks.
Solo el piloto M1 está implementado; otros módulos aún no tienen ruta de CI.

## Qué verifica

1. Un único label `module:m1` y una rama compatible.
2. Editor y paquetes fijados y lockfile. El registro de IA tiene un puntaje
   independiente de 0 o 1: su ausencia no bloquea los tests.
3. Tests canónicos tomados del commit base del PR, copiados al proyecto entregado.
4. Libera SDKs ajenos a M1 e imágenes Docker sin uso en la VM temporal y exige
   25 GiB libres antes de descargar Unity. Comprueba la imagen
   `unityci/editor:ubuntu-6000.3.30f1-base-4` en el registro.
   GameCI v4.3.2 (commit fijado) ejecuta EditMode y PlayMode con Unity `6000.3.30f1`.
   Coverage no se evalúa; el proyecto no incluye el paquete de Code Coverage.
   EditMode y PlayMode usan el editor; la imagen base no necesita el módulo
   de compilación Linux IL2CPP. Los builds publicados siguen usando IL2CPP.
5. Un verificador exige los nombres y resultados positivos de los ocho tests.
6. Publica XML/logs como artefactos y aplica `tests-passing` o `tests-failing`.

La demo sigue siendo manual; el workflow no aplica labels `validated:*`.
El runner se fija a v4.3.2 porque el wrapper CLI de v4.4 terminó antes de
ejecutar Unity con `Unknown argument: noCoverageEnabled` en el primer piloto.
Los cambios al label del módulo o al último commit vuelven a comprobar la entrega.
Los jobs Unity se serializan por repositorio para compartir una activación Personal;
los resultados de un commit antiguo no cambian los labels de una entrega más nueva.

## Configuración que falta en GitHub

En el repositorio privado de prueba o edición deben existir estos secrets:
`UNITY_LICENSE`, `UNITY_EMAIL` y `UNITY_PASSWORD`, de una cuenta autorizada para CI.
Su presencia no demuestra activación exitosa; hay que verificarla con una corrida.
No se guardan valores en el código, no se imprimen y no se comparten por Issues.
El registro interno de quién administra esa cuenta corresponde al equipo docente.

GameCI documenta el flujo con un archivo `.ulf`; si Unity Hub no lo genera,
no se debe asumir que iniciar sesión localmente configura la licencia del runner.
Unity Personal se activa mediante Hub; hay que validar una ruta compatible
antes de declarar CI operativo.
El equipo debe completar ese paso, comprobar la imagen de Unity disponible y
probar el flujo antes de habilitar entregas reales. También deben crearse los
labels de evaluación en el repo de edición; el generador de ediciones sigue pendiente.

## Prueba del piloto

Usa un repositorio privado de prueba con esta versión del libro y workflow en su
rama base. Abre una rama de estudiante ficticio con una copia de la escena resuelta
y del registro de IA, sin el código privado del generador. Mantén ese PR sin merge.
Comprueba CI positivo y labels; luego usa otra entrega incompleta para verificar
un resultado negativo. No copies la escena resuelta a una rama del repositorio público.

Fuentes: [GameCI Test Runner](https://game.ci/docs/github/test-runner/) y
[activación de licencia](https://game.ci/docs/github/activation/) y
[métodos de activación de Unity](https://docs.unity.com/en-us/engine/6000.5/manual/get-started/install-and-upgrade/licenses-and-activation/license-activation-methods).
