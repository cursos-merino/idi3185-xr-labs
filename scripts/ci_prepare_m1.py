#!/usr/bin/env python3
"""Stage canonical M1 tests into a submitted project before Unity CI runs."""
import argparse
import json
from pathlib import Path
import shutil


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--project', type=Path, required=True)
    parser.add_argument('--canonical-tests', type=Path, required=True)
    args = parser.parse_args()
    project = args.project.resolve()
    tests = args.canonical_tests.resolve()
    version = project / 'ProjectSettings/ProjectVersion.txt'
    if not version.is_file() or 'm_EditorVersion: 6000.3.30f1' not in version.read_text():
        raise SystemExit('M1 requiere Unity 6000.3.30f1 (revisa ProjectSettings/ProjectVersion.txt).')
    manifest = json.loads((project / 'Packages/manifest.json').read_text())['dependencies']
    lock = json.loads((project / 'Packages/packages-lock.json').read_text())['dependencies']
    for name, version in {
        'com.unity.xr.interaction.toolkit': '3.3.2',
        'com.unity.inputsystem': '1.20.1',
        'com.unity.test-framework': '1.6.0',
    }.items():
        if manifest.get(name) != version or lock.get(name, {}).get('version') != version:
            raise SystemExit(f'El paquete debe estar fijado y resuelto en manifest y lockfile: {name} {version}')
    for relative in ['EditMode/M1SceneTests.cs', 'PlayMode/M1InteractionTests.cs']:
        if not (tests / relative).is_file():
            raise SystemExit(f'Falta el test canónico de M1 en la base: {relative}')
    destination = project / 'Assets/Tests/M1'
    if destination.is_symlink():
        raise SystemExit('La carpeta de tests de M1 no puede ser un enlace simbólico.')
    if destination.exists():
        shutil.rmtree(destination)
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copytree(tests, destination)
    print('Tests canónicos de M1 preparados; editor y paquetes comprobados.')


if __name__ == '__main__':
    main()
