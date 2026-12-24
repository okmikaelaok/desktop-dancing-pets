# Desktop Dancing Pets

## Concept

A tiny companion for people who play music while they work. The same pet can dance across the taskbar during a favorite song and settle into a corner when the screen belongs to a movie, a call, or a deadline.

![Pet choices and docking controls](images/v0.3.0/docking.png)

## Two ways to share the screen

**Free.** With walking enabled, the pet steps along the taskbar. Its feet lift as it speeds up, then it slows as they land. Stronger playback gives it a longer stride. At the edge it pauses, turns, and dances back. Hovering pauses travel so the menu is easy to reach.

**Docked.** Pick a corner on the current monitor. The pet keeps dancing in that spot. It stays put even when the pointer rests for 15 seconds or another pet passes by. The corner and monitor are saved. Drag the pet away or choose **Free** to resume normal behavior.

## Try it during a movie

1. Hover over the pet and choose **Small**.
2. Select **Bottom right**. If subtitles or player controls overlap, try **Top left**.
3. For a quieter companion, turn off both playback response and continuous dancing.
4. After the movie, choose **Free**. Your walking and visit preferences are still there.

## Ideas to explore

| Idea | What it would feel like | How to test it |
| --- | --- | --- |
| Movie mode | One click makes the pet small, dims it and tucks it away. | Leave movie mode and verify the previous size, corner and brightness return. |
| Dance styles | Rammy moonwalks, Cheddar shuffles, Mochi hops and Clover bounces. | Can someone recognize each pet from its movement alone? |
| A shared dance | Two pets meet, mirror a short routine, then part ways. | Check that neither pet covers the other or leaves its monitor. |
| Favorite perch | Save a custom spot beside a toolbar or above a music player. | Change the monitor layout and verify the pet stays reachable. |

## Design boundaries

Keep docking predictable. A song, pointer visit or dance-off should never pull a docked pet out of its corner. Keep sound processing local and use playback levels only. Make every automatic behavior easy to pause from the tray.
