import json
from pathlib import Path
packages = sorted(Path("Packages").glob("*/package.json"))
assert len(packages) == 5
for p in packages:
    data = json.loads(p.read_text())
    assert data["name"] == p.parent.name
    assert data["version"] == "0.1.0-preview.1"
    for a in p.parent.rglob("*.asmdef"):
        json.loads(a.read_text())
    assert list(p.parent.rglob("*.cs"))
    assert (p.parent / "Tests/Editor/PackageTests.cs").exists()
print("Package structure validated (not Unity compilation)")
