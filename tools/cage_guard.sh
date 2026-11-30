#!/bin/bash
# Lessons: proc.noreply-numeric-author, proc.no-tested-claims-without-a-run, proc.feature-branch-prs, ul.version-control-early,
# proc.do-not-fabricate-media, uai.credits-cost-money, uai.no-generators-or-assistant-without-approval. Status: run on the box (see README).
# Install as a commit-msg hook:  ln -s ../../tools/cage_guard.sh .git/hooks/commit-msg
MSG_FILE="$1"
NOREPLY="257646882+brickbruce1975-ship-it@users.noreply.github.com"
fail() { echo "cage_guard: $*" >&2; exit 1; }
[ "$(git config user.email)" = "$NOREPLY" ] || fail "author must be the numeric noreply address ($NOREPLY)"
branch=$(git rev-parse --abbrev-ref HEAD)
[ "$branch" = "main" ] && fail "commit on a feature branch and merge by PR, not on main"
if [ -n "$MSG_FILE" ] && grep -qiE '\b(tested|play-?tested|verified in editor)\b' "$MSG_FILE" && ! grep -qiE 'RUN_RECEIPT:' "$MSG_FILE"; then
  fail "message claims testing without a RUN_RECEIPT: line naming the run"
fi
exit 0
