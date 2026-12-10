# Preparar el entorno

!!! warning "Configuración Unity pendiente de validar"
    Se está preparando M1 con Unity 6.3 LTS **6000.3.30f1**, Editor Apple Silicon.
    `unity-template/` ya tiene la configuración base generada por el editor,
    los paquetes resueltos y la compilación inicial comprobada. La escena XR
    y el funcionamiento del simulador siguen pendientes de validar.
    La matriz completa se confirmará con el piloto antes de habilitar entregas.

## Herramientas previstas

| Uso | Herramientas |
|---|---|
| Edición de proyectos | Unity Hub y Unity 6 LTS |
| Control de versiones | Git y cuenta GitHub con acceso a la edición |
| VR | XR Interaction Toolkit para Quest 2/3 |
| AR | AR Foundation, ARKit o ARCore según la plataforma |
| MR | PolySpatial para Vision Pro; XRI y passthrough para Quest 3 |
| iOS y visionOS | Mac y Xcode |
| Android | Soporte de compilación Android y SDK/JDK compatibles con el editor |

El piloto documentará la instalación reproducible, los paquetes y la ejecución
de tests. No instales versiones de paquetes al azar para compensar errores.
Unity Personal permite comenzar M0, M1 y los bloques VR y AR. La ruta MR en
Vision Pro depende de la validación de la licencia y del modo PolySpatial.
Solicita Unity Student en la semana 1 siguiendo el apéndice de
[licencias y cuentas](licencias.md), sin esperar al bloque MR.

El Mac propio no es obligatorio para cursar MR: la compilación e instalación
en los visores del laboratorio se coordinará con el ayudante en el Mac del curso.
Si dispones de Mac propio para desarrollo visionOS, necesitas Apple Silicon
con el Editor correspondiente y Xcode. El piloto y las pruebas del bloque MR
fijarán las versiones antes de publicar instrucciones de compilación.

## Accede al repositorio

Una vez que recibas acceso al repositorio privado de la edición del curso,
clona su URL. Al comenzar cada módulo, crea desde `main` una rama
`student/<usuario-github>/<modulo-id>`. No se utilizan forks ni se trabaja
sobre el repositorio público para entregar actividades.

El equipo constructor trabaja sobre `idi3185-xr-labs`; las soluciones se
mantienen por separado en `idi3185-xr-labs-solutions`.

## Preparación del libro para colaboradores

Desde la raíz del repositorio principal:

```bash
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements-docs.txt
python -m mkdocs serve
```

Abre la URL local que indica MkDocs. Para comprobar el sitio sin iniciar servidor:

```bash
python -m mkdocs build --strict
```

CI utiliza Python 3.11. No es necesario instalar Unity para editar el libro.
