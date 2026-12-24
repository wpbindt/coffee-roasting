#!/usr/bin/env bash
set -euo pipefail

url=$1
log=$2
source "$(dirname "$0")/wait-until-serving.sh"

( cd dist/backend && chmod +x ./Backend && exec nohup ./Backend ) > "$log" 2>&1 &

wait_until_serving $! "$url/" "$log"
