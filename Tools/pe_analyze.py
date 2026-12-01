#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Диагностика PE-бинарников игры NEKOPARA Sekai Connect (READ-ONLY, ничего не изменяет).
Выводит: SHA256, архитектуру PE, секции, и экспортируемые функции (с фильтром il2cpp_*).
Использование: python pe_analyze.py <файл> [<файл> ...]
"""
import sys, os, hashlib, struct

def rva_to_offset(sections, rva):
    for name, vsize, vaddr, rawsize, rawptr in sections:
        if vaddr <= rva < vaddr + max(vsize, rawsize):
            return rawptr + (rva - vaddr)
    return None

def parse_pe(path):
    with open(path, 'rb') as f:
        data = f.read()  # для экспорта читаем целиком; это контролируемо
    # DOS header
    if data[:2] != b'MZ':
        return {'error': 'not a PE (no MZ)'}
    e_lfanew = struct.unpack_from('<I', data, 0x3C)[0]
    if data[e_lfanew:e_lfanew+4] != b'PE\0\0':
        return {'error': 'not a PE (no PE sig)'}
    machine = struct.unpack_from('<H', data, e_lfanew+4)[0]
    nsec = struct.unpack_from('<H', data, e_lfanew+6)[0]
    opt_size = struct.unpack_from('<H', data, e_lfanew+20)[0]
    opt_off = e_lfanew + 24
    magic = struct.unpack_from('<H', data, opt_off)[0]  # 0x20b = PE32+
    is64 = (magic == 0x20b)
    # data directories
    if is64:
        dd_off = opt_off + 112  # 64-bit optional header data dir offset
    else:
        dd_off = opt_off + 96
    export_rva, export_size = struct.unpack_from('<II', data, dd_off + 0*8)
    # sections
    sec_off = opt_off + opt_size
    sections = []
    for i in range(nsec):
        s = sec_off + i*40
        name = data[s:s+8].rstrip(b'\0').decode('latin1', 'replace')
        vsize, vaddr, rawsize, rawptr = struct.unpack_from('<IIII', data, s+8)
        sections.append((name, vsize, vaddr, rawsize, rawptr))
    # exports
    exports = []
    if export_rva and export_size:
        exp_off = rva_to_offset(sections, export_rva)
        if exp_off is not None:
            nnames = struct.unpack_from('<I', data, exp_off+24)[0]
            addr_of_names = struct.unpack_from('<I', data, exp_off+32)[0]
            names_off = rva_to_offset(sections, addr_of_names)
            if names_off is not None:
                for i in range(nnames):
                    name_rva = struct.unpack_from('<I', data, names_off + i*4)[0]
                    no = rva_to_offset(sections, name_rva)
                    if no is not None:
                        end = data.find(b'\0', no)
                        exports.append(data[no:end].decode('latin1', 'replace'))
    return {
        'machine': hex(machine),
        'is64': is64,
        'size': len(data),
        'sections': [s[0] for s in sections],
        'n_exports': len(exports),
        'exports': exports,
    }

def sha256(path):
    h = hashlib.sha256()
    with open(path, 'rb') as f:
        for chunk in iter(lambda: f.read(1024*1024), b''):
            h.update(chunk)
    return h.hexdigest()

def main():
    files = sys.argv[1:]
    for path in files:
        print('=' * 70)
        print('FILE:', path)
        print('SIZE:', os.path.getsize(path))
        print('SHA256:', sha256(path))
        info = parse_pe(path)
        if 'error' in info:
            print('PE:', info['error'])
            continue
        print('machine:', info['machine'], '| x64:', info['is64'])
        print('sections:', ', '.join(info['sections']))
        print('total exports:', info['n_exports'])
        il2cpp = [e for e in info['exports'] if 'il2cpp' in e.lower()]
        print('il2cpp_* exports:', len(il2cpp))
        for e in il2cpp:
            print('   ', e)
        # ключевые не-il2cpp экспорты
        interesting = [e for e in info['exports'] if any(k in e for k in ('codegen', 'Register', 'UnityMain', 'Bootstrap'))]
        print('интересные (не-il2cpp):', len(interesting))
        for e in interesting[:40]:
            print('   ', e)

if __name__ == '__main__':
    main()
