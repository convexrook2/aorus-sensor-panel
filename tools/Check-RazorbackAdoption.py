"""Check the accepted Razorback export, portrait and plume across both apps."""
import gzip
import hashlib
import json
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets/Models/Source/Razorback-v5"
ACCEPTED = "e9f760f2cefe8d2cbe95e201da01713d851213bc53349dcd5a8889191167aa47"


def read(path):
    return json.loads(path.read_text(encoding="utf-8"))


def sha(data):
    return hashlib.sha256(data).hexdigest()


def main():
    acceptance = read(SOURCE / "owner-acceptance.json")
    assert acceptance["accepted"] and acceptance["glbSha256"] == ACCEPTED
    assert sha((SOURCE / "Razorback-v5.blend").read_bytes()) == acceptance["editableSourceSha256"]
    raw = gzip.decompress((SOURCE / "Razorback-v5.glb.gz").read_bytes())
    assert sha(raw) == ACCEPTED
    size = struct.unpack_from("<I", raw, 12)[0]
    model = json.loads(raw[20:20 + size])
    assert len(model["extensions"]["KHR_lights_punctual"]["lights"]) == 15
    assert sum("KHR_lights_punctual" in n.get("extensions", {}) for n in model["nodes"]) == 15
    drive = read(SOURCE / "engines.json")
    assert drive["modelSha256"] == ACCEPTED and len(drive["engines"]) == 1
    for folder in (ROOT / "FleetStudio", ROOT / "Assets/FleetViewer"):
        entry = next(r for r in read(folder / "catalog.json") if r["id"] == "Razorback")
        assert entry["sha256"] == ACCEPTED and entry["triangles"] == 1_105_329 and entry["lights"] == 15
        assert gzip.decompress((folder / entry["model"]).read_bytes()) == raw
        assert read(folder / "engines.json")["Razorback"] == drive
    portraits = ROOT / "Assets/FleetViewer/portraits"
    portrait = next(r for r in read(portraits / "index.json")["portraits"] if r["id"] == "Razorback")
    assert portrait["sourceSha256"] == ACCEPTED
    assert portrait["sha256"] == sha((portraits / "Razorback.png").read_bytes())
    print("PASS: Razorback V5 exact model, 15 lights, one registered plume and matching portrait in both bundles.")


if __name__ == "__main__":
    main()
