#!/usr/bin/env bash
set -euo pipefail
module_root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
project_path="${1:-${module_root}/starter}"
unity_editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity}"
if [[ ! -x "$unity_editor" || ! -f "$project_path/ProjectSettings/ProjectVersion.txt" ]]; then
  echo 'Define UNITY_EDITOR con la ruta del editor Unity 6000.3.30f1 e indica la ruta de un proyecto M1 existente.' >&2
  exit 2
fi
result_root="$project_path/test-results/M1"
mkdir -p "$result_root"
# Scored before the suites, as in CI, so a failing suite still records this criterion.
python3 "$module_root/../../scripts/ci_score_ai_log.py" "$project_path/ai-log.md" \
  --output "$result_root/ai-log-score.json"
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
    raise SystemExit(f"Faltan los resultados de Unity: {p}. Revisa el log correspondiente.")
cases = ET.parse(p).getroot().findall('.//test-case')
if not cases:
    raise SystemExit(f"No se encontraron tests en {p}; esto no cuenta como aprobado.")
expected_count = {'EditMode': 6, 'PlayMode': 2}[p.stem]
if len(cases) != expected_count:
    raise SystemExit(f"Se esperaban {expected_count} tests en {p} y se encontraron {len(cases)}.")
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
    raise SystemExit(f"Fallaron tests de Unity; resultados: {p}")
print(f"Aprobados {len(cases)} tests: {p}")
PYTHON
done
echo 'Comprobaciones automáticas de M1 aprobadas. La demo en el simulador sigue requiriendo al ayudante.'
