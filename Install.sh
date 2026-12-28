#!/usr/bin/env bash
set -eu
command -v python3 >/dev/null || { echo 'Python 3 is required.'; exit 1; }
exec python3 "$(dirname "$0")/InstallLinux.py" "$@"
