# Cozy game audio

The original synthesized character meows are retained. The other effects and
music use edited recordings, all released under Creative Commons Zero (CC0).

- [Wood Knock](https://freesound.org/people/Mrguff/sounds/369710/) by Mrguff
  supplies button taps, contact, bounce, and the retry cue.
- [Jacket/Cloth Rustle 9](https://freesound.org/people/brandondelehoy/sounds/494797/)
  by brandondelehoy supplies the launch cue.
- [Wind chimes 3 (quiet)](https://freesound.org/people/giddster/sounds/437335/)
  by giddster supplies merge, combo, and win cues.
- [Acoustic Guitar Loop](https://freesound.org/people/mooncubedesign/sounds/344082/)
  by mooncubedesign supplies the background music.

## Assets

`Assets/Resources/CozyAudio` contains 14 WAV clips at 44.1 kHz / 16 bit.
The guitar loop is streamed. Short effects are preloaded and decompressed.

## Integration

`CozyAudio` starts automatically in any scene. The one persistent music
source survives scene changes; existing `AudioManager.Play` calls route to
the new system. No scene rebaking or balancing setup is required.
`CozyButtonSound` listens to actual Button.onClick events, including keyboard
activation. Existing cozy buttons bind immediately; other dynamically
created buttons are discovered within half a second.

Seven fixed effect sources prevent unlimited overlap. Bounce/contact share
a 160 ms limiter. Merge/combos have short retrigger limits; meows rotate no
more than once every 800 ms. Combo tiers use different lengths and passages of the chime recording,
and the larger cue replaces the previous combo's tail. Playback uses
unscaled time so pause-menu feedback works. App focus/pause silences audio.

The existing saved Sound and Music settings independently control their
buses. Startup respects saved preferences. No player progression migration
or reset is performed. Music fades in, then stays continuous across scenes.

## Verification

Run `CozyAudioTests.Run` in Unity batch mode. Results are written to
`AudioReports/AudioTests.PASS.txt`; test settings use an isolated save.
Source recordings are trimmed, filtered, and level-matched before import.
