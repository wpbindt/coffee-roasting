wait_until_serving() {
  local pid=$1 url=$2 log=$3

  for _ in $(seq 1 60); do
    if ! kill -0 "$pid" 2>/dev/null; then
      echo "Exited during startup."
      cat "$log"
      return 1
    fi
    if curl -s -o /dev/null --max-time 2 "$url"; then
      echo "Up."
      return 0
    fi
    sleep 1
  done

  echo "Did not come up within 60 seconds."
  cat "$log"
  return 1
}
