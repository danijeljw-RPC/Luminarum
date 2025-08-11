#!/usr/bin/env bash
set -euo pipefail

base="https://steve-p.org/cards/pix"
urls=()

# Major Arcana (T-00 .. T-21)
for i in $(seq -w 0 21); do
  urls+=("$base/RWSa-T-$i.png")
done

# Minor Arcana suits
for s in P W C S; do
  urls+=("$base/RWSa-$s-0A.png")
  for n in $(seq -w 2 10); do
    urls+=("$base/RWSa-$s-$n.png")
  done
  urls+=("$base/RWSa-$s-J1.png" "$base/RWSa-$s-J2.png" "$base/RWSa-$s-QU.png" "$base/RWSa-$s-KI.png")
done

# Download in parallel (tweak -P for concurrency)
printf "%s\n" "${urls[@]}" \
| xargs -n1 -P8 -I{} curl -sS -f -O --remote-time "{}"

echo "✅ Done"
