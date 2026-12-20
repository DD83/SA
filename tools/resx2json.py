#!/usr/bin/env python3
"""Converte i testi tradotti del vecchio sito (App_GlobalResources/*.resx) nei file
frontend/public/i18n/<lingua>.json usati dalla nuova applicazione.

Uso (dalla cartella principale del repository):
    python3 tools/resx2json.py

I testi aggiunti a mano nella nuova applicazione stanno in frontend/src/i18n/<lingua>.json
e hanno la precedenza su quelli del vecchio sito.
"""
import json
import pathlib
import xml.etree.ElementTree as ET

RADICE = pathlib.Path(__file__).resolve().parent.parent
RISORSE = RADICE / "legacy/SAwebMulti/SAWeb/App_GlobalResources"
AGGIUNTE = RADICE / "frontend/src/i18n"
DESTINAZIONE = RADICE / "frontend/public/i18n"

LINGUE = {"it": "", "pt": ".pt-PT", "fr": ".fr-FR", "ro": ".ro-RO"}
FILE = ["Common", "Reports"]


def leggi(percorso: pathlib.Path) -> dict[str, str]:
    if not percorso.exists():
        return {}
    radice = ET.parse(percorso).getroot()
    testi = {}
    for d in radice.findall("data"):
        v = d.find("value")
        if d.get("type") is None and v is not None and v.text:
            testi[d.get("name")] = v.text.strip()
    return testi


def main() -> None:
    DESTINAZIONE.mkdir(parents=True, exist_ok=True)
    base: dict[str, str] = {}
    for lingua, suffisso in LINGUE.items():
        # Come .NET: se un testo manca nella lingua scelta si usa quello italiano.
        testi: dict[str, str] = dict(base)
        for nome in FILE:
            testi.update(leggi(RISORSE / f"{nome}{suffisso}.resx"))
        aggiunte = AGGIUNTE / f"{lingua}.json"
        if aggiunte.exists():
            testi.update(json.loads(aggiunte.read_text(encoding="utf-8")))
        if lingua == "it":
            base = dict(testi)
        out = DESTINAZIONE / f"{lingua}.json"
        out.write_text(json.dumps(dict(sorted(testi.items())), ensure_ascii=False, indent=1) + "\n", encoding="utf-8")
        print(f"{out.relative_to(RADICE)}: {len(testi)} testi")


if __name__ == "__main__":
    main()
