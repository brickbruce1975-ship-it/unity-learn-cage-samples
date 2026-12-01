#!/bin/bash
# Lessons: uai.credits-cost-money, uai.no-generators-or-assistant-without-approval, uai.dashboard-keep-model-training-off, uai.plugin-is-not-mcp,
# uai.cage-can-use-skills-without-spending-credits. Wrapper: put this first on PATH as `unity` so credit-spending AI subcommands are refused.
case "$1 $2" in
  "ai "*|*generate*|*assistant*) echo "refused: Unity AI Assistant/Generators/CLI generation spend credits; needs James's explicit approval" >&2; exit 3;;
esac
REAL=$(type -ap unity | sed -n 2p); [ -n "$REAL" ] || { echo "no real unity CLI found" >&2; exit 127; }
exec "$REAL" "$@"
