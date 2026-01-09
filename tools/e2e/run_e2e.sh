#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$ROOT"

PORT="${PORT:-8081}"
BASE_URL="http://127.0.0.1:${PORT}"
HEALTH_URL="${BASE_URL}/health"

echo "[e2e] repo=${ROOT}"
echo "[e2e] port=${PORT}"

# Kill anything already listening on PORT (project-local convenience).
PID="$(lsof -tiTCP:${PORT} -sTCP:LISTEN | head -n 1 || true)"
if [ -n "${PID}" ]; then
  echo "[e2e] killing existing listener pid=${PID}"
  kill -TERM "${PID}" || true
  sleep 1
  PID2="$(lsof -tiTCP:${PORT} -sTCP:LISTEN | head -n 1 || true)"
  if [ -n "${PID2}" ]; then
    kill -KILL "${PID2}" || true
  fi
fi

echo "[e2e] npm ci + build (server)"
npm --prefix server ci
npm --prefix server run build

echo "[e2e] start server (dev) on :${PORT}"
PORT="${PORT}" npm --prefix server run dev >/tmp/ea_server_e2e.log 2>&1 &
SERVER_PID="$!"
echo "[e2e] server pid=${SERVER_PID}"

cleanup() {
  echo "[e2e] stop server pid=${SERVER_PID}"
  kill -TERM "${SERVER_PID}" >/dev/null 2>&1 || true
  sleep 1
  kill -KILL "${SERVER_PID}" >/dev/null 2>&1 || true
}
trap cleanup EXIT

echo "[e2e] wait for health: ${HEALTH_URL}"
for i in $(seq 1 60); do
  if curl -fsS "${HEALTH_URL}" >/dev/null 2>&1; then
    echo "[e2e] health ok"
    break
  fi
  sleep 0.25
  if [ "${i}" -eq 60 ]; then
    echo "[e2e] ERROR: server health not ready"
    tail -n 200 /tmp/ea_server_e2e.log || true
    exit 1
  fi
done

export EA_API_URL="${BASE_URL}"
export EA_HEALTH_URL="${HEALTH_URL}"

echo "[e2e] run repo runner (Unity compile + playmode tests)"
./tools/run_all.sh
