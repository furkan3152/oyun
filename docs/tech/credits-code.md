# Credits: code and word lists

| Asset | Source | Licence | Used for |
|---|---|---|---|
| List of Dirty, Naughty, Obscene, and Otherwise Bad Words (en, tr, de, es, fr), Shutterstock, Inc. | https://github.com/LDNOOBW/List-of-Dirty-Naughty-Obscene-and-Otherwise-Bad-Words | CC BY 4.0 (https://creativecommons.org/licenses/by/4.0/) | words that a real chat may not put on the screen: `Modes/Logic/BlockedWords.cs`. Changed: the mild and the ambiguous ones are left out, the rest is stored as hashes. Needs its line in the game: `ui_credits_18` |
| Json.NET (Newtonsoft.Json), James Newton-King, in the package com.unity.nuget.newtonsoft-json | https://github.com/JamesNK/Newtonsoft.Json | MIT | reading and writing JSON. Its licence text goes with the game: `THIRD-PARTY.txt` |
| Unity 6.7 and its packages | https://unity.com/legal | Unity terms; packages under the Unity Companion License | engine |

`python3 tools/dev/licences.py` writes `game/Assets/StreamingAssets/THIRD-PARTY.txt`, the file with all sources and licence texts that every copy of the game carries, and checks that every licence and every source named in `credits-*.md` has its line in the rolling credits (`ui_credits.json`). `--check` only looks. Run it after every change of a `credits-*.md`.
