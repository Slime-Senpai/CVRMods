# SleepPoses

Change your AAS automatically when you lie on your back and sides. Useful for laying down animations

It uses your headset to tell if you are lying on your left side, your right side or your back, and then changes the Advanced
Avatar Settings that you chose for it.

## Setting It Up

Go to each pose and select the settings one by one.

When you add a setting in a pose, it appears in suggestions for the other poses.

Upright applies both when you get up or turn Sleep Poses off, for special cases.

## Settings

"Right Now" shows your head tilt, to help tune the values.

| Setting | Default | Change it if |
|---|---|---|
| Lean to Lie Down | 50° | Raise it if it triggers while you sit or look up. Lower it if it doesn't notice that you're laying down |
| Roll to a Side | 60° | Raise it if it switches to a side when you only turn your head. Lower it if it stays on your back when you roll on your sides |
| Hold Time | 2 s | Raise it to have more debounce before it switches poses. Lower it if it takes too long |

There is hysteresis to avoid flickering between poses (you have reach 60% of the setting for it to toggle back off).
