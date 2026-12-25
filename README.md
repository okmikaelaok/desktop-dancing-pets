<div align="center">
  <img src="assets/rammy.png" width="132" alt="Rammy, a purple robot wearing headphones">
  <h1>Desktop Dancing Pets</h1>
  <p><strong>v0.12.0</strong> · In Development</p>
  <p>Pick a Windows desktop pet that dances to your music, wanders along the taskbar and visits your cursor.</p>
  <p><a href="#installation-steps">Install</a> | <a href="#features">Features</a> | <a href="#gallery">Gallery</a> | <a href="#build--test">Build &amp; Test</a> | <a href="LICENSE">License</a></p>
  <a href="docs/images/v0.12.0/cover.png"><img src="docs/images/v0.12.0/cover.png" width="900" alt="Sunny dances on a pond while a ChatGPT pet waits outside a bakery on a hand-drawn Windows desktop."></a>
  <p><em>Sunny spotted a rival outside the bakery. Drag Sunny over to the ChatGPT pet for a dance-off.</em></p>
</div>

## Features

- **Dance along.** Turn on **React to playback** and play audio in Spotify, a browser or another Windows app. Your pet dances at a steady pace and stops on silence or mute. **Dance all the time** keeps the party going even in silence.
- **Give your pet some attention.** Click for a hop and heart eyes. Hover for 0.4 seconds to choose a pet, change its size or adjust its habits. The menu stays closed when your pet approaches the pointer.
- **Roam or stay put.** Drag your pet anywhere, even across monitors. With **Walk along the taskbar** on, it pauses for half a second and floats back down. Turn walking off to keep your chosen spot, or pick a corner under **Dock position** to dance there without visits. Drag away or choose **Free** to undock.
- **Invite a cursor visit.** With **Visit idle cursor** on, leave the pointer still for 15 seconds. Your pet comes over for a six-second dance or sunglasses pose. Move the pointer to end the visit.
- **Start a dance-off.** Enable **Meet ChatGPT pets** and let your pet bump into a visible ChatGPT pet on the same monitor, or drop it nearby. Your pet turns to face its rival and performs for six seconds. When both idle targets are available, it alternates between them.

## Gallery

**Dancing Pet Menu Settings**

Hover your pet to open the menu. Choose a pet, size and dock position.

<a href="docs/images/v0.12.0/menu.png"><img src="docs/images/v0.12.0/menu.png" width="316" alt="Pet settings with six companions, three sizes, docking controls and five behavior switches"></a>

**Family portrait**

From left to right, meet Rammy, Cheddar, Mochi, Clover, Sunny and Biscuit.

<a href="docs/images/v0.12.0/pets.png"><img src="docs/images/v0.12.0/pets.png" width="900" alt="Rammy the robot, Cheddar the tabby, Mochi the bunny, Clover the frog, Sunny the duck and Biscuit the dog"></a>

**Rammy** lights up his headphones and swings his antenna as he dances.

<a href="docs/images/v0.12.0/rammy-poses.png"><img src="docs/images/v0.12.0/rammy-poses.png" width="656" alt="Rammy at rest, dancing, getting heart eyes and posing in sunglasses"></a>

**Biscuit** wags his curled tail and lifts alternating paws.

<a href="docs/images/v0.12.0/biscuit.png"><img src="docs/images/v0.12.0/biscuit.png" width="820" alt="Biscuit walking, dancing on all fours and reacting to a click"></a>

**The sunglasses showdown**

<a href="docs/images/v0.12.0/dance-off.png"><img src="docs/images/v0.12.0/dance-off.png" width="900" alt="All six pets wearing sunglasses during a dance-off"></a>

## Installation Steps

1. On 64-bit Windows, [open the repository](https://github.com/okmikaelaok/desktop-dancing-pets), choose **Code → Download ZIP** and extract it. You can also use a local Git clone.
2. Open PowerShell in the extracted project folder that contains `src` and `scripts`.
3. Run `.\scripts\build.ps1`. The script uses the 64-bit .NET Framework 4.x C# compiler included with supported Windows installations.
4. Run `.\bin\desktop-dancing-pets.exe`. On first launch, look above the taskbar on the monitor with your pointer.
5. Hover over your pet, choose a companion and enable **React to playback**. Play a song to see your first dance.

**Finding your pet again.** Double-click the notification area icon to call your pet back and release it from its dock. Right-click the pet or tray icon for **Choose pet and settings**, **Come here** or **Quit Desktop Dancing Pets**. Settings opened from the tray stay open until you visit them or click elsewhere.

The app remembers your pet, size, behavior settings and docked monitor in `%LOCALAPPDATA%\desktop-dancing-pets\preferences.txt`.

## Limitations

- **Audio detection.** The app reads peak levels from Windows playback devices. It never uses the microphone or saves audio. Any sound, including a notification, can trigger a dance. Muted and zero-volume outputs are skipped when Windows exposes their volume controls. A new device can take up to eight seconds to appear.
- **Pet visits.** Visits work on the same monitor and pause while docked. A ChatGPT popup can hide the other pet or look like one. Only your Desktop Dancing Pets companion moves.
- **Overlay privacy.** When **Meet ChatGPT pets** is enabled and your pet is free, the app checks floating ChatGPT windows. It periodically renders the large transparent ChatGPT overlay in memory to locate the pet, then discards the frame. It never saves or sends these images.

<details>
<summary>What if my pet cannot find its ChatGPT rival?</summary>

Right-click your pet and look for **Tracking ChatGPT pet**. If your ChatGPT setup has no detectable overlay, select **Mark ChatGPT pet in 3 seconds** and hold the pointer over the other pet for three seconds.

A desktop mark near the taskbar survives restarts. A mark inside the upper part of a ChatGPT window follows that window for the session. The optional `/bottom-right` launch argument saves a mark 100 pixels from the right and 75 pixels above the bottom of the primary work area.

Once the app detects the overlay, live tracking takes priority over saved desktop marks for that session. A manual mark can stay active after the ChatGPT pet moves or hides. Use **Forget marked spot** to clear it.

</details>

## Project Folders

| Folder | What’s inside |
| --- | --- |
| [`src/`](src/) | Windows app, pet artwork, animation, audio detection and settings |
| [`tests/`](tests/) | Checks for pet poses, movement, visits, menus and preferences |
| [`assets/`](assets/) | Rammy’s portrait |
| [`docs/`](docs/) | [Concept and future ideas](docs/concept-idea.md) and [current screenshots](docs/images/) |
| [`scripts/`](scripts/) | PowerShell commands for building, formatting and testing |
| `bin/` | Local executable |
| `artifacts/` | Local test reports and rendered previews |
| `.tools/` | Local formatting tools |

## Build & Test

Run these commands in PowerShell from the project root. Quit the running app before replacing the executable in `bin/`.

```powershell
.\scripts\build.ps1
.\scripts\test.ps1
```

The tests build a separate executable and run it with `/test`. Look in `artifacts/test-results/` for the report and pet previews. The tests simulate playback and pointer movement. Live audio readings depend on what’s playing.

**Format C#** with the .NET 10 runtime installed. The first run downloads a pinned copy of CSharpier and verifies its checksum. Use `-Check` alone to check formatting without editing files.

```powershell
.\scripts\format.ps1
.\scripts\format.ps1 -Check
```

## License & Credits

Licensed under the [GNU GPLv3](LICENSE). Third-party licenses are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

Made by [okmikaelaok](https://github.com/okmikaelaok).

Desktop Dancing Pets is an independent project. It is not affiliated with or endorsed by OpenAI.
