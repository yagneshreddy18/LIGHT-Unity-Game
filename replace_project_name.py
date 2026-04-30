from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import shutil
import sys


OLD_FULL = "Light-Triggered Intel Retrieval"
NEW_FULL = "Stealth-inspired Puzzle Exploration Game"
COVER_OLD = "<w:t>LIGHT</w:t>"
COVER_NEW = "<w:t>" + NEW_FULL + "</w:t>"
CERT_OLD = (
    'Certified that this project report titled "</w:t></w:r>'
    '<w:r w:rsidRPr="00E269B8"><w:rPr><w:b/><w:bCs/><w:color w:val="000000"/>'
    '<w:sz w:val="28"/><w:szCs w:val="28"/></w:rPr><w:t>Light</w:t></w:r>'
    '<w:r w:rsidRPr="00E269B8"><w:rPr><w:color w:val="000000"/><w:sz w:val="28"/>'
    '<w:szCs w:val="28"/></w:rPr><w:t xml:space="preserve">" is the '
)
CERT_NEW = (
    'Certified that this project report titled "</w:t></w:r>'
    '<w:r w:rsidRPr="00E269B8"><w:rPr><w:b/><w:bCs/><w:color w:val="000000"/>'
    '<w:sz w:val="28"/><w:szCs w:val="28"/></w:rPr><w:t>'
    + NEW_FULL
    + '</w:t></w:r>'
    '<w:r w:rsidRPr="00E269B8"><w:rPr><w:color w:val="000000"/><w:sz w:val="28"/>'
    '<w:szCs w:val="28"/></w:rPr><w:t xml:space="preserve">" is the '
)


def main() -> int:
    path = Path(sys.argv[1])
    tmp = path.with_suffix(".tmp.docx")

    with ZipFile(path, "r") as src, ZipFile(tmp, "w", ZIP_DEFLATED) as dst:
        for info in src.infolist():
            data = src.read(info.filename)
            if info.filename == "word/document.xml":
                text = data.decode("utf-8")
                text = text.replace(OLD_FULL, NEW_FULL)
                if COVER_OLD in text:
                    text = text.replace(COVER_OLD, COVER_NEW, 1)
                if CERT_OLD in text:
                    text = text.replace(CERT_OLD, CERT_NEW, 1)
                data = text.encode("utf-8")
            dst.writestr(info, data)

    shutil.move(tmp, path)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
