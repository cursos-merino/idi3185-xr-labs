# Contribuir

## Equipo constructor

El plan (`PLAN.md`, en el repo privado de soluciones) es la fuente de verdad. Los cambios pedagógicos o de arquitectura
requieren revisión del profesor; no se modifican las decisiones de su sección 2
como parte de una tarea de infraestructura.

Trabaja en una rama y abre un PR a `main`. Para módulos usa
`module/<id>-<descripcion>` y para correcciones `fix/<descripcion>`.
El código, las clases y sus comentarios se escriben en inglés; el contenido
pedagógico se escribe en español.

Comprueba la documentación con `python -m mkdocs build --strict`.
Los proyectos Unity deben conservar los archivos `.meta` y excluir sus cachés.
Nunca agregues soluciones, credenciales ni listados reales de estudiantes
al repositorio principal.

## Estudiantes

El plan establece ramas `student/<usuario-github>/<modulo-id>` en el repositorio
de la edición, sin forks, y un PR a `main` con etiqueta `module:<id>`.
Ese PR **no se mergea**: permanece abierto como registro de la entrega, con
los tests del último commit y las validaciones correspondientes. Al cerrar
el semestre se cierra sin merge. Las contribuciones al libro, en cambio,
sí se revisan e incorporan a `main` mediante PR.

No envíes entregas, evidencias personales ni solicitudes de ayuda al repositorio
público del libro: utiliza el repositorio privado de la edición. Incluye el
registro de IA y las evidencias de validación cuando correspondan.
Los labels `validated:device` y `validated:demo` los aplica el ayudante;
no los asignes tú. El flujo se comprobará con M1 antes de habilitar entregas.

## Commits y revisión

Usa `<tipo>(<alcance>): <descripción>` en español, con tipos `feat`, `fix`,
`docs`, `refactor`, `test` o `chore`. Describe en el PR qué cambió, por qué y
cómo se verificó. Las convenciones de autoría del plan deben reflejar la
herramienta y sesión reales; no copies atribuciones de una sesión ajena.

El formato completo se replicará después de la aprobación del piloto M1.
