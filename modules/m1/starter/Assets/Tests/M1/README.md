# Tests de aceptación — M1

Fuente canónica de seis tests EditMode y dos PlayMode. Las copias importadas
al proyecto viven en `Assets/Tests/M1`; conserva sus `.meta` generados por Unity.

- EditMode comprueba escena de build, rig/cámara/input, simulador, dos rayos,
  física del cubo y conexión con el Interaction Manager.
- PlayMode comprueba un raycast real contra el cubo y selección, seguimiento,
  liberación y retorno a gravedad mediante las APIs de XRI.

La selección manual usada por el test automatizado no valida las teclas del
simulador: el checkpoint B debe demostrarlo ante el ayudante.

`ai-log.md` se evalúa por separado: presente y no vacío suma 1 punto; ausente
o vacío suma 0. Su ausencia no impide preparar ni ejecutar los ocho tests.
El resultado de ese criterio se guarda en `ai-log-score.json`.

En ejecución batch sin ventana, los tests crean dispositivos Input System de
teclado y mouse cuando no existen. El HUD del sample necesita resolver esas
teclas al iniciar. Se mantienen el simulador y sus errores activos; no se
ignoran excepciones. Los dispositivos de prueba se retiran después de descargar
la escena, sin tocar los dispositivos que ya existían.

El starter debe fallar por sus componentes XR aún no configurados. No se deben
modificar los tests para convertir ese resultado inicial en un aprobado.

Ejecuta desde la raíz del repositorio, con el editor del proyecto cerrado:

```bash
bash modules/m1/run-tests.sh
```

Para comprobar otro proyecto M1, pasa su ruta como primer argumento. El script
rechaza XML ausente, cero tests, fallos y salidas de Unity no exitosas. Los resultados
se guardan en `test-results/M1/` del proyecto y no deben publicarse con datos personales.
