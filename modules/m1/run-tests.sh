#!/usr/bin/env bash
set -euo pipefail
module_root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
project_path="${1:-${module_root}/starter}"
unity_editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity}"
if [[ ! -x "$unity_editor" || ! -f "$project_path/ProjectSettings/ProjectVersion.txt" ]]; then
  echo 'Set UNITY_EDITOR and provide an existing M1 Unity project path.' >&2
  exit 2
fi
result_root="$project_path/test-results/M1"
mkdir -p "$result_root"
for test_mode in EditMode PlayMode; do
  result_file="$result_root/$test_mode.xml"
  rm -f "$result_file"
  unity_exit=0
  "$unity_editor" -batchmode -nographics -projectPath "$project_path" \
    -runTests -testPlatform "$test_mode" -testFilter "IDI3185.M1.${test_mode}Tests" \
    -testResults "$result_file" -logFile "$result_root/$test_mode.log" || unity_exit=$?
  python3 - "$result_file" "$unity_exit" <<'PYTHON'
import sys
import xml.etree.ElementTree as ET
from pathlib import Path
p = Path(sys.argv[1])
if not p.is_file():
    raise SystemExit(f"Missing Unity test results: {p}. Inspect the corresponding Unity log.")
cases = ET.parse(p).getroot().findall('.//test-case')
if not cases:
    raise SystemExit(f"No tests discovered in {p}; this is not a passing result.")
expected_count = {'EditMode': 6, 'PlayMode': 2}[p.stem]
if len(cases) != expected_count:
    raise SystemExit(f"Expected {expected_count} tests in {p}, found {len(cases)}.")
for case in cases:
    print(case.get('fullname', case.get('name')), case.get('result'))
    failure = case.find('failure')
    if failure is not None:
        message = failure.findtext('message', default='')
        print(message)
        trace = failure.findtext('stack-trace', default='')
        if trace:
            print('\n'.join(trace.splitlines()[:12]))
if int(sys.argv[2]) != 0 or any(c.get('result') not in ('Passed', 'Success') for c in cases):
    raise SystemExit(f"Unity tests failed; results: {p}")
print(f"Passed {len(cases)} tests: {p}")
PYTHON
done
python3 - "$project_path/ai-log.md" <<'PYTHON'
import sys
from pathlib import Path
p = Path(sys.argv[1])
if not p.is_file() or not p.read_text().strip():
    raise SystemExit(f"Missing or empty AI assistance record: {p}")
print('ai-log.md is present and non-empty.')
PYTHON
echo 'M1 automated checks passed. The simulator demo still requires a lab assistant.'
