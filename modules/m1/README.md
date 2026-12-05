# M1 — Nivelación Unity + XRI Simulator

**Estado: piloto con 8 tests aprobados, app macOS comprobada y CI positivo/negativo validado en runner local temporal. Publicación y revisión docente pendientes.**

- [Tutorial en borrador](../../docs/preludio/m1-unity-xri-nivelacion.md).
- [Criterios de aceptación](acceptance.md).
- [Rúbrica aprobada](rubric.yml).
- [Tests EditMode y PlayMode](tests/README.md).

`starter/` es el proyecto inicial del estudiante, con Unity `6000.3.30f1`,
paquetes resueltos, samples importados y escena inicial incompleta disponible.
No incluye el generador ni la solución privada.

Completa la configuración del starter siguiendo el tutorial y ejecuta desde
la raíz del repositorio:

```bash
bash modules/m1/run-tests.sh
```

El script usa el starter de esta carpeta; acepta una ruta alternativa como primer
argumento y el ejecutable Unity mediante `UNITY_EDITOR`.

La evaluación suma 6 puntos de tests, 3 de demo en XR Device Simulator validada
por el ayudante y 1 por `ai-log.md` presente y no vacío. M1 no requiere un visor real.
