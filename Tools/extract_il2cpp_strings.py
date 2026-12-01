#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Быстрое извлечение строковых литералов из global-metadata.dat (IL2CPP Unity 6 / v31).
Только UTF-8 (errors='replace'), без медленного cp932. Только чтение.
"""
import struct, sys, os, re

def ri(buf, off):
    return struct.unpack_from('<i', buf, off)[0]

def main():
    path = sys.argv[1]
    outdir = sys.argv[2]
    os.makedirs(outdir, exist_ok=True)
    buf = open(path, 'rb').read()

    version = ri(buf, 4)
    strlit_off = ri(buf, 8)
    strlit_size = ri(buf, 12)
    data_off = ri(buf, 16)
    data_size = ri(buf, 20)
    str_off = ri(buf, 24)
    str_size = ri(buf, 28)
    print(f"version={version} lits={strlit_size//8} names={str_size//8}")

    def dump(off, size, filename):
        n = size // 8
        data = buf[data_off:data_off+data_size]
        with open(os.path.join(outdir, filename), 'w', encoding='utf-8') as f:
            for i in range(n):
                di = ri(buf, off + i*8)
                ln = ri(buf, off + i*8 + 4)
                if 0 <= di < data_size and 0 <= ln <= data_size - di:
                    raw = data[di:di+ln]
                    f.write(raw.decode('utf-8', 'replace').replace('\x00', '') + '\n')
        print(f"wrote {filename} ({n} entries)")

    dump(strlit_off, strlit_size, 'metadata_string_literals.txt')
    dump(str_off, str_size, 'metadata_names.txt')

    # фильтр кандидатов "отображаемый текст" из литералов
    letter = re.compile(r'[A-Za-z\u0410-\u044f\u0401\u0451\u3040-\u30ff\u4e00-\u9fff]')
    lits = open(os.path.join(outdir, 'metadata_string_literals.txt'), encoding='utf-8').read().splitlines()
    def disp(s):
        s = s.strip()
        if not s or len(s) > 300 or not letter.search(s):
            return False
        if ' ' in s or '\n' in s:
            return True
        if re.fullmatch(r"[A-Z][A-Za-z'\-\.]{1,20}", s):
            return True
        if re.fullmatch(r"[A-Za-z0-9 .,!?%:/()'\"&+=\-\u0400-\u04ff\u3040-\u30ff]{2,80}", s):
            return True
        return False
    cand = sorted({s for s in lits if disp(s)})
    with open(os.path.join(outdir, 'metadata_string_literals_candidates.txt'), 'w', encoding='utf-8') as f:
        f.write('\n'.join(cand) + '\n')
    print(f"candidates={len(cand)}")

if __name__ == '__main__':
    main()
