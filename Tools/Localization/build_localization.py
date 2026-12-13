"""Doğa Kahramanı - yerelleştirme derleyicisi.

strings.py içindeki TR / EN / DE metinlerden Unity'nin okuduğu
Assets/Resources/Localization/{tr,en,de}.json dosyalarını üretir.

Kullanım:  python3 Tools/Localization/build_localization.py
"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from strings import S  # noqa: E402

OUT = os.path.normpath(os.path.join(HERE, "..", "..", "Assets", "Resources", "Localization"))
LANGS = ["tr", "en", "de"]


def main():
    for key, values in S.items():
        if len(values) != len(LANGS) or not all(v.strip() for v in values):
            raise SystemExit(f"Eksik çeviri: {key}")
    os.makedirs(OUT, exist_ok=True)
    for i, lang in enumerate(LANGS):
        entries = [{"k": k, "v": v[i]} for k, v in S.items()]
        with open(os.path.join(OUT, f"{lang}.json"), "w", encoding="utf-8") as f:
            f.write('{\n  "entries": [\n')
            f.write(",\n".join("    " + json.dumps(e, ensure_ascii=False) for e in entries))
            f.write("\n  ]\n}\n")
    print(f"{len(S)} anahtar x {len(LANGS)} dil -> {OUT}")


if __name__ == "__main__":
    main()
