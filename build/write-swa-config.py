"""Write staticwebapp.config.json into the published site.

The Content-Security-Policy allows inline scripts only by hash. index.html
contains inline scripts (theme bootstrap, Blazor start fallback) and an import
map that the .NET build generates with fresh fingerprints on every build, so
the hashes are computed from the published index.html instead of being
hard-coded.

Usage: python write-swa-config.py <config template> <published wwwroot>
"""

import base64
import hashlib
import re
import sys
from pathlib import Path

PLACEHOLDER = "__CSP_SCRIPT_HASHES__"

# Inline <script> elements without src. JSON-LD and other data blocks are not
# executed, so CSP does not apply to them.
SCRIPT_RE = re.compile(r"<script(?P<attrs>[^>]*)>(?P<body>.*?)</script>", re.DOTALL | re.IGNORECASE)
DATA_TYPES = ("application/ld+json", "application/json")


def inline_script_hashes(html: str) -> list[str]:
    hashes = []
    for match in SCRIPT_RE.finditer(html):
        attrs = match.group("attrs").lower()
        if "src=" in attrs or any(t in attrs for t in DATA_TYPES):
            continue
        digest = hashlib.sha256(match.group("body").encode("utf-8")).digest()
        token = f"'sha256-{base64.b64encode(digest).decode('ascii')}'"
        if token not in hashes:
            hashes.append(token)
    return hashes


def main() -> int:
    if len(sys.argv) != 3:
        print(__doc__)
        return 2

    template = Path(sys.argv[1])
    site = Path(sys.argv[2])
    html = (site / "index.html").read_text(encoding="utf-8")

    config = template.read_text(encoding="utf-8")
    if PLACEHOLDER not in config:
        print(f"error: {PLACEHOLDER} not found in {template}", file=sys.stderr)
        return 1

    hashes = inline_script_hashes(html)
    target = site / "staticwebapp.config.json"
    target.write_text(config.replace(PLACEHOLDER, " ".join(hashes)), encoding="utf-8")
    print(f"wrote {target} with {len(hashes)} script hash(es)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
