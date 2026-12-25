<div align="center">
  <img src="assets/rammy.png" width="132" alt="Rammy, a purple robot wearing headphones">
  <h1>Desktop Dancing Pets</h1>
  <p><a href="https://github.com/okmikaelaok/desktop-dancing-pets/releases/latest"><img src="https://desktopdancingpets.com/release.svg" alt="Latest stable release" height="32"></a></p>
  <p>Pick a Windows desktop pet that dances to your music, wanders along the taskbar and visits your cursor.</p>
  <p>
    <a href="https://desktopdancingpets.com/"><img src="assets/play-demo.svg" alt="Play the live demo at desktopdancingpets.com" height="56"></a>
    <a href="https://github.com/okmikaelaok/desktop-dancing-pets/releases/latest"><img src="assets/download-windows.svg" alt="Download for Windows" height="56"></a>
  </p>
  <p><a href="#features">Features</a> | <a href="#gallery">Gallery</a> | <a href="#installation-steps">Install</a> | <a href="#build-and-test">Build &amp; Test</a> | <a href="LICENSE">License</a> | <a href="https://desktopdancingpets.com/privacy/">Privacy</a></p>
  <a href="https://www.youtube.com/watch?v=ysPPUYkbYHo"><img src="docs/images/v0.12.0/cover-playbtn.png" width="900" alt="Watch the Desktop Dancing Pets demo on YouTube"></a>
  <p><em>Sunny spotted a rival outside the bakery. Drag Sunny over to the ChatGPT pet for a dance-off.</em></p>
</div>

## Features

- **Dance along.** Turn on **React to playback** and play audio in Spotify, a browser or another Windows app. Your pet dances at a steady pace and stops on silence or mute. **Dance all the time** keeps the party going even in silence.
- **Give your pet some attention.** Click for a hop and heart eyes. Hover for 0.4 seconds to choose a pet, change its size or adjust its habits. The menu stays closed when your pet approaches the pointer.
- **Roam or stay put.** Drag your pet anywhere, even across monitors. With **Walk along the taskbar** on, it pauses for half a second and floats back down. Turn walking off to keep your chosen spot, or pick a corner under **Dock position** to dance there without visits. Drag away or choose **Free** to undock.
- **Invite a cursor visit.** With **Visit idle cursor** on, leave the pointer still for 15 seconds. Your pet comes over for a six-second dance or sunglasses pose. Move the pointer to end the visit.
- **Start a dance-off.** Enable **Meet ChatGPT pets** and let your pet bump into a visible ChatGPT pet on the same monitor, or drop it nearby. Your pet turns to face its rival and performs for six seconds. When both idle targets are available, it alternates between them.

## Gallery

**Pet settings**

Hover over your pet to open the menu. Choose a companion, size and dock position. Select **ⓘ** beside **X** to see the app version, creator and license.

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

**Try it in your browser.** Visit [desktopdancingpets.com](https://desktopdancingpets.com/) and click **Play music** to get all six pets dancing. Drag them around or paint a new home for them. The demo plays its own tune and works without Windows or a download.

**Dance to your own music.** The desktop app runs on **64-bit Windows** without an installer or PowerShell. The badge above shows the latest published release. The source on `main` may include changes that aren't in the download yet.

1. Open the [latest release](https://github.com/okmikaelaok/desktop-dancing-pets/releases/latest). Under **Assets**, download `Desktop-Dancing-Pets.zip` (older releases include the version in the filename). The **Source code** archives are for developers.
2. Open your **Downloads** folder or the folder where you saved the ZIP. Right-click the ZIP and choose **Extract All**.
3. Open the extracted folder and double-click **Desktop Dancing Pets.exe**. Windows may hide the `.exe` ending.
4. On first launch, look just above the taskbar on the screen with your pointer. Hover over your pet, pick a companion and turn on **React to playback**.
5. Play a song on YouTube or Spotify. Mute and unmute your computer to watch your pet stop and start dancing. If the dancing continues, check that **Dance all the time** is off.

> **Windows warning**
>
> This build is unsigned. If Windows shows an unknown publisher warning, check that you downloaded the ZIP from this project's GitHub Releases page. If you're unsure where it came from, don't run it.

**Lost your pet?** Look for its icon near the clock. You may need to click the up arrow to see it. Double-click the icon to undock your pet and bring it back near the bottom-right corner of the screen with your pointer.

**Ready to quit?** Right-click the pet or its icon near the clock and choose **Quit Desktop Dancing Pets**. The same menu also offers **Choose pet and settings** and **Come here**.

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
| [`site/`](site/) | Interactive browser demo for [desktopdancingpets.com](https://desktopdancingpets.com/) |
| [`tests/`](tests/) | Checks for pet poses, movement, visits, menus and preferences |
| [`assets/`](assets/) | Rammy’s portrait and README buttons |
| [`docs/`](docs/) | [Concept and future ideas](docs/concept-idea.md) and [current screenshots](docs/images/) |
| [`scripts/`](scripts/) | PowerShell scripts for building, packaging, formatting and testing |
| `bin/` | Development build (`desktop-dancing-pets.exe`) |
| `artifacts/portable/` | Portable build (`Desktop Dancing Pets.exe`) |
| `artifacts/` | Portable Windows ZIP, local test reports and rendered previews |
| `.tools/` | Local formatting tools |

## Build and Test

### Build from source

Clone the repository or extract **Code → Download ZIP**. Open PowerShell in the folder containing `src` and `scripts`. The build uses the 64-bit .NET Framework 4.x C# compiler on Windows. Quit the running development copy before rebuilding it.

```powershell
.\scripts\build.ps1
.\scripts\test.ps1
.\bin\desktop-dancing-pets.exe
```

The tests build a separate executable and run it with `/test`. Look in `artifacts/test-results/` for the report and pet previews. The tests simulate playback and pointer movement. Live audio readings depend on what’s playing.

### Build the portable ZIP

From the project root, run the following command in PowerShell.

```powershell
.\scripts\build.ps1 -Portable
```

The script builds `artifacts/portable/Desktop Dancing Pets.exe` and reads its version to name the ZIP. The ZIP is saved in `artifacts/` as `Desktop-Dancing-Pets-vX.Y.Z.zip`. Open the ZIP to find the executable, a short `README.txt` guide, `LICENSE.txt`, `PRIVACY.txt` and `THIRD_PARTY_NOTICES.txt` together at the top level. The development copy in `bin/` stays untouched.

### Preview the website

Run `.\scripts\build-site.ps1` in PowerShell 7 and serve `artifacts/pages/` as the website root. The build generates the [privacy page](https://desktopdancingpets.com/privacy/) from [PRIVACY.md](PRIVACY.md).

To preview the published badge and download button locally with GitHub CLI, run these commands and open `/release.svg` and `/` on your local server.

```powershell
$release = gh api repos/okmikaelaok/desktop-dancing-pets/releases/latest | ConvertFrom-Json
.\scripts\build-site.ps1 -Release $release
```

### Release links

The website uses GitHub’s permanent latest download link. Opening the download dialog checks GitHub for the current version. If that check fails, the button still works without a version label.

After pushing an approved annotated tag, run **Publish Windows release** from `main` in GitHub Actions with the tag as input. The workflow tests the tagged build, checks its version and publishes the portable ZIP as `Desktop-Dancing-Pets.zip`. It triggers **Deploy Desktop Dancing Pets** from `main` to refresh the badge and verify the live download against GitHub’s SHA-256 digest. For a manual release, upload the same filename before publishing and run the deployment from `main`.

### Format C#

Install the .NET 10 runtime first. The first run downloads a pinned copy of CSharpier and verifies its checksum. Use `-Check` alone to check formatting without editing files.

```powershell
.\scripts\format.ps1
.\scripts\format.ps1 -Check
```

## License & Credits

Licensed under the [GNU GPLv3](LICENSE). Third-party licenses are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

Made by [okmikaelaok](https://github.com/okmikaelaok).

Desktop Dancing Pets is an independent project. It is not affiliated with or endorsed by OpenAI.
