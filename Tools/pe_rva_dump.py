#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Дамп байт PE-файла по RVA. READ-ONLY.
Использование: python pe_rva_dump.py <файл> <rva_hex> [len]"""
import sys, struct

def rva_to_offset(sections, rva):
    for name, vsize, vaddr, rawsize, rawptr in sections:
        if vaddr <= rva < vaddr + max(vsize, rawsize):
            return rawptr + (rva - vaddr)
    return None

def main():
    path = sys.argv[1]
    rva = int(sys.argv[2], 16)
    length = int(sys.argv[3], 10) if len(sys.argv) > 3 else 32
    data = open(path, 'rb').read()
    e_lfanew = struct.unpack_from('<I', data, 0x3C)[0]
    nsec = struct.unpack_from('<H', data, e_lfanew+6)[0]
    opt_size = struct.unpack_from('<H', data, e_lfanew+20)[0]
    opt_off = e_lfanew + 24
    sec_off = opt_off + opt_size
    sections = []
    for i in range(nsec):
        s = sec_off + i*40
        name = data[s:s+8].rstrip(b'\0').decode('latin1','replace')
        vsize, vaddr, rawsize, rawptr = struct.unpack_from('<IIII', data, s+8)
        sections.append((name, vsize, vaddr, rawsize, rawptr))
    off = rva_to_offset(sections, rva)
    print(f"RVA 0x{rva:X} -> file offset 0x{off:X}" if off is not None else "RVA not in any section")
    if off is None: return
    for i in range(0, length, 16):
        chunk = data[off+i:off+i+16]
        hexs = ' '.join(f'{b:02X}' for b in chunk)
        ascii_ = ''.join(chr(b) if 32 <= b < 127 else '.' for b in chunk)
        print(f"  {i:02X}: {hexs:<48} {ascii_}")

if __name__ == '__main__':
    main()
