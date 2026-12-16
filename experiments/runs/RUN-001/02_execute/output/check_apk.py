"""Inspect the built APK from the checkout root, without connecting to a device."""
from pathlib import Path
from zipfile import ZipFile
from hashlib import sha256
import re

apk = Path("Builds/PixelPathT15.apk")
with ZipFile(apk) as archive:
    assert archive.testzip() is None, "APK ZIP integrity failed"
    names = archive.namelist()
    assert "lib/arm64-v8a/libil2cpp.so" in names
    xr = [n for n in names if "lib/arm64-v8a/" in n and "openxr" in n.lower()]
    assert xr, "OpenXR native library missing"
    manifest = archive.read("AndroidManifest.xml")
    for item in ["org.pixelpath.t15", "com.oculus.permission.HAND_TRACKING",
                 "com.oculus.intent.category.VR", "quest2"]:
        assert any(item.encode(codec) in manifest for codec in ("utf-16-le","utf-8")), item
        print("Manifest contains", item)
    print("ARM64", xr)
    print("ZIP CRC passed", len(names), "entries")
    print("Bytes", apk.stat().st_size)
    print("SHA256", sha256(apk.read_bytes()).hexdigest())
