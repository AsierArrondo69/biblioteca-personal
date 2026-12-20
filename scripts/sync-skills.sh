#!/usr/bin/env bash
set -euo pipefail

UPSTREAM_REPO="https://github.com/dotnet/skills.git"
PLUGINS=(dotnet-blazor dotnet-data dotnet-test)
SKILLS_DIR=".github/skills"
AGENTS_DIR=".github/agents"
MANIFEST=".github/.dotnet-skills-manifest"
REPORT="${RUNNER_TEMP:-/tmp}/sync-report.md"

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
git clone --depth 1 "$UPSTREAM_REPO" "$TMP/upstream"

mkdir -p "$SKILLS_DIR" "$AGENTS_DIR"

# Guarda la lista anterior y elimina lo que vino de upstream
if [ -f "$MANIFEST" ]; then
  sort "$MANIFEST" > "$TMP/old"
  while read -r p; do
    if [ -n "$p" ]; then rm -rf "$p"; fi
  done < "$MANIFEST"
else
  : > "$TMP/old"
fi
: > "$MANIFEST"

for plugin in "${PLUGINS[@]}"; do
  src="$TMP/upstream/plugins/$plugin"
  if [ ! -d "$src/skills" ]; then
    echo "ERROR: no existe plugins/$plugin/skills. Upstream cambió su estructura." >&2
    exit 1
  fi

  for dir in "$src"/skills/*/; do
    name="$(basename "$dir")"
    if [ -e "$SKILLS_DIR/$name" ]; then
      echo "ERROR: $SKILLS_DIR/$name ya existe y no viene de upstream." >&2
      exit 1
    fi
    cp -r "$dir" "$SKILLS_DIR/$name"
    echo "$SKILLS_DIR/$name" >> "$MANIFEST"
  done

  for f in "$src"/agents/*.agent.md; do
    [ -e "$f" ] || continue
    cp "$f" "$AGENTS_DIR/$(basename "$f")"
    echo "$AGENTS_DIR/$(basename "$f")" >> "$MANIFEST"
  done
done

if [ ! -s "$MANIFEST" ]; then
  echo "ERROR: no se copió ninguna skill." >&2
  exit 1
fi

# Aviso (no error) si alguna carpeta de skill no tiene SKILL.md
while read -r p; do
  case "$p" in
    "$SKILLS_DIR"/*)
      if [ ! -f "$p/SKILL.md" ]; then
        echo "::warning::$p no tiene SKILL.md (¿carpeta de referencia?)"
      fi
      ;;
  esac
done < "$MANIFEST"

# Informe de cambios para el cuerpo del PR
sort "$MANIFEST" > "$TMP/new"
{
  echo "Actualización automática desde dotnet/skills."
  echo "Commit de origen: $(git -C "$TMP/upstream" rev-parse HEAD)"
  echo
  echo "### Añadidas"
  comm -13 "$TMP/old" "$TMP/new" | sed 's/^/- /'
  echo
  echo "### Eliminadas o renombradas"
  comm -23 "$TMP/old" "$TMP/new" | sed 's/^/- /'
  echo
  echo "Revisa el diff antes de fusionar."
} > "$REPORT"
cat "$REPORT"