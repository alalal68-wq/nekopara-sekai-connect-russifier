#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Детальный анализатор импортов PE: DLL + список импортируемых функций.
READ-ONLY. Использование: python pe_imports_detail.py <файл> [<dll-фильтр>]
"""
import sys, struct

def rva_to_offset(sections, rva):
    for name, vsize, vaddr, rawsize, rawptr in sections:
        if vaddr <= rva < vaddr + max(vsize, rawsize):
            return rawptr + (rva - vaddr)
    return None

def parse(path, dll_filter=None):
    data = open(path, 'rb').read()
    e_lfanew = struct.unpack_from('<I', data, 0x3C)[0]
    nsec = struct.unpack_from('<H', data, e_lfanew+6)[0]
    opt_size = struct.unpack_from('<H', data, e_lfanew+20)[0]
    opt_off = e_lfanew + 24
    magic = struct.unpack_from('<H', data, opt_off)[0]
    is64 = (magic == 0x20b)
    dd_off = opt_off + (112 if is64 else 96)
    import_rva, import_size = struct.unpack_from('<II', data, dd_off + 1*8)
    sec_off = opt_off + opt_size
    sections = []
    for i in range(nsec):
        s = sec_off + i*40
        name = data[s:s+8].rstrip(b'\0').decode('latin1','replace')
        vsize, vaddr, rawsize, rawptr = struct.unpack_from('<IIII', data, s+8)
        sections.append((name, vsize, vaddr, rawsize, rawptr))

    result = {}
    if import_rva:
        off = rva_to_offset(sections, import_rva)
        if off is not None:
            i = 0
            while True:
                desc = off + i*20
                if desc + 20 > len(data): break
                oft, td, fc, name_rva, ft = struct.unpack_from('<IIIII', data, desc)
                if oft == 0 and name_rva == 0: break
                no = rva_to_offset(sections, name_rva)
                dllname = ''
                if no is not None:
                    end = data.find(b'\0', no)
                    dllname = data[no:end].decode('latin1','replace')
                # перечислить функции из ILT/INT (OriginalFirstThunk)
                funcs = []
                thunk_rva = oft if oft else ft
                t_off = rva_to_offset(sections, thunk_rva)
                if t_off is not None:
                    j = 0
                    while True:
                        entry = t_off + j*8
                        if entry + 8 > len(data): break
                        val = struct.unpack_from('<Q', data, entry)[0]
                        if val == 0: break
                        if not (val & (1 << 63)):  # import by name
                            hint_name_rva = val & 0x7FFFFFFF
                            hno = rva_to_offset(sections, hint_name_rva)
                            if hno is not None:
                                # hint (2 bytes) + name
                                end = data.find(b'\0', hno+2)
                                funcs.append(data[hno+2:end].decode('latin1','replace'))
                        else:
                            funcs.append("ordinal#" + str(val & 0xFFFF))
                        j += 1
                        if j > 4096: break
                if dll_filter and dll_filter.lower() not in dllname.lower():
                    i += 1; continue
                result[dllname] = funcs
                i += 1
                if i > 256: break
    return result

for path in sys.argv[1:]:
    flt = sys.argv[2] if len(sys.argv) > 2 else None
    print('=' * 60)
    print('FILE:', path)
    for dll, funcs in parse(path, flt).items():
        print('  DLL:', dll, f'({len(funcs)} funcs)')
        for f in funcs:
            print('      ', f)
