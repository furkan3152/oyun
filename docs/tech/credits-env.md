# Credits: environment (Art/Env, Art/Textures, Art/Lightmaps)

Downloaded by `tools/blender/env/textures.py` as 1K JPG sets, then levelled, tinted and packed. Everything listed is **CC0 1.0** (no attribution required; listed for provenance).

| Asset | Source | Licence | Used as (Art/Textures/<name>_*) |
|---|---|---|---|
| AcousticFoam001 | https://ambientcg.com/view?id=AcousticFoam001 | CC0 1.0 (ambientCG) | foam |
| Bricks105 | https://ambientcg.com/view?id=Bricks105 | CC0 1.0 (ambientCG) | brick |
| Bricks108A | https://ambientcg.com/view?id=Bricks108A | CC0 1.0 (ambientCG) | stone |
| Cardboard004 | https://ambientcg.com/view?id=Cardboard004 | CC0 1.0 (ambientCG) | cardboard |
| Carpet012 | https://ambientcg.com/view?id=Carpet012 | CC0 1.0 (ambientCG) | carpet |
| Chipboard004 | https://ambientcg.com/view?id=Chipboard004 | CC0 1.0 (ambientCG) | osb |
| Concrete034 | https://ambientcg.com/view?id=Concrete034 | CC0 1.0 (ambientCG) | concrete |
| Concrete036 | https://ambientcg.com/view?id=Concrete036 | CC0 1.0 (ambientCG) | concretefloor |
| CorrugatedSteel005 | https://ambientcg.com/view?id=CorrugatedSteel005 | CC0 1.0 (ambientCG) | corrugated |
| DiamondPlate008C | https://ambientcg.com/view?id=DiamondPlate008C | CC0 1.0 (ambientCG) | diamond |
| Fabric022 | https://ambientcg.com/view?id=Fabric022 | CC0 1.0 (ambientCG) | velvet |
| Ground048 | https://ambientcg.com/view?id=Ground048 | CC0 1.0 (ambientCG) | soil |
| Leather037 | https://ambientcg.com/view?id=Leather037 | CC0 1.0 (ambientCG) | leather |
| Marble016 | https://ambientcg.com/view?id=Marble016 | CC0 1.0 (ambientCG) | marbleblk |
| Metal009 | https://ambientcg.com/view?id=Metal009 | CC0 1.0 (ambientCG) | brushed |
| OfficeCeiling001 | https://ambientcg.com/view?id=OfficeCeiling001 | CC0 1.0 (ambientCG) | ceiltile |
| PaintedPlaster017 | https://ambientcg.com/view?id=PaintedPlaster017 | CC0 1.0 (ambientCG) | adobe |
| Planks037A | https://ambientcg.com/view?id=Planks037A | CC0 1.0 (ambientCG) | oldplanks |
| Plaster001 | https://ambientcg.com/view?id=Plaster001 | CC0 1.0 (ambientCG) | plaster |
| Rubber004 | https://ambientcg.com/view?id=Rubber004 | CC0 1.0 (ambientCG) | rubber |
| Rust009 | https://ambientcg.com/view?id=Rust009 | CC0 1.0 (ambientCG) | rust |
| Terrazzo005 | https://ambientcg.com/view?id=Terrazzo005 | CC0 1.0 (ambientCG) | terrazzotint |
| Terrazzo011 | https://ambientcg.com/view?id=Terrazzo011 | CC0 1.0 (ambientCG) | terrazzo |
| Tiles107 | https://ambientcg.com/view?id=Tiles107 | CC0 1.0 (ambientCG) | tile |
| Tiles133A | https://ambientcg.com/view?id=Tiles133A | CC0 1.0 (ambientCG) | tilesmall |
| Tiles133C | https://ambientcg.com/view?id=Tiles133C | CC0 1.0 (ambientCG) | tilegrime |
| Travertine009 | https://ambientcg.com/view?id=Travertine009 | CC0 1.0 (ambientCG) | travertine |
| Wood094 | https://ambientcg.com/view?id=Wood094 | CC0 1.0 (ambientCG) | veneer |
| WoodFloor043 | https://ambientcg.com/view?id=WoodFloor043 | CC0 1.0 (ambientCG) | planks |
| WoodFloor051 | https://ambientcg.com/view?id=WoodFloor051 | CC0 1.0 (ambientCG) | parquet |
| old_linoleum_flooring_01 | https://polyhaven.com/a/old_linoleum_flooring_01 | CC0 1.0 (Poly Haven) | lino |
| terracotta_floor_tiles | https://polyhaven.com/a/terracotta_floor_tiles | CC0 1.0 (Poly Haven) | terracotta |

## Made here
- `glaze_*`, `terra_*`, `paint`, `paint_ceil`, `block`, `ceilgrid`, `ceilstain`, `vct`, `vct_bw`, `vct_plain`, `laminate`, `mats_play`: computed from noise and geometry, own work, `tools/blender/env/surfaces.py`.
- `brasswork`, `steelwork` (from the set `brushed` above) and `oak` (grain from the set `veneer` above): wear, fingerprints and finish added by `tools/blender/env/surfaces.py`.
- `parkfloor`, `parkbay`, `gravel`, `asphalt`, `nightsky`, `glassroof`: computed from noise and geometry, own work, `tools/blender/env/surfaces_edges.py` (`parkfloor` and `parkbay` take the grain of the slab from the set `concretefloor` above).
- `carpet_cinema`, `carpet_arcade`, `checker`, `checker_bw`, `smooth`, `wallpaint`, `wallpaper_mom`: procedural, `tools/blender/env/textures.py`.
- `posters_a.jpg` (directory, shop posters, menu boards, camera sign): original artwork, `tools/blender/env/posters_env.py`.
- `postersold_a.jpg` (bleached travel posters, sample portraits, notices and newspaper of the East Wing): original artwork, `tools/blender/env/posters_wing.py`.
- All geometry, signs and lightmaps: `tools/blender/env/`.

## Fonts used to draw sign outlines (converted to polygons or pixels, no font file is shipped)
- Inter, Inter Display (SIL OFL 1.1), JetBrains Mono (SIL OFL 1.1), Caladea (SIL OFL 1.1 / Apache 2.0): already installed on the build machine. All neon and stencil lettering uses our own stroke alphabet in `lib/font.py`.
