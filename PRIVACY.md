# Desktop Dancing Pets privacy policy

Last updated · December 25, 2026

This policy covers the Desktop Dancing Pets Windows app and the [browser demo](https://desktopdancingpets.com/), maintained by [okmikaelaok](https://github.com/okmikaelaok).

**The Windows app works offline.** It requires no account and sends no analytics, crash reports or advertising data. It does not transmit information to other systems unless you request a network action, such as opening a link. The website and its video player use external services described below.

## What the Windows app uses

Hover over your pet to change these settings. Playback reactions, cursor visits and ChatGPT pet encounters are on by default.

- **React to playback.** The app reads sound levels and volume and mute settings from Windows playback devices to decide when to dance. It does not use your microphone, record audio or identify songs. Turn this option off to stop checking playback levels.
- **Pointer and display.** The app uses pointer position, mouse button state and screen boundaries to respond to clicks, dragging and hovering. It measures how long the pointer stays still. Turn off **Visit idle cursor** to stop visits. The app does not save a history of pointer movements or clicks.
- **Meet ChatGPT pets.** To find a nearby pet, the app checks window positions, sizes and properties. It can query executable paths to identify which processes own those windows. It may temporarily render a ChatGPT overlay window in memory and inspect its pixels to locate the pet. The frame can include other visible overlay content. The app discards the frame after processing and does not save it or send it anywhere. Turn this option off to stop automatic detection.

## What stays on your computer

The app saves your pet, size, behavior options, dock position, monitor identifier and any saved pet or manually marked desktop coordinates in `%LOCALAPPDATA%\desktop-dancing-pets\preferences.txt`. These settings persist after you quit or delete the executable.

To clear a marked location, right-click your pet and choose **Forget marked spot**. To reset all preferences, quit the app and delete the preferences file. If you used the earlier MusicBuddy version, also check `%LOCALAPPDATA%\MusicBuddy\preferences.txt`. The app can read that older file when the current one is missing.

If you explicitly run the developer tests with `/test`, they also write local test reports and pet previews. Reports can include audio levels and detected window coordinates. Review them before sharing.

## Browser demo and downloads

The demo plays a built-in tune. It does not listen to your device audio or microphone. Drawings and pet positions stay in the page and reset when you reload it. The demo does not upload them or use analytics or advertising scripts.

- **Hosting and downloads.** GitHub Pages serves the website. [GitHub logs visitor IP addresses for security](https://docs.github.com/en/pages/getting-started-with-github-pages/what-is-github-pages#data-collection). Opening the download dialog checks the latest version through GitHub’s public API. GitHub also handles release downloads and repository visits under the [GitHub Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).
- **Video.** Opening **Video** loads a YouTube player in privacy-enhanced mode from `youtube-nocookie.com`. This connects your browser to YouTube even before you press play. Google can receive your IP address, browser details and information about your interaction with the player. You can use the demo without opening **Video**. See [Google’s Privacy Policy](https://policies.google.com/privacy).
- **Other links.** Opening a link from the app or website takes you to the selected service, which processes your request under its own privacy policy.

## Questions

For general privacy questions, [ask in the Q&A section of GitHub Discussions](https://github.com/okmikaelaok/desktop-dancing-pets/discussions/categories/q-a). Discussions are public. Please leave out personal information, private screenshots and sensitive logs.
