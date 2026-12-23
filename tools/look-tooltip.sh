#!/bin/sh
# Does the popup tip line stay where it is? A look in the real game client, with nobody at the
# keyboard (tools/looktest/TipLook.cs does the looking).
#   sh tools/look-tooltip.sh installed   the mods as they are in the game's Mods folder
#   sh tools/look-tooltip.sh worktree    this checkout's KitsuneUI mods instead of the game's
#   sh tools/look-tooltip.sh nosundown   no Sundown at all (an empty stand-in takes its name)
# It puts the look-test mod in the test client's own data folder (RIG/Mods, which loads before
# the game's Mods and wins), and with it for "worktree" this checkout's whole KitsuneUI family
# (all of it, so Sundown still loads after the core and Settings, as it does for a player) or
# for "nosundown" an empty KitsuneUI_Sundown. Then it starts the game on that data folder (so
# no real save or setting is touched), waits for it to finish and quit, and takes them out
# again. The game's own Mods folder is not touched.
# The pictures and look.log are left in RIG/shots/tooltip-<which>. About 3 minutes.
# GAME and RIG can be set from outside; the defaults are this PC's.
set -e
WHICH="${1:-worktree}"
HERE="$(cd "$(dirname "$0")/.." && pwd)"
GAME="${GAME:-/g/SteamLibrary/steamapps/common/7 Days To Die}"
RIG="${RIG:-/g/7d2d-kitsune-client}"
SHOTS="$RIG/shots/tooltip-$WHICH"
RIGW="$(cygpath -w "$RIG")"

case "$WHICH" in installed|worktree|nosundown) ;; *) echo "usage: look-tooltip.sh installed|worktree|nosundown"; exit 1;; esac
if tasklist 2>/dev/null | grep -qi "7DaysToDie.exe"; then
  echo "STOPPED: a game client is already running. Wait for it."; exit 1
fi
if ! tasklist 2>/dev/null | grep -qi "steam.exe"; then
  echo "STOPPED: Steam is not running."; exit 1
fi
FAMILY="KitsuneUI KitsuneUI_JobPreview KitsuneUI_Practice KitsuneUI_Settings KitsuneUI_Sundown KitsuneUI_Toolbelt20"
for m in $FAMILY zz_KitsuneTipLook; do
  [ -d "$RIG/Mods/$m" ] && { echo "STOPPED: $RIG/Mods already holds a $m folder."; exit 1; }
done

(cd "$HERE/tools/looktest" && dotnet build TipLook.csproj -c Release -nologo -v q 2>&1 | tail -3)
[ -f "$HERE/tools/looktest/bin/Release/KitsuneTipLook.dll" ] || { echo "STOPPED: the look-test mod did not build."; exit 1; }

# Take out everything this run put in, however it ends.
cleanup() {
  for m in $FAMILY zz_KitsuneTipLook; do rm -rf "$RIG/Mods/$m"; done
  echo "the test client's Mods folder is back as it was"
}
trap cleanup EXIT INT TERM

mkdir -p "$RIG/Mods/zz_KitsuneTipLook" "$RIG/logs"
cp "$HERE/tools/looktest/bin/Release/KitsuneTipLook.dll" "$HERE/tools/looktest/ModInfo.xml" "$RIG/Mods/zz_KitsuneTipLook/"
if [ "$WHICH" = worktree ]; then
  for m in $FAMILY; do cp -r "$HERE/$m" "$RIG/Mods/$m"; done
  # so the log says which copy ran
  sed -i 's|<Version value="\([^"]*\)" />|<Version value="\1.999" />|' "$RIG/Mods/KitsuneUI_Sundown/ModInfo.xml"
elif [ "$WHICH" = nosundown ]; then
  mkdir -p "$RIG/Mods/KitsuneUI_Sundown"
  sed -e 's|<Version value="[^"]*" />|<Version value="0.0.0" />|' "$HERE/KitsuneUI_Sundown/ModInfo.xml" > "$RIG/Mods/KitsuneUI_Sundown/ModInfo.xml"
fi

rm -rf "$SHOTS" "$RIG/Saves/Navezgane/KitsuneTipLook"; mkdir -p "$SHOTS"

# The process ids of this test client (the one using this data folder), if running.
ours() {
  powershell.exe -NoProfile -Command "(Get-CimInstance Win32_Process -Filter \"Name='7DaysToDie.exe'\" | Where-Object { \$_.CommandLine -like '*$(basename "$RIG")*' }).ProcessId" 2>/dev/null | tr -d '\r'
}

LOG="$RIG/logs/client-tooltip-$WHICH.txt"
( cd "$GAME" && KITSUNE_TIP_LOOK="$RIGW\\shots\\tooltip-$WHICH" \
    ./7DaysToDie.exe -logfile "$RIGW\\logs\\client-tooltip-$WHICH.txt" \
    "-UserDataFolder=$RIGW" -skipintro -SkipNewsScreen=true -language=english & )
i=0
sleep 20
while [ ! -f "$SHOTS/done.txt" ] && [ $i -lt 100 ]; do
  [ -z "$(ours)" ] && { echo "the test client ended before it wrote a result"; break; }
  sleep 5; i=$((i+1))
done
sleep 8
pids=$(ours)
if [ -n "$pids" ]; then
  echo "the game did not quit by itself: closing it"
  for p in $pids; do taskkill //PID "$p" //F >/dev/null 2>&1 || true; done
  sleep 3
fi
echo "result ($WHICH): $(cat "$SHOTS/done.txt" 2>/dev/null || echo 'no result written')"
grep "Loaded Mod: KitsuneUI" "$LOG" 2>/dev/null | sed 's/^.*Loaded Mod/Loaded Mod/'
grep -E "label:|TIP LINE|PROMPT" "$SHOTS/look.log" 2>/dev/null
