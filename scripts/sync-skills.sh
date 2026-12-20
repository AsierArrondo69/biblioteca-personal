#!/usr/bin/env bash
set -euo pipefail

UPSTREAM_REPO="https://github.com/dotnet/skills.git"
PLUGINS=(dotnet-blazor dotnet-data dotnet-test)
REQUIRED=(configure-auth author-component optimizing-ef-core-queries code-testing)
SKILLS_DIR=".github/skills"
AGENTS_DIR=".github/agents"
MANIFEST=".github/.dotnet-skills-manifest"

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
git clone --depth 1 "$UPSTREAM_REPO" "$TMP/upstream"

mkdir -p "$SKILLS_DIR" "$AGENTS_DIR"

# Elimina solo lo que vino de upstream la vez anterior
if [ -f "$MANIFEST" ]; then
  while read -r p; do [ -n "$p" ] && rm -rf "$p"; done < "$MANIFEST"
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

# Validación: las skills que necesitas deben existir con su SKILL.md
for s in "${REQUIRED[@]}"; do
  if [ ! -f "$SKILLS_DIR/$s/SKILL.md" ]; then
    echo "ERROR: falta $SKILLS_DIR/$s/SKILL.md" >&2
    exit 1
  fi
done

git -C "$TMP/upstream" rev-parse HEAD > .github/.dotnet-skills-upstream-commit
echo "Skills sincronizadas."