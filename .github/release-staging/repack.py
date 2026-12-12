import base64
import copy
import hashlib
import json
import pathlib
import struct
import sys
import zipfile
import zlib

manifest = json.loads(pathlib.Path('.github/release-staging/verified-mods.json').read_text())
entry = next(x for x in manifest if x["mod"] == sys.argv[1])
old = pathlib.Path(entry["oldZip"])
new = pathlib.Path(entry["newZip"])
dll = entry["dll"]

def hash_file(path):
    with path.open('rb') as handle:
        return hashlib.file_digest(handle, 'sha256').hexdigest()

if hash_file(old) != entry["baseSha"]:
    raise SystemExit("Published base archive checksum differs")
delta = zlib.decompress(base64.b64decode(entry["delta"], validate=True))
with zipfile.ZipFile(old) as source:
    assert source.namelist().count(dll) == 1
    original = source.read(dll)
    if hashlib.sha256(original).hexdigest() != entry["oldHash"]:
        raise SystemExit("Published base DLL hash differs: " + hashlib.sha256(original).hexdigest())
    result = bytearray()
    offset = 0
    while offset < len(delta):
        start, size = struct.unpack_from('<Ii', delta, offset)
        offset += 8
        if size >= 0:
            assert start + size <= len(original)
            result.extend(original[start:start + size])
        else:
            assert offset - size <= len(delta)
            result.extend(delta[offset:offset - size])
            offset -= size
    assert hashlib.sha256(result).hexdigest() == entry["newHash"]
    with zipfile.ZipFile(new, 'w') as target:
        for asset in source.infolist():
            assert not any(x in {'saves', 'userdata', 'state'} for x in asset.filename.lower().split('/'))
            target.writestr(copy.copy(asset), result if asset.filename == dll else source.read(asset))
    with zipfile.ZipFile(new) as target:
        assert target.testzip() is None and target.read(dll) == result
        assert source.namelist() == target.namelist()
        assert [x.filename for x,y in zip(source.infolist(), target.infolist()) if x.CRC != y.CRC] == [dll]
print(f"PACKAGE {new.name} {new.stat().st_size} {hash_file(new)}")
