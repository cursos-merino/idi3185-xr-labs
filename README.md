# IDI 3185 · Laboratorios de Realidad Extendida

Libro de laboratorios prácticos de VR, AR y MR del curso IDI 3185 de la
Pontificia Universidad Católica de Chile (DILAB-UC).

**Estado:** infraestructura inicial y piloto M1 en preparación. Hay un índice
navegable de 21 módulos, una base Unity importada y código/tests del piloto.
Las escenas ya están generadas y los ocho tests de la solución pasan; la
comprobación interactiva inicial fue reportada como correcta. La app de macOS con
IL2CPP también fue comprobada. CI positivo/negativo del piloto se validó con un
runner temporal en el Mac; la publicación sigue pendiente. M1 requiere revisión
del profesor antes de replicar el patrón.

## Ver el libro localmente

CI utiliza Python 3.11. Desde esta carpeta:

```bash
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements-docs.txt
python -m mkdocs serve
```

Para verificar la documentación:

```bash
python -m mkdocs build --strict
```

El resultado se genera en `site/`, que no se versiona.

## Organización

| Ruta | Contenido |
|---|---|
| `PLAN.md` | Fuente de verdad del proyecto; vive en el repo privado de soluciones |
| [docs/](docs/index.md) | Libro MkDocs en español |
| [modules/](modules/README.md) | Espacios reservados para los 21 módulos |
| [unity-template/](unity-template/README.md) | Estructura reservada para el proyecto base |
| [scripts/](scripts/README.md) | Estado de las herramientas de gestión |
| [.github/](.github/README.md) | CI y configuración de publicación |

Las soluciones y las notas internas del ayudante viven exclusivamente en
[idi3185-xr-labs-solutions](https://github.com/cursos-merino/idi3185-xr-labs-solutions),
un repositorio privado separado.

## Publicación

El workflow de documentación comprueba PRs a `main` y publica en `gh-pages`
al incorporar cambios en `main`. Detalles en [.github/README.md](.github/README.md).

Libro publicado: <https://cursos-merino.github.io/idi3185-xr-labs/>.

## Contribución y licencias

Consulta [CONTRIBUTING.md](CONTRIBUTING.md) y el
[código de conducta](CODE_OF_CONDUCT.md).

- Código, scripts, tests y snippets: [MIT](LICENSE).
- Contenido pedagógico, imágenes y diagramas originales: [CC BY-SA 4.0](LICENSE-CONTENT).
- Material de terceros: sus respectivas licencias.
