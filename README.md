<div align="center">
  <img src="assets/rammy.png" width="132" alt="Rammy">
  <h1>Desktop Dancing Pets</h1>
  <p><strong>v0.7.0</strong> · In development</p>
  <p>A Windows companion that dances to your music.</p>
  <p><a href="#features">Features</a> · <a href="#gallery">Gallery</a> · <a href="#install">Install</a> · <a href="#build--test">Build & Test</a> · <a href="LICENSE">License</a></p>
</div>

## Features

- Turn on **React to playback**. The pet starts moving immediately. Sudden rises in playback level lift its arms and give it a little hop. The estimated tempo guides the sway between hits. Hover to see the estimate.
- Click **Tap tempo** at least three times to the beat to set the timing for this session. Choose **Auto** to resume detection. To dance through silence, enable **Dance all the time**.

- Select **Free** and enable **Walk along the taskbar** to dance across the screen. Playback intensity and the bounce of each step control travel speed.
- Hover over your pet or right-click the tray icon and choose **Dock position**. Pick a corner to pause travel, visits and encounters while keeping the dance animation. Choose **Free** or drag the pet away to undock. The app remembers the corner and monitor.
- See the [concept and future ideas](docs/concept-idea.md) for a movie setup and possible next features.

- Enable **Meet ChatGPT pets** to follow a visible ChatGPT pet on the same monitor. Right-click your buddy to check for **Tracking ChatGPT pet**. Your buddy will start a six-second dance or sunglasses pose on contact. This works mid-dance, too. Your buddy pauses beside the other pet, faces it, then continues on its way. Drop your buddy nearby to start another round. Only your desktop pet moves.
- Leave the pointer still for 15 seconds. Your buddy looks for a ChatGPT pet or visits your cursor on the same monitor. With both enabled, it alternates when both targets are available. Each visit gets a six-second dance or sunglasses pose, even in silence. Moving the pointer ends a cursor visit. Docking pauses visits.
- For versions of ChatGPT without a detectable overlay, right-click Desktop Dancing Pets, select **Mark ChatGPT pet in 3 seconds**, then point at the pet. A desktop spot near the taskbar survives restarts. A spot inside the upper part of ChatGPT follows its window for that session. The right-click menu shows which target is available. Select **Forget marked spot** to clear it.

## Gallery

![Tempo controls showing a simulated 128 BPM groove](docs/images/v0.5.0/tempo.png)

![Rammy at rest, dancing, getting hearts and posing in sunglasses](docs/images/v0.3.0/rammy-poses.png)

![Four pets in sunglasses](docs/images/v0.3.0/dance-off.png)

## Install

Run `./scripts/build.ps1` from the project root in PowerShell, then open `bin/desktop-dancing-pets.exe`. The optional `/bottom-right` argument saves a meeting spot 100 pixels from the right and 75 pixels above the primary work area bottom.

Move your pointer onto the pet and hover for 0.4 seconds to open settings. The menu stays closed when the pet approaches the pointer. Choose Rammy the robot, Cheddar the cat, Mochi the bunny or Clover the frog. Choices are saved in %LOCALAPPDATA%\desktop-dancing-pets\preferences.txt. Pets without a saved position start above the taskbar on the monitor containing your pointer.

- Click to get heart eyes and a hop. Drag to move your pet between monitors. With **Walk along the taskbar** on, the pet waits half a second after release, sways gently down and slows before landing. Turn walking off to save the drop position and return there after visits.
- Right-click the robot or its notification area icon to change size, turn off visits or walking, toggle audio response, try continuous dancing, or quit. Move the pointer outside the menu and its submenus for 0.4 seconds to dismiss them.
- Double-click the notification area icon to call the robot back. Calling a docked pet releases it from its corner.

The app reads peak levels from active Windows playback devices. It never uses the microphone or saves sound. The pet reacts on the next animation frame to playback or silence. Muted and zero-volume outputs are skipped when Windows exposes their volume controls. Even a notification can trigger dancing. Continuous dancing overrides audio and mute. Allow up to eight seconds for a newly connected device to appear.

## Limitations

Automatic tempo estimates cover 60 to 190 BPM. The Windows playback meter can flatten loud passages or combine multiple apps. Irregular beats can also produce a half-time or double-time estimate. The meter measures overall loudness, so a kick can go undetected in a loud mix. Beat accents work even while the menu says **Finding the beat**.

With visits enabled and your buddy free, the app checks small floating ChatGPT windows and periodically renders the large transparent ChatGPT overlay in memory to locate the pet. It discards each frame after measuring the visible shape. No images are saved or sent anywhere. Once the overlay is detected, automatic tracking takes priority over saved desktop spots for that session.

An open popup or a change to the overlay can obscure the pet or look like one. On setups that only support manual marking, a saved spot can remain active while ChatGPT is visible. Use **Forget marked spot** to clear it.

## Build & Test

The build uses the Windows .NET Framework 4.x C# compiler. Formatting requires the .NET 10 runtime. The first format run downloads a pinned CSharpier package into `.tools/`.

~~~powershell
./scripts/format.ps1
./scripts/format.ps1 -Check
./scripts/test.ps1
./scripts/build.ps1
~~~

Tests compile a separate executable and run it with `/test` in `artifacts/test-results/`. The visit checks simulate pointer positions and playback to verify both routines. The tests cover floating windows, pet encounters, preferences and simulated playback. Live audio readings depend on what is playing. Quit the app before replacing the executable in `bin/`.

## Project layout

| Folder | Contents |
| --- | --- |
| `src/` | Windows app, pet behavior, rendering, audio, settings and version metadata |
| `tests/` | Encounter tests and the built-in test runner |
| `assets/` | Rendered mascot portrait for the README |
| `scripts/` | PowerShell build, test and formatting commands |
| `docs/images/` | Versioned screenshots for the README |
| `bin/` | Local app build, ignored by Git |
| `artifacts/` | Local test reports, previews and previous builds, ignored by Git |

## License & Credits

See [GNU GPL v3](LICENSE). Rammy is drawn at runtime by [the pixel art renderer](src/rammy.cs). His headphones light up with the beat, his antenna sways, and his boots kick out as he dances. [CSharpier](https://github.com/belav/csharpier) is a development tool excluded from the executable.
