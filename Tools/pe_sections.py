#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Дамп таблицы секций PE. READ-ONLY."""
import sys, struct

def main():
    path = sys.argv[1]
    data = open(path, 'rb').read()
    e_lfanew = struct.unpack_from('<I', data, 0x3C)[0]
    nsec = struct.unpack_from('<H', data, e_lfanew+6)[0]
    opt_size = struct.unpack_from('<H', data, e_lfanew+20)[0]
    opt_off = e_lfanew + 24
    sec_off = opt_off + opt_size
    print(f"{'name':<10} {'vsize':>10} {'vaddr':>10} {'rawsize':>10} {'rawptr':>10}")
    for i in range(nsec):
        s = sec_off + i*40
        name = data[s:s+8].rstrip(b'\0').decode('latin1','replace')
        vsize, vaddr, rawsize, rawptr = struct.unpack_from('<IIII', data, s+8)
        print(f"{name:<10} 0x{vsize:08X} 0x{vaddr:08X} 0x{rawsize:08X} 0x{rawptr:08X}")

if __name__ == '__main__':
    main()
