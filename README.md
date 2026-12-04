![Steyr TMP & SPP 9x19 Banner](docs/images/01_banner_tmp_spp.png)

# Steyr TMP & SPP 9x19 for SPT 4.1

**Author:** MigueR33  
**Version:** 1.0.1  
**SPT Version:** `~4.1.0`  
**Dependency:** [WTT-ServerCommonLib](https://forge.sp-tarkov.com/) `~3.0.0`

Adds the iconic Austrian **Steyr Mannlicher TMP** (Tactical Machine Pistol) and its civilian semi-automatic **Steyr SPP** (Special Purpose Pistol) variant in `9x19mm Parabellum`, complete with their authentic factory accessories, real-world specifications, Tarkov-grade textures/engravings, shared **MP9 weapon mastery**, balanced Peacekeeper progression, and rare weapon-box loot spawns.

> **Download:** Get the ready-to-install `.7z` package (including compiled DLL and Unity asset bundles) from the **Releases** page on the right, or via [SPT Forge](https://forge.sp-tarkov.com/).

---

## Included Weapons & Parts (12 Custom Items)

### Weapons
1. **Steyr TMP 9x19 Submachine Gun** *(Primary slot — `2x1`)*
   - Authentic smooth Steyr upper receiver (no integrated Picatinny rail) with dual optic mount recesses and low-profile square-notch rear sight.
   - Smooth rear receiver cap with Steyr rear lug (B&T folding stock hinge removed), integrated vertical foregrip, cross-bolt safety, and coarse-threaded Steyr muzzle collar.
   - Real-world specs: `1.30 kg` empty (`130 mm` rotary barrel), `900 RPM` (`semi / full-auto`), `100 m` effective range, comes standard with the **Steyr 30-round opaque black magazine**.
   - Authentic molded engravings: `STEYR MANNLICHER / TMP 9x19`, `US Des. 330 749 / 328 120`, `MADE IN AUSTRIA`, and `TMP 9x19` on the bolt.

2. **Steyr SPP 9x19 Pistol** *(Holster / Secondary slot — `2x1`)*
   - Civilian semi-automatic Special Purpose Pistol featuring a completely smooth underside forend (no vertical foregrip, no rail screw holes, no B&T serial plate) with the original front handstop intact.
   - Real-world specs: `1.285 kg` empty with barrel shroud (`450 RPM` semi-auto), comes standard with the **SPP extended barrel shroud** and flush **Steyr 15-round opaque black magazine**.
   - Authentic engravings: `STEYR MANNLICHER / SPP 9x19`, `MADE IN AUSTRIA`, and `SPP 9x19` on the bolt.

### Accessories & Magazines
- **Steyr SPP 9x19 Barrel Shroud** — Extended smooth blued-steel shroud threading onto the Steyr TMP/SPP muzzle collar *(standard on SPP, optional on TMP)*.
- **Steyr Mannlicher TMP 9x19 Sound Suppressor** — Authentic `270 mm` direct-thread Steyr suppressor with diamond knurling and `STEYR-MANNLICHER / TMP 9 mm Para` marking.
- **Steyr TMP/SPP Top Picatinny Rail Mount** — Machined aluminum MIL-STD-1913 rail locking into the two upper receiver recesses; accepts all standard MP9 optics.
- **Steyr TMP/SPP Detachable Fixed Polymer Stock** — Original Steyr quick-detach polymer shoulder stock with double ribbed rubber buttpad and lower pistol-grip cradle (`-18%` recoil, `+2` ergonomics, non-folding).
- **Steyr TMP/SPP 15-round & 30-round Opaque Black Magazines** — Matte-black Steyr polymer magazines with rear witness holes and molded capacity markings; **100% cross-compatible** with the TMP, SPP, and base-game B&T MP9 / MP9-N (and vice versa).
- **Spare Receivers, Rear Sight & Foregrip** — TMP & SPP smooth upper receivers are interchangeable between both weapons.

---

## Gallery

| Steyr TMP & SPP Comparison | Detachable Fixed Polymer Stock |
|---|---|
| ![Steyr SPP Comparison](docs/images/02_steyr_spp_comparison.png) | ![Detachable Stock](docs/images/03_steyr_detachable_stock.png) |

| 270 mm Direct-Thread Suppressor | Top Picatinny Rail Mount |
|---|---|
| ![270mm Suppressor](docs/images/04_steyr_270mm_suppressor.png) | ![Top Picatinny Rail](docs/images/05_steyr_top_rail.png) |

| Steyr 15-rd & 30-rd Opaque Black Magazines |
|---|
| ![Black Magazines](docs/images/06_steyr_black_magazines.png) |

---

## Trader Progression, Mastery & Loot

### Peacekeeper
| Loyalty Level | Item | Price / Barter |
|---|---|---|
| **LL1** | **Steyr SPP 9x19** *(with SPP barrel shroud + 15-rd black mag)* | `$175 USD` |
| **LL1** | **Steyr TMP 9x19** *(with 30-rd black mag)* | **Barter:** `2x Weapon parts` + `1x Damaged hard drive` |
| **LL2** | **Steyr TMP 9x19** *(with 30-rd black mag)* | `$210 USD` |
| **LL2** | Steyr 15-rd / 30-rd black magazines | `$14` / `$24 USD` |
| **LL2** | Steyr SPP barrel shroud | `$28 USD` |
| **LL2** | Steyr TMP/SPP top Picatinny rail mount | `$35 USD` |
| **LL2** | Steyr TMP/SPP detachable fixed polymer stock | `$45 USD` |
| **LL2** | Steyr Mannlicher TMP 270 mm sound suppressor | `$220 USD` |
| **LL2** | Spare TMP/SPP upper receivers, rear sight & TMP foregrip | `$10–$38 USD` |

### Weapon Mastery & Static Loot
- **Shared MP9 Mastery:** Both the Steyr TMP and Steyr SPP share weapon mastery progression with the base-game B&T MP9 / MP9-N (`Level 2: 150`, `Level 3: 175`).
- **Rare World Spawns:** Low spawn weight in weapon boxes (`4x4`, `5x5`, `5x2`, `6x3`), weapon airdrops, and buried barrel caches (SPP) to reflect their real-world rarity.

---

## Requirements
- **SPT 4.1.x**
- **WTT-ServerCommonLib 3.0.x** installed first.

## Installation
1. Ensure both **Escape from Tarkov** and **SPT.Server.exe** are closed.
2. Download the latest `MigueR33-SteyrTMP_SPP-x.x.x.7z` from the **Releases** section.
3. Extract the `.7z` archive directly into your **SPT / Escape from Tarkov root directory** (so the mod sits at `<GameRoot>/SPT_Runtime/user/mods/SteyrTMP/`, or copy `SteyrTMP/` into `<SPT_Runtime>/user/mods/` if your server folder has a custom name).
4. Launch `SPT.Server.exe` and verify `Steyr TMP & SPP version 1.0.1` (`com.miguer33.tmpspp1`) loads cleanly.

## Uninstallation
1. Sell or remove any Steyr TMP / SPP weapons and parts from your player stash and equipment slots.
2. Delete `<SPT>/user/mods/SteyrTMP/`.

---

## Repository Structure
- `src/SteyrTmpMod.cs` — C# SPT 4.1 server mod entry point (`WTT-ServerCommonLib` integration).
- `mod/db/CustomItems/steyr_tmp.json` — Weapon, part, mastery, and static loot definitions.
- `mod/db/CustomAssortSchemes/peacekeeper_assort.json` — Peacekeeper trader offers and barter schemes.
- `mod/bundles.json` — Unity AssetBundle manifest.
- `docs/images/` — Showcase renders and gallery images.

---

## Changelog
### v1.0.1
- Fixed inverted rear receiver cap normals on both **Steyr TMP** and **Steyr SPP** (the back plate under the rear sight and upper receiver is now fully solid in-game).
- Sealed small mesh gaps on the shared smooth upper receiver (under the front of the rear sight housing, behind the front sight shroud, and along the top rib/ejection port seam).
- Fixed a UV overlap artifact on the Steyr TMP foregrip neck connection.

### v1.0.0
- Initial release for SPT 4.1.

---

## Credits & Disclaimer
- Created by **MigueR33**.
- Built for SPT 4.1 using **WTT-ServerCommonLib** by GrooveypenguinX / The WTT Team.
- Base weapon assets are derived exclusively from Escape from Tarkov (© Battlestate Games Limited) and modified for non-commercial use in SPT. No third-party mod assets are used.
