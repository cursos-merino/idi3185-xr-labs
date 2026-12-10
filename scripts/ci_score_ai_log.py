#!/usr/bin/env python3
"""Score the independent one-point AI log criterion without blocking Unity tests."""
import argparse
import json
from pathlib import Path


def score(path):
    try:
        present = path.is_file() and bool(path.read_text(encoding='utf-8').strip())
        reason = 'Registro de IA presente y no vacío.' if present else 'Registro de IA ausente o vacío.'
    except (OSError, UnicodeError):
        present = False
        reason = 'No se pudo leer el registro de IA como texto UTF-8.'
    return {'criterion': 'ai_log', 'points': int(present), 'max_points': 1, 'reason': reason}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('ai_log', type=Path)
    parser.add_argument('--output', type=Path)
    args = parser.parse_args()
    result = score(args.ai_log)
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(f"Registro de IA: {result['points']}/1. {result['reason']}")
    print('Este criterio se evalúa por separado y no bloquea los tests de Unity.')


if __name__ == '__main__':
    main()
