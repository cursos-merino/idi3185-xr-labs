# Herramientas de gestión

Pendientes de implementación en la etapa posterior al piloto M1:

| Script previsto | Propósito |
|---|---|
| `create_edition.py` | Crear una edición del curso |
| `add_students.py` | Agregar colaboradores a una edición |
| `validate_module.py` | Ejecutar tests Unity locales |
| `grade_dashboard.py` | Generar un dashboard con evidencias automáticas y revisión manual |

## Helpers del CI de M1

- `ci_prepare_m1.py`: comprueba versión y paquetes, y coloca los tests
  canónicos de la base en el proyecto entregado.
- `ci_score_ai_log.py`: asigna 0 o 1 punto al registro `ai-log.md` y guarda
  el resultado en JSON. Nunca bloquea la ejecución de los tests.
- `ci_verify_m1_results.py`: exige la suite completa de ocho tests y rechaza
  XML ausente, resultados parciales, contradictorios o fallidos.

Estos helpers usan solo la biblioteca estándar de Python. Los cuatro scripts de
 gestión de la tabla siguen pendientes. Las dependencias del libro están en
`requirements-docs.txt` en la raíz. Los listados reales de estudiantes no deben
versionarse. El setup de GitHub está en [.github/UNITY-CI.md](../.github/UNITY-CI.md).
