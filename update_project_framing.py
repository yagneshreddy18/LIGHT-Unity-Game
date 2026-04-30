from docx import Document


PATH = r"C:\Users\yagnesh\OneDrive\Desktop\game2\now\finaldoor\game2\now working doc report.docx"


PARA_REPLACEMENTS = {
    36: (
        "We express sincere gratitude to our supervisor, Dr. Pramod Vishwakarma, "
        "for constant encouragement, technical direction, and timely feedback "
        "throughout the development of this project. His observations helped us "
        "refine the work from a basic exploration prototype into a more structured "
        "stealth-oriented design where light, darkness, suspense, defensive play, "
        "and room progression work together as a single gameplay loop."
    ),
    265: (
        "Stealth-inspired Puzzle Exploration Game demonstrates how a focused "
        "gameplay concept can produce an engaging and academically meaningful game "
        "development project. By framing progression around stealth-based "
        "exploration, environmental awareness, and the controlled use of an "
        "advanced X-Suit for scouting, movement, and defense, the prototype "
        "transforms a simple room-by-room progression system into a more strategic "
        "intel-retrieval experience. The player is encouraged to observe enemy "
        "spaces, time actions carefully, avoid unnecessary violence, and interpret "
        "changes in the environment before advancing. This design choice gives the "
        "game a recognizable identity and provides a strong basis for technical "
        "discussion."
    ),
    267: (
        "Validation results indicate that the core mechanics operate correctly and "
        "that the player receives sufficient guidance to understand the intended "
        "progression. Environmental transitions, restricted access, defensive "
        "pressure, staged objectives, and the final intel reveal all work together "
        "as part of a unified stealth-exploration flow. The inclusion of enemy "
        "presence, health management, and navigation guidance adds tension and "
        "decision-making without shifting the experience into direct combat."
    ),
    268: (
        "Future work can improve both design depth and technical polish. A stronger "
        "narrative frame could further explain the protagonist's mission, the role "
        "of the X-Suit, and the strategic importance of the collected intel. "
        "Additional levels could introduce patrol variation, surveillance systems, "
        "decoy routes, timed infiltration windows, or enemy reactions to sound and "
        "movement. The inventory and mission-tracking systems could evolve into a "
        "clearer stealth-operations interface. Performance can be improved through "
        "light optimization, shadow tuning, and further asset cleanup. These "
        "improvements would preserve the current prototype while strengthening its "
        "identity as a non-lethal stealth-action experience."
    ),
    270: (
        "In conclusion, the project achieves its principal objective of building a "
        "compact stealth-inspired exploration prototype in which the player gathers "
        "intel through observation, timing, movement, and defensive decision-making "
        "rather than direct violence. The prototype stands as a clear example of "
        "how environmental state, stealth tension, modular Unity scripting, and "
        "ethical non-lethal design can combine to create a conceptually strong game "
        "system."
    ),
    949: (
        "Designed a game concept with a clear stealth-oriented identity in which "
        "environmental state and room conditions shape player progression."
    ),
    950: (
        "Implemented a multi-room Unity prototype using modular C# scripts to "
        "support exploration, progression, and mission flow."
    ),
    951: (
        "Created a staged objective structure that connects infiltration, "
        "restricted access, environmental interaction, and final intel retrieval."
    ),
    952: (
        "Integrated player movement, UI guidance, health, enemy presence, and "
        "environmental interaction into a single playable stealth-exploration flow."
    ),
}


TABLE0_REPLACEMENTS = {
    1: "Design a stealth-inspired exploration game where the player infiltrates hostile areas, avoids direct combat, and gathers intel through movement, timing, environmental awareness, and non-lethal progression.",
    2: "Use environmental state changes, restricted access, and an advanced X-Suit concept to support stealth, scouting, defense, and strategic exploration.",
    3: "Implement first-person movement, observation-driven navigation, and stealth-oriented room exploration.",
    4: "Introduce staged progression that connects infiltration tasks, access control, environmental interaction, and final-intel objectives.",
    5: "Document the project using a modular software engineering approach while aligning the prototype with the proposed stealth-action concept.",
    6: "A playable Unity prototype with stealth-oriented progression, suspenseful atmosphere, and extensible architecture for non-lethal action gameplay.",
}


def set_paragraph_text(paragraph, text: str) -> None:
    if paragraph.runs:
        paragraph.runs[0].text = text
        for run in paragraph.runs[1:]:
            run.text = ""
    else:
        paragraph.text = text


def main() -> int:
    doc = Document(PATH)

    for idx, text in PARA_REPLACEMENTS.items():
        set_paragraph_text(doc.paragraphs[idx], text)

    table = doc.tables[0]
    for row_idx, text in TABLE0_REPLACEMENTS.items():
        table.rows[row_idx].cells[1].text = text

    doc.save(PATH)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
