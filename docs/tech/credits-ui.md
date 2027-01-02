# Credits: interface

Fonts, all under the SIL Open Font License 1.1. The licence text of each one is in `game/Assets/Art/UI/Fonts/Licenses/`. They are also named in the in-game credits (`ui_credits_15`, `ui_credits_16`).

| Font | Used for |
|---|---|
| Corben Bold | The number, title cards, menu cards, endings: the mall's sign letters |
| DotGothic16 | The camcorder: REC, time, settings, pause |
| Onest Regular, SemiBold | The phone, chat, subtitles |
| Anton, Bowlby One | Titles on the thumbnails |
| Courier Prime | Typed papers |
| Reenie Beanie, Covered By Your Grace, Over the Rainbow, Nothing You Could Do | Handwriting |

Pictures: nothing was downloaded. The shop window of the menu is rendered by `tools/blender/ui/menu_set.py` (lamp by lamp) and made into pictures by `menu_pack.py`; `menu_shot.py` shows the finished menu without the game. The key picture of the shop page (`docs/store/key_wide.png`, `docs/store/key_square.png`) comes from `key_set.py` and `key_grade.py` (large ones in strips, `key_join.py`) with the figure of `peeky_still.py`. The phone is rendered by `menu_window.py` and cut by `menu_cut.py`, the photos on the phone by `gallery.py` (with the game's own Danny), paper, glass, noise and the Normal album by `ui_textures.py`.
