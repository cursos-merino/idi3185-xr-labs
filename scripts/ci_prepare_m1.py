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
        raise SystemExit('M1 requires Unity 6000.3.30f1.')
    manifest = json.loads((project / 'Packages/manifest.json').read_text())['dependencies']
    lock = json.loads((project / 'Packages/packages-lock.json').read_text())['dependencies']
    for name, version in {
        'com.unity.xr.interaction.toolkit': '3.3.2',
        'com.unity.inputsystem': '1.20.1',
        'com.unity.test-framework': '1.6.0',
    }.items():
        if manifest.get(name) != version or lock.get(name, {}).get('version') != version:
            raise SystemExit(f'M1 package version must be pinned and resolved: {name} {version}')
    record = project / 'ai-log.md'
    if not record.is_file() or not record.read_text().strip():
        raise SystemExit('Missing or empty ai-log.md in the submitted M1 project.')
    for relative in ['EditMode/M1SceneTests.cs', 'PlayMode/M1InteractionTests.cs']:
        if not (tests / relative).is_file():
            raise SystemExit(f'Canonical M1 test source missing: {relative}')
    destination = project / 'Assets/Tests/M1'
    if destination.is_symlink():
        raise SystemExit('The M1 test directory must not be a symlink.')
    if destination.exists():
        shutil.rmtree(destination)
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copytree(tests, destination)
    print('Canonical M1 tests staged; editor, packages and ai-log.md checked.')


if __name__ == '__main__':
    main()
