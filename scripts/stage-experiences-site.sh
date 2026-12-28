#!/usr/bin/env bash
set -euo pipefail

source_dir="${EXPERIENCES_SOURCE_DIR:-ExperiencesSource}"
destination="${WEBPAGE_EXPERIENCES_DESTINATION:-TheSingularityWorkshop/wwwroot/experiences/observatory}"
site_source="$source_dir/docs/site"
domain_shell_source="TheSingularityWorkshop/wwwroot/hosted-routes/sudoku-domain/index.html"
player_shell_source="TheSingularityWorkshop/wwwroot/hosted-routes/sudoku-player/index.html"
source_sha="$(git -C "$source_dir" rev-parse HEAD)"
expected_destination="TheSingularityWorkshop/wwwroot/experiences/observatory"
if [[ "$destination" != "$expected_destination" ]]; then
  echo "Refusing to replace an unexpected Experiences destination: $destination" >&2
  exit 1
fi
soldier_field_index="TheSingularityWorkshop/wwwroot/experiences/soldier-field/index.html"
test -s "$soldier_field_index"
soldier_field_sha_before="$(sha256sum "$soldier_field_index" | cut -d ' ' -f1)"

test -s "$site_source/index.html"
test -s "$site_source/sudoku/index.html"
test -s "$domain_shell_source"
test -s "$player_shell_source"
rm -rf "$destination"
mkdir -p "$destination"
cp -R "$site_source/." "$destination/"
mkdir -p "$destination/sudoku/domain" "$destination/sudoku/play"
cp "$domain_shell_source" "$destination/sudoku/domain/index.html"
cp "$player_shell_source" "$destination/sudoku/play/index.html"

python3 - "$destination" "$source_sha" <<'PY'
from pathlib import Path
import re
import sys

root = Path(sys.argv[1])
source_sha = sys.argv[2]
pages = sorted(root.rglob("*.html"))
if not pages:
    raise SystemExit("Experiences Observatory staging found no HTML pages.")

style = """<style id="workshop-jazz-hands-style">
#workshop-jazz-hands{position:fixed;left:12px;bottom:12px;z-index:2147483000;display:flex;align-items:center;gap:8px;padding:7px 11px;border:1px solid rgba(255, 207, 92, .72);border-radius:999px;background:rgba(14, 10, 24, .92);color:#ffe7a6;text-decoration:none;box-shadow:0 0 22px rgba(255, 190, 70, .24);font:800 10px/1.2 ui-monospace,Consolas,monospace;letter-spacing:.14em}
#workshop-jazz-hands .hands{display:inline-block;font:normal 22px/1 system-ui,sans-serif;transform-origin:50% 70%;animation:workshop-jazz 1.8s ease-in-out infinite}
@keyframes workshop-jazz{0%,100%{transform:rotate(-9deg) scale(1)}50%{transform:rotate(9deg) scale(1.12)}}
@media(prefers-reduced-motion:reduce){#workshop-jazz-hands .hands{animation:none}}
@media(max-width:520px){#workshop-jazz-hands{left:7px;bottom:7px}}
</style>"""
mark = '<a id="workshop-jazz-hands" href="https://trentbest.github.io/StoryBuilder/" aria-label="Jazz hands: explore the connected repository story"><span class="hands" aria-hidden="true">👐</span><span>JAZZ HANDS</span></a>'

for page in pages:
    html = page.read_text(encoding="utf-8")
    if 'id="workshop-jazz-hands"' not in html:
        if "</head>" not in html or "</body>" not in html:
            raise SystemExit(f"Cannot stamp Jazz Hands into malformed page: {page}")
        html = html.replace("</head>", style + "\n</head>", 1)
        html = html.replace("</body>", mark + "\n</body>", 1)
    page.write_text(html, encoding="utf-8")

landing = root / "sudoku/landing.html"
html = landing.read_text(encoding="utf-8")
launch = '<a class="button primary" id="webpage-sudoku-domain-play" href="./play/">Play the domain-backed game ↗</a>'
domain_link_pattern = re.compile(r'<a\b(?=[^>]*\bid="webpage-sudoku-domain-lab")[^>]*>.*?</a>', re.DOTALL)
domain_link_match = domain_link_pattern.search(html)
if not domain_link_match:
    domain_link_match = re.search(r'<a\b(?=[^>]*href="./domain/")[^>]*>.*?</a>', html, re.DOTALL)
    if not domain_link_match:
        raise SystemExit("Sudoku landing page is missing its Domain Lab destination.")
    domain_link = domain_link_match.group(0)
    domain_link = re.sub(r'<a\b', '<a id="webpage-sudoku-domain-lab"', domain_link, count=1)
    html = html[:domain_link_match.start()] + domain_link + html[domain_link_match.end():]
if 'id="webpage-sudoku-domain-play"' not in html:
    enter_link = re.search(r'<a\b(?=[^>]*href="./index.html")[^>]*>.*?</a>', html, re.DOTALL)
    if not enter_link:
        raise SystemExit("Sudoku landing page is missing its direct game entry.")
    html = html[:enter_link.end()] + "\n" + launch + html[enter_link.end():]
if 'id="webpage-experience-provenance"' not in html:
    provenance_style = """<style id="webpage-experience-provenance-style">
#webpage-experience-provenance{display:block;margin-top:10px;padding:8px 10px;border:1px solid #8de5bd55;border-radius:8px;color:#aab8d0;font:10px/1.5 ui-monospace,Consolas,monospace}
#webpage-experience-provenance a{color:#8de5bd;overflow-wrap:anywhere}
</style>"""
    provenance = (
        '<span id="webpage-experience-provenance">HOSTED BY WEBPAGE · '
        '<a id="webpage-return-to-workshop" href="../../../index.html">RETURN TO WORKSHOP</a> · '
        'EXPERIENCES SOURCE '
        f'<a id="webpage-experience-source-link" href="https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/{source_sha}/docs/site/sudoku" target="_blank" rel="noopener noreferrer">{source_sha[:12]}</a>'
        '</span>'
    )
    if "</head>" not in html or "</footer>" not in html:
        raise SystemExit("Sudoku landing page is missing its expected head/footer host insertion points.")
    html = html.replace("</head>", provenance_style + "\n</head>", 1)
    html = html.replace("</footer>", provenance + "\n</footer>", 1)
landing.write_text(html, encoding="utf-8")

if 'id="webpage-experience-provenance"' not in landing.read_text(encoding="utf-8"):
    raise SystemExit("Sudoku landing page is missing its exact-source host provenance.")
if 'id="webpage-sudoku-domain-play"' not in landing.read_text(encoding="utf-8"):
    raise SystemExit("Sudoku landing page is missing its domain-backed player handoff.")
if 'id="webpage-sudoku-domain-lab"' not in landing.read_text(encoding="utf-8"):
    raise SystemExit("Sudoku landing page is missing its Domain Lab handoff.")

for page in pages:
    html = page.read_text(encoding="utf-8")
    if html.count('id="workshop-jazz-hands"') != 1 or html.count('id="workshop-jazz-hands-style"') != 1:
        raise SystemExit(f"Jazz Hands signature missing or duplicated: {page}")

if 'id="webpage-experience-provenance"' not in landing.read_text(encoding="utf-8"):
    raise SystemExit("Sudoku landing page is missing its exact-source host provenance.")
if 'id="webpage-sudoku-domain-play"' not in landing.read_text(encoding="utf-8"):
    raise SystemExit("Sudoku landing page is missing its domain-backed player handoff.")

print(f"Staged {len(pages)} Experiences Observatory HTML pages from {source_sha}.", file=sys.stderr)
PY

test -s "$destination/sudoku/domain/index.html"
test -s "$destination/sudoku/play/index.html"
soldier_field_sha_after="$(sha256sum "$soldier_field_index" | cut -d ' ' -f1)"
if [[ "$soldier_field_sha_before" != "$soldier_field_sha_after" ]]; then
  echo "Staging modified the pre-existing Soldier Field Experience." >&2
  exit 1
fi
echo "Preserved Soldier Field Experience ($soldier_field_sha_after)." >&2

printf '%s\n' "$source_sha"
