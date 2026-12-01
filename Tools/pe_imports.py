#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Анализатор импортов PE: выводит список DLL, которые импортирует PE-файл.
READ-ONLY. Использование: python pe_imports.py <файл> [<файл> ...]
"""
import sys, struct

def rva_to_offset(sections, rva):
    for name, vsize, vaddr, rawsize, rawptr in sections:
        if vaddr <= rva < vaddr + max(vsize, rawsize):
            return rawptr + (rva - vaddr)
    return None

def parse(path):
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
    dlls = []
    if import_rva:
        off = rva_to_offset(sections, import_rva)
        if off is not None:
            # каждый дескриптор: 20 байт, заканчивается нулями
            i = 0
            while True:
                desc = off + i*20
                if desc + 20 > len(data): break
                # OriginalFirstThunk, TimeDateStamp, ForwarderChain, Name, FirstThunk
                oft, td, fc, name_rva, ft = struct.unpack_from('<IIIII', data, desc)
                if oft == 0 and td == 0 and fc == 0 and name_rva == 0 and ft == 0:
                    break
                no = rva_to_offset(sections, name_rva)
                if no is not None:
                    end = data.find(b'\0', no)
                    dlls.append(data[no:end].decode('latin1','replace'))
                i += 1
                if i > 256: break
    return sorted(set(dlls))

for path in sys.argv[1:]:
    print('=' * 60)
    print('FILE:', path)
    try:
        for d in parse(path):
            print('  ', d)
    except Exception as e:
        print('  ERR:', e)
