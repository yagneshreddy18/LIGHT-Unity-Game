from pathlib import Path
import sys
from zipfile import ZipFile
from xml.etree import ElementTree as ET


NS = {"w": "http://schemas.openxmlformats.org/wordprocessingml/2006/main"}


def extract_text_from_xml(xml_bytes: bytes) -> str:
    root = ET.fromstring(xml_bytes)
    parts = []
    for elem in root.iter():
        if elem.tag == f"{{{NS['w']}}}t" and elem.text:
            parts.append(elem.text)
        elif elem.tag in {
            f"{{{NS['w']}}}tab",
        }:
            parts.append("\t")
        elif elem.tag in {
            f"{{{NS['w']}}}br",
            f"{{{NS['w']}}}cr",
            f"{{{NS['w']}}}p",
        }:
            parts.append("\n")
    return "".join(parts)


def main() -> int:
    path = Path(sys.argv[1])
    with ZipFile(path) as zf:
        for name in sorted(zf.namelist()):
            if not name.startswith("word/") or not name.endswith(".xml"):
                continue
            try:
                text = extract_text_from_xml(zf.read(name))
            except ET.ParseError:
                continue
            if "Stealth" in text or "Game" in text or "Project" in text:
                print(f"--- {name} ---")
                for line in text.splitlines():
                    if any(key in line for key in ["Stealth", "Game", "Project", "action"]):
                        print(line.strip())
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
