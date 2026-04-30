from copy import deepcopy

from docx import Document
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Pt


TEMPLATE_PATH = r"C:\Users\yagnesh\Downloads\2. Synopsis_Format.docx"
OUTPUT_PATH = r"C:\Users\yagnesh\OneDrive\Desktop\game2\now\finaldoor\game2\Stealth_Puzzle_Game_Synopsis.docx"


def set_cell_text(cell, text, align=None, bold=False, font_size=None):
    cell.text = ""
    p = cell.paragraphs[0]
    if align is not None:
        p.alignment = align
    run = p.add_run(text)
    run.bold = bold
    if font_size is not None:
        run.font.size = Pt(font_size)
    cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER


def set_repeat_table_header(row):
    tr_pr = row._tr.get_or_add_trPr()
    tbl_header = OxmlElement("w:tblHeader")
    tbl_header.set(qn("w:val"), "true")
    tr_pr.append(tbl_header)


def write_multiline_paragraph(paragraph, lines):
    paragraph.text = ""
    for idx, line in enumerate(lines):
        run = paragraph.add_run(line)
        if idx < len(lines) - 1:
            run.add_break()


def delete_paragraph(paragraph):
    p = paragraph._element
    p.getparent().remove(p)


def cleanup_empty_paragraphs(doc, keep_until=19):
    paragraphs = list(doc.paragraphs)
    for idx in range(len(paragraphs) - 1, keep_until, -1):
        paragraph = paragraphs[idx]
        if paragraph.text.strip():
            continue
        p_pr = paragraph._p.pPr
        sect_pr = p_pr.sectPr if p_pr is not None else None
        if sect_pr is not None and idx > 0:
            prev = paragraphs[idx - 1]
            prev_p_pr = prev._p.get_or_add_pPr()
            if prev_p_pr.sectPr is not None:
                prev_p_pr.remove(prev_p_pr.sectPr)
            prev_p_pr.append(deepcopy(sect_pr))
        delete_paragraph(paragraph)


def trim_table_rows(table, keep_rows):
    while len(table.rows) > keep_rows:
        table._tbl.remove(table.rows[-1]._tr)


def normalize_sections(doc):
    paragraphs = list(doc.paragraphs)
    if not paragraphs:
        return
    trailing_sect = None
    for paragraph in paragraphs:
        p_pr = paragraph._p.pPr
        if p_pr is not None and p_pr.sectPr is not None:
            trailing_sect = deepcopy(p_pr.sectPr)
            p_pr.remove(p_pr.sectPr)
    if trailing_sect is not None:
        last_p_pr = paragraphs[-1]._p.get_or_add_pPr()
        if last_p_pr.sectPr is not None:
            last_p_pr.remove(last_p_pr.sectPr)
        last_p_pr.append(trailing_sect)


doc = Document(TEMPLATE_PATH)

# Title page
doc.paragraphs[0].text = "Stealth-inspired Puzzle Exploration Game"
doc.paragraphs[5].text = "COMPUTER SCIENCE ENGINEERING"
doc.paragraphs[6].text = "(GRAPHICS AND GAMING)"
write_multiline_paragraph(
    doc.paragraphs[8],
    [
        "24BCG80001    Vattigunta Yagnesh Reddy",
        "24BCG80003    Sukhmanjit Singh",
        "23BCG10001    Utkarsh Yadav",
    ],
)
doc.paragraphs[10].text = "Dr. Pramod Vishwakarma"
doc.paragraphs[14].text = "April, 2026"

# Abstract and keywords
doc.paragraphs[16].text = (
    "Stealth-inspired Puzzle Exploration Game is a Unity-based first-person game "
    "prototype that combines puzzle solving, exploration, and suspense-driven "
    "progression inside interconnected indoor environments. The central mechanic "
    "treats lighting as a gameplay controller rather than a visual effect: when "
    "the player disables room power through an interactive panel, hidden keys, "
    "route cues, and progression events become available. This transforms each "
    "room from a static environment into a state-dependent puzzle space."
)
doc.paragraphs[17].text = (
    "The proposed system is structured as a staged gameplay loop. The player first "
    "learns the light-switch rule in a simple room, then applies it in later rooms "
    "with increased complexity through multi-key access, conditional door logic, "
    "guided objectives, and enemy pressure. The implementation uses modular Unity "
    "scripts for movement, interaction, key inventory, door control, room lighting, "
    "health, user guidance, and AI behavior, making the prototype technically clear "
    "for academic evaluation and future extension."
)
doc.paragraphs[19].text = (
    "Keywords: Unity, first-person game, puzzle exploration, stealth gameplay, "
    "lighting mechanic, game design, interactive systems"
)
doc.paragraphs[60].text = "2.3 Literature Review Summary"
doc.paragraphs[104].text = "6. EXPERIMENTAL SETUP"
doc.paragraphs[119].text = "7. CONCLUSION"

# TOC table
toc = doc.tables[0]
toc_entries = [
    ("Title Page", "i"),
    ("Abstract", "ii"),
    ("1. Introduction", "1"),
    ("2. Literature Survey", "2"),
    ("3. Problem Formulation", "4"),
    ("4. Objectives", "5"),
    ("5. Methodology", "6"),
    ("6. Experimental Setup", "7"),
    ("7. Conclusion", "8"),
    ("8. Tentative Chapter Plan for the Proposed Work", "9"),
    ("References", "10"),
]
for row, (left, right) in zip(toc.rows, toc_entries):
    set_cell_text(row.cells[0], left)
    set_cell_text(row.cells[1], right, align=WD_ALIGN_PARAGRAPH.CENTER)
while len(toc.rows) < len(toc_entries):
    toc.add_row()
for idx, (left, right) in enumerate(toc_entries):
    set_cell_text(toc.rows[idx].cells[0], left)
    set_cell_text(toc.rows[idx].cells[1], right, align=WD_ALIGN_PARAGRAPH.CENTER)
trim_table_rows(toc, len(toc_entries))

# Section content
doc.paragraphs[43].text = (
    "The project addresses the challenge of designing a small-scale first-person game "
    "in which progression remains engaging, understandable, and technically feasible "
    "for a student team. Conventional key-and-door progression often becomes repetitive "
    "because each interaction feels identical. This work reframes the problem by making "
    "environmental state changes, especially room lighting, the deciding factor behind "
    "object visibility, navigation cues, and player advancement."
)
doc.paragraphs[45].text = (
    "The game is conceived as a stealth-inspired puzzle exploration experience in which "
    "the player infiltrates connected rooms, observes environmental feedback, interacts "
    "with light-control systems, locates hidden keys, and unlocks later stages of the "
    "level. The design focuses on clarity of gameplay rules, suspense through low-light "
    "transitions, and modular implementation in Unity. Instead of using darkness only "
    "for atmosphere, the project turns it into a productive puzzle state that reveals "
    "new opportunities and conditions for progression."
)
doc.paragraphs[47].text = (
    "Hardware Specification:\n"
    "1. Desktop or laptop computer\n"
    "2. Intel i5 / Ryzen 5 class processor or above\n"
    "3. Minimum 8 GB RAM\n"
    "4. DirectX 11 compatible GPU\n"
    "5. Keyboard and mouse; optional gamepad support\n"
    "6. Standard monitor for desktop gameplay testing"
)
doc.paragraphs[49].text = (
    "Software Specification:\n"
    "1. Unity 6 (6000.3.3f1)\n"
    "2. C# scripting language\n"
    "3. Universal Render Pipeline (URP)\n"
    "4. Unity Input System\n"
    "5. Unity AI Navigation / NavMesh\n"
    "6. UGUI and TextMeshPro for user interface\n"
    "7. Windows desktop as target platform"
)

doc.paragraphs[57].text = (
    "Existing first-person puzzle and exploration systems usually depend on static item "
    "placement, direct key collection, visible door constraints, and linear room sequencing. "
    "Such systems are easy to prototype, but they often separate atmosphere from gameplay "
    "logic. Lighting is commonly used only to improve visual tone, while progression is "
    "handled through explicit markers or permanently visible objects."
)
doc.paragraphs[59].text = (
    "The proposed system differs by making environmental lighting a rule-bearing mechanic. "
    "Keys and progression cues remain hidden until the player triggers the correct room "
    "state through light panels. The game further extends this mechanic with multi-key "
    "doors, objective guidance, controlled enemy pressure, and a final intel-reveal phase. "
    "This approach preserves the simplicity of room-based progression while giving each "
    "interaction stronger meaning and suspense."
)
doc.paragraphs[61].text = (
    "The literature review indicates that strong game prototypes emerge when interaction "
    "rules, user guidance, pacing, and environmental readability support each other. "
    "Sources on game design, level flow, AI, and Unity-based implementation collectively "
    "support the choice of a focused mechanic, modular architecture, and staged challenge "
    "progression for the present work."
)

doc.paragraphs[64].text = (
    "The proposed work formulates the problem as the design of a stealth-inspired first-person "
    "prototype where the player must gather intel through observation, movement, timing, and "
    "environmental interaction rather than direct combat. The system must maintain gameplay "
    "clarity while also creating suspense, which requires careful balancing of visual cues, "
    "light-state transitions, hidden objects, and access control."
)
doc.paragraphs[65].text = (
    "From a software perspective, the formulation requires an integrated architecture for "
    "player input, camera control, room lighting, key collection, inventory validation, "
    "door progression, user guidance, enemy behavior, and health management. These modules "
    "must coordinate in real time so that state changes in the environment immediately affect "
    "what the player can see, collect, and unlock."
)
doc.paragraphs[66].text = (
    "The final problem statement may therefore be expressed as follows: to build a compact, "
    "academically relevant game system in Unity where lighting conditions act as the core "
    "progression logic, enabling a sequence of increasingly complex puzzle-exploration tasks "
    "that remain understandable, testable, and extensible."
)

doc.paragraphs[85].text = "1. To design and implement a first-person puzzle exploration game in Unity."
doc.paragraphs[86].text = (
    "2. To use room lighting as the central gameplay controller for hidden keys, route cues, "
    "and progression logic."
)
doc.paragraphs[87].text = (
    "3. To create staged gameplay progression in which the player learns the mechanic, applies "
    "it under more demanding conditions, and completes a final intel-based objective."
)
doc.paragraphs[88].text = (
    "4. To integrate modular subsystems for movement, interaction, inventory, door control, "
    "room state management, UI guidance, health, and enemy behavior."
)
doc.paragraphs[89].text = (
    "5. To validate the prototype through functional testing, usability observations, and "
    "visual analysis of gameplay readability and suspense."
)

doc.paragraphs[102].text = (
    "The methodology follows a design-and-build approach. First, the core gameplay concept "
    "was defined around a light-triggered exploration rule. Next, room layouts, interaction "
    "flow, and progression states were planned to support a learn-apply-escalate structure. "
    "The prototype was then implemented in Unity using separate scripts for player movement, "
    "input handling, room-light control, key visibility, door logic, final-room activation, "
    "UI prompts, enemy AI, and health response."
)
doc.paragraphs[103].text = (
    "After implementation, the game was validated iteratively by checking functional behavior "
    "such as movement, light switching, key collection, locked-door conditions, enemy attacks, "
    "and final objective reveal. Observations from testing were used to refine readability, "
    "timing, and progression clarity so that the mechanic remained understandable to new players."
)

doc.paragraphs[105].text = (
    "The experimental setup consists of a Unity 6 desktop project configured with the Universal "
    "Render Pipeline, the Unity Input System, AI Navigation / NavMesh, and TextMeshPro-based "
    "interface elements. The prototype is designed for Windows desktop play using keyboard and "
    "mouse, with optional gamepad mapping through the OnFoot action map."
)
doc.paragraphs[106].text = (
    "The game environment uses indoor sci-fi corridor rooms with controlled lighting, interactable "
    "panels, hidden keys, locked doors, and objective prompts. Experimental validation focuses on "
    "key test cases: movement response, mouse look, light-panel interaction, hidden-key visibility "
    "before and after power cut, door opening conditions, final-room activation, enemy detection, "
    "health reduction, and game-over behavior."
)
doc.paragraphs[107].text = (
    "Evaluation is based on functional correctness, progression integrity, mechanic clarity, "
    "atmosphere, and modularity. Expected outputs include successful room-state transitions, "
    "reliable access control, clear player guidance, and a suspenseful but understandable "
    "exploration experience."
)

doc.paragraphs[120].text = (
    "The proposed synopsis concludes that Stealth-inspired Puzzle Exploration Game is a technically "
    "sound and academically meaningful project because it converts lighting into a gameplay rule "
    "that drives discovery, access, and suspense. The planned implementation is achievable within "
    "a student project setting, and its modular architecture supports testing, explanation, and "
    "future enhancements such as stronger narrative framing, improved enemy behavior, and richer "
    "stealth interactions."
)

doc.paragraphs[123].text = (
    "Covers the background, problem definition, motivation, and scope."
)
doc.paragraphs[125].text = (
    "Reviews related concepts, existing approaches, and lighting-based design."
)
doc.paragraphs[127].text = (
    "States the project goals and expected outcomes."
)
doc.paragraphs[129].text = (
    "Explains the design flow, architecture, and implementation strategy."
)
doc.paragraphs[131].text = (
    "Describes the tools, test conditions, and validation approach."
)
doc.paragraphs[133].text = (
    "Summarizes the work and future improvements."
)

references = [
    "[1] Unity Technologies, Unity Manual and Scripting API documentation for CharacterController, NavMesh, Input System, Light components, and TextMeshPro.",
    "[2] Unity Technologies, Universal Render Pipeline package documentation and lighting workflow guidelines.",
    "[3] Jesse Schell, The Art of Game Design: A Book of Lenses, CRC Press.",
    "[4] Scott Rogers, Level Up! The Guide to Great Video Game Design, Wiley.",
    "[5] Tracy Fullerton, Game Design Workshop: A Playcentric Approach to Creating Innovative Games, CRC Press.",
    "[6] Ian Millington and John Funge, Artificial Intelligence for Games, CRC Press.",
    "[7] Robert Nystrom, Game Programming Patterns, Genever Benning.",
]
for idx, ref in enumerate(references):
    para_index = 138 + idx
    if para_index >= len(doc.paragraphs):
        doc.add_paragraph()
        para_index = len(doc.paragraphs) - 1
    doc.paragraphs[para_index].text = ref

# Literature review table
lit_table = doc.tables[1]
while len(lit_table.rows) < 8:
    lit_table.add_row()

lit_rows = [
    ("2023", "Unity Technologies", "Unity 6, URP, Input System", "Engine documentation and workflow guidance", "Official Docs", "Supports implementation choices for rendering, UI, and interaction"),
    ("2022", "Unity Learn", "Unity tutorials", "Gameplay system training", "Official Learning Platform", "Supports prototype workflow and modular project structure"),
    ("2019", "Jesse Schell", "Game design frameworks", "Lens-based design thinking", "Book", "Helps define player goals, pacing, and mechanic clarity"),
    ("2014", "Scott Rogers", "Level design methods", "Progression and level structuring", "Book", "Supports room sequencing, challenge escalation, and feedback loops"),
    ("2018", "Tracy Fullerton", "Playcentric design process", "Iterative prototyping", "Book", "Guides testing, iteration, and player-focused refinement"),
    ("2019", "Ian Millington and John Funge", "AI design and navigation", "Patrol, chase, and decision systems", "Book", "Supports enemy behavior and gameplay tension"),
    ("2014", "Robert Nystrom", "Programming patterns", "Modular architecture", "Book", "Supports script separation, maintainability, and extensibility"),
]

set_repeat_table_header(lit_table.rows[0])
lit_table.alignment = WD_TABLE_ALIGNMENT.CENTER
for idx, row_data in enumerate(lit_rows, start=1):
    row = lit_table.rows[idx]
    for cell, value in zip(row.cells, row_data):
        set_cell_text(cell, value, font_size=8)

# Tighten alignment of literature header
for cell in lit_table.rows[0].cells:
    cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
    for p in cell.paragraphs:
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        for run in p.runs:
            run.bold = True

cleanup_empty_paragraphs(doc)
normalize_sections(doc)

doc.save(OUTPUT_PATH)
print(OUTPUT_PATH)
