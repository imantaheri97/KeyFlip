"""Read the Windows x64 keyboard tables without installing or activating layouts."""
import ctypes as c
import json
from pathlib import Path
assert c.sizeof(c.c_void_p)==8
def keys(name):
    lib = c.WinDLL(name)
    lib.KbdLayerDescriptor.restype = c.c_void_p
    base = lib.KbdLayerDescriptor()
    ptr = lambda a:c.c_void_p.from_address(a).value
    b = lambda a:c.c_ubyte.from_address(a).value
    w = lambda a:c.c_ushort.from_address(a).value
    tables = ptr(base+8)
    m = {}
    while ptr(tables):
        row = ptr(tables)
        while b(row):
            m[b(row)] = [chr(w(row+2+i*2)) for i in range(b(tables+8))]
            row += b(tables+9)
        tables += 16
    if b(base+84):
        lig = ptr(base+88)
        while b(lig):
            m[b(lig)][w(lig+2)] = c.wstring_at(lig+4,b(base+84))
            lig += b(base+85)
    scan = ptr(base+48)
    return [m[w(scan+2*s)&255][i] for i in (0,1)
            for s in [41,*range(2,14),*range(16,28),43,*range(30,41),*range(44,54),57]]
Path('tests/keys.json').write_text(json.dumps([keys(k) for k in ['kbdus','kbdfa','kbdfar']],indent=2))
