#!/usr/bin/env python3
"""Reject absent, partial, contradictory or failed M1 Unity test results."""
import argparse
from pathlib import Path
import xml.etree.ElementTree as ET

EDIT_TESTS = {
    'BothControllersHaveTrackedRaysAndGrabInputs',
    'CubeHasUsableGrabPhysics',
    'InteractionManagerConnectsInteractorsAndCube',
    'OriginHasATrackedCameraAndEnabledInputActions',
    'SceneIsEnabledInBuildSettings',
    'SimulatorIsPresentAndEnabled',
}
PLAY_TESTS = {'RayActuallyHitsTheGrabbableCube', 'SelectingMovingAndReleasingChangesTheCubeState'}
EXPECTED = ({'IDI3185.M1.EditModeTests.M1SceneTests.' + name for name in EDIT_TESTS} |
            {'IDI3185.M1.PlayModeTests.M1InteractionTests.' + name for name in PLAY_TESTS})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('results', type=Path)
    args = parser.parse_args()
    outcomes = {}
    for path in args.results.rglob('*.xml'):
        tree = ET.parse(path)
        for case in tree.getroot().iter('test-case'):
            name = case.get('fullname', '')
            if not name.startswith('IDI3185.M1.'):
                continue
            result = case.get('result', '')
            if name in outcomes and outcomes[name] != result:
                raise SystemExit(f'Contradictory results for {name}')
            outcomes[name] = result
    if set(outcomes) != EXPECTED:
        missing = sorted(EXPECTED - set(outcomes))
        unexpected = sorted(set(outcomes) - EXPECTED)
        raise SystemExit(f'Expected the complete 8-test M1 suite. Missing: {missing}; unexpected: {unexpected}')
    for name, result in sorted(outcomes.items()):
        print(f'{name}: {result}')
    if any(result not in ('Passed', 'Success') for result in outcomes.values()):
        raise SystemExit('M1 tests did not all pass.')
    print('Verified 6 EditMode and 2 PlayMode tests passing.')


if __name__ == '__main__':
    main()
