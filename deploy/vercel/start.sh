#!/bin/sh
set -eu

api_url="http://127.0.0.1:5100"
web_pid=

dotnet /app/api/HotelbnbApi.dll --urls "$api_url" &
api_pid=$!

cleanup() {
    if [ -n "$web_pid" ]; then
        kill "$web_pid" 2>/dev/null || true
        wait "$web_pid" 2>/dev/null || true
    fi
    kill "$api_pid" 2>/dev/null || true
    wait "$api_pid" 2>/dev/null || true
}
trap cleanup EXIT

attempt=0
until curl --fail --silent "$api_url/health" >/dev/null; do
    if ! kill -0 "$api_pid" 2>/dev/null; then
        echo "Core API exited before becoming ready." >&2
        exit 1
    fi
    attempt=$((attempt + 1))
    if [ "$attempt" -ge 60 ]; then
        echo "Core API did not become ready within 60 seconds." >&2
        exit 1
    fi
    sleep 1
done

dotnet /app/web/Tripster_2.dll --urls "http://0.0.0.0:${PORT:-80}" &
web_pid=$!
wait "$web_pid"
