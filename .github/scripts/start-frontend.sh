#!/usr/bin/env bash
set -euo pipefail

url=$1
log=$2
source "$(dirname "$0")/wait-until-serving.sh"

nohup pnpm exec nx serve-prebuilt frontend --output-style=static > "$log" 2>&1 &

wait_until_serving $! "$url/" "$log"
