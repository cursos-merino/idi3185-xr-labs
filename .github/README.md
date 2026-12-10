# CI y publicación del libro

`workflows/mkdocs-deploy.yml` comprueba el sitio con `mkdocs build --strict`
en PRs a `main`, pushes relevantes a `main` y ejecución manual. Conserva el
HTML generado como artefacto del job de comprobación. Los PRs no reciben
permisos de escritura para publicar.

Después de un build correcto en `main`, el job de publicación usa
`mkdocs gh-deploy --force --strict` para actualizar exclusivamente `gh-pages`.
El [workflow del piloto M1](UNITY-CI.md) está preparado, con activación de
licencia y prueba real en GitHub aún pendientes. Los builds de M1 se generan
localmente desde la solución privada; su publicación en Releases sigue pendiente.

## GitHub Pages

Publicado desde la rama `gh-pages`, carpeta `/(root)`:
<https://cursos-merino.github.io/idi3185-xr-labs/>.

El token automático necesita permiso de escritura de contenidos para el job
de publicación. No se requiere un token personal almacenado como secreto.

## Pendientes

- Configurar y validar la activación de Unity para CI.
- Probar un PR de entrega positivo y otro negativo en un repo privado de prueba.
- Publicar el build y completar la revisión docente del piloto.

Los templates de Issues y PR están preparados. En la edición privada deben
crearse los labels; `module-tests.yml` gestiona `tests-passing`/`tests-failing`
cuando el flujo esté habilitado. No aplica labels de validación manual.
