# Stroik 1.32

- Stroik has a new factory tuning-fork calibration for all 88 notes from A0 to C8. The volume and harmonics are set per note. Custom calibrations still take precedence.
- When a loud note or pair exceeds the sample range, Stroik turns down the entire signal. This preserves the balance of the notes and their harmonics without clipping the peaks.
- The Windows package includes Calibrator 1.0.4 with the same factory calibration and clipping protection.

## Stroik 1.31

- Piano tuning can proceed upward or outward from the center in fifths or a custom interval of 1 to 87 semitones. The fifths plan visits every semitone, moving left first and then right. It starts at G4 on 85-key pianos and A4 on 88-key pianos.
- Consonance checking offers Off, fifth, octave, a set of major third, fourth, fifth and octave, and custom comma-separated notes. The centered plan defaults to fifths.
- The Speech volume slider in Settings controls Stroik announcements from 0 to 100%. At zero, announcements are muted and hybrid mode skips waiting for speech.
- The Windows package includes Calibrator 1.0.3.

## Stroik 1.30

- In Beginner view, press **Tab** to move to the guidance for the tuning method or selected instrument. NVDA reads the line at the caret, and **Down Arrow** reads the next line. **Insert+A** in NVDA’s laptop layout starts continuous reading.
- Stroik preserves a manual selection when you return to the guidance field. The Windows ZIP includes Calibrator 1.0.3.

## Stroik 1.29

- In **Settings**, choose **Open calibrator**. Stroik launches `Stroik-Kalibrator.exe` from its own folder. If the file is missing, Stroik offers to download it.
- When launched from Stroik, the calibrator loads the active fork calibration or the built-in factory preset for 71 notes. **Apply in Stroik** sends the changes to the tuner and closes the calibrator window. Use **Ctrl+S** first if you also want a separate JSON file. **Ctrl+O** opens a calibration file.
- Calibrator 1.0.3 shares Stroik's appearance. Under **Appearance theme**, choose **Match Stroik**, **Light**, or **Dark**. The theme preference is stored next to the program, separately from calibration files.

## Stroik 1.28

- In the note list, Ctrl+Up moves down an octave and Ctrl+Down moves up. I or S selects the next sharp note. Hold Shift to go to the previous one.
- Classic shows a short note name and fewer controls. Beginner retains the octave list, piano key positions, and buttons for Alt+N and Ctrl+Shift+N. The frequency field explains direct entry, for example 435.
- Visual mode shows strings and pegs for ukulele, guitar, bass and violin. Both ukulele tunings show which way to turn on the illustrated headstock. The active string and peg use the same colours as piano keys.
- Beginner guidance now covers the tuning pin layout on upright and grand pianos and the illustrated ukulele peg layout.

## Stroik 1.27

- New profiles start in speaker hybrid. An ascending piano plan starts at A0. Stroik keeps existing settings.
- Choose cents, hertz, or both in either order for announcements. You can check a fifth at every fifth position in the tuning plan.
- The fork has factory calibration for 71 notes and softer upper bass partials. Fork-mode navigation requires two short taps separated by silence.
- The switch in Instrument Mapping shows whether map or standard tuning is active. Switching to standard keeps the map readings.
- Windows Calibrator 1.0.2 has automatic preview and an upper-bass-harmonics slider. Ctrl+O opens a JSON file and Ctrl+S saves changes to the same file. The first save lets you pick its name and location. Both Stroik editions can read older and newer calibration files.
- Type a note such as C4 in the target list. Ctrl+Up/Down changes octave. Alt+M toggles the microphone.

- For a first download, use the complete Windows ZIP. Extract it to one folder to get Stroik.exe, Stroik-Kalibrator.exe, guides and checksums together.
- If the calibrator is missing or out of date, Stroik asks at startup whether to download it. Declining skips further offers for the missing program or the same version. Disable **Check for the calibrator at startup** at any time, or use **Check calibrator now** in Settings.
- After you confirm, Stroik verifies size, SHA-256 and version before saving the calibrator next to the tuner EXE. Calibrator 1.0.1 shows its version in the window title.

- Stroik saves preferences to `Stroik.settings.json` next to `Stroik.exe`. Logs, updater files and the NVDA library are under `Stroik-data`. Copy the whole folder to move the program and its data.
- On first launch Stroik preserves the profile, instrument map and fork calibration. It copies `%LOCALAPPDATA%\Stroik` to a backup under `Stroik-data\migracja-*`. Existing settings next to the EXE take priority. Stroik removes the old directory once it has verified the copy.
- Extract the ZIP to a writable folder. If a file is locked or access is denied, Stroik keeps the source data that still needs migrating and retries on the next launch.
- If the old settings file itself is temporarily locked, Stroik waits before creating a profile. Once the file is unlocked, the next launch activates the existing settings.

- In speaker hybrid, enable the two-tap checkbox. After an in-tune announcement, the reference stays silent while you tap twice. The taps can be unpitched. With no gesture, the reference repeats the same note. A detuned reading uses the configured 0–60 second pause.
- A4 = 440 Hz is the usual reference for postwar pianos. Prewar instruments may have been built for lower pitch. Have a technician assess an old piano before raising its pitch.
- In **Instrument mapping**, choose octave, note and 1–10 strikes. Select **Start mapping**, let each strike decay and wait for its announcement. Stroik assigns the average frequency in hertz to the selected note. A complete series is stored automatically. Pick the next note in the list, use the button, or tap twice after saving the reading. **Finish mapping** stops capture. **Save mapping file** (Ctrl+S) exports JSON. **Use map for tuning** makes the readings the targets for the tuner and fork. Unmapped notes use standard tuning. Both platforms read the same file.
- **Stroik-Kalibrator.exe** has one list of 88 notes. Set harmonics (0–200% of the Stroik baseline) and volume (0–150%) per note. 100% is the baseline and 0% harmonics yields a pure tone. Alt+U plays the selected note. Ctrl+S saves JSON. In Stroik, use **Settings → Open fork calibration** on either platform. Calibration affects timbre and level, while mapping sets pitch.
- Settings provide separate fork and microphone-monitoring volume sliders. Windows also exposes separate mixer sessions for the active streams. Both apps use the default audio output. Use headphones for microphone monitoring.

- Contra A now has the same harmonic support as lower notes. Both platforms use matching timbres without octave transposition. Bass audibility still depends on speakers.
- Classic hybrid starts its reference immediately without a tutorial. Beginner view reads guidance first. The existing Windows behavior is retained and has been added to Android.
- The result pause accepts 0–60 seconds, including 1 and 2. Zero resumes the reference immediately after actual speech completion and is the new default. Saved Windows delays are retained. Android offers the same setting with a slider and numeric entry.
- Android Classic note lists omit key positions. Added beginner method descriptions and black-key selection with Left/Right arrows. App TTS reads results and tutorials even with TalkBack so completion can be observed; TalkBack still handles navigation.

Current Windows 1.26 changes are described above; older version sections are historical.

[Native Android 1.10](https://github.com/proszczok2002/Stroik/releases/tag/android-v1.10) is available. See the [Android guide](android/README.en.md) and [device report](android/DEVICE_TESTS.md). Windows updates use a separate release channel.

**An accessible Windows x64 instrument tuner for blind and visually impaired musicians.** It offers microphone based tuning or a synthesized tuning fork, keyboard controls, screen reader announcements, and interfaces in PL, EN, DE, RU, FR and ES.

[Dokumentacja po polsku](README.md) · [Latest release](https://github.com/proszczok2002/Stroik/releases/latest) · [Changelog](CHANGELOG.md)

[Deutsch](README.de.md) · [Русский](README.ru.md) · [Français](README.fr.md) · [Español](README.es.md)

## Download

For a first download, choose the complete ZIP in GitHub Releases. You can also download `Stroik.exe` separately. It is self-contained and needs no .NET installation. Keep it in a writable folder for automatic updates. The EXE is unsigned, so Windows may display a SmartScreen warning. Compare its SHA-256 with `Stroik.exe.sha256` using `Get-FileHash .\Stroik.exe -Algorithm SHA256`.

## Tuning methods

**Tuning fork** is selected on the first launch. **Strike tuning fork** plays a decaying tone for the selected note. Automatic strikes can be enabled with an interval of 1–10 seconds. This is a synthesized approximation of a struck fork, not a recording. Volume depends on Windows and your speakers. If unsure about tuning by ear, practise first on a modest, easy-to-handle instrument such as a ukulele or guitar; a broken string can still injure.

**Electronic tuner** uses the default Windows microphone. Start the microphone, play one note, then let it stop. After about 0.45 seconds of silence, the result appears in a text field and is spoken by NVDA or app synthesis. Buttons repeat the last result and test a screen reader announcement without the microphone. The last selected method is remembered across launches.

### Hybrid practice and fork navigation in 1.13

Choose **Hybrid — speakers (alternating)** or **Hybrid — headphones**, then **Start microphone**. The speaker variant plays the reference for 3 seconds, ignores microphone samples for 3.4 seconds, then listens to your instrument. After the note stops, it announces the reading, waits for SAPI or NVDA 2026.3+ speech to end plus the selected pause (0–60 seconds, default 0; saved delays are retained), then repeats the reference. Beginner view reads guidance first using NVDA 2024.1+ synchronous speech; other readers receive an accessible Start-after-guidance dialog. Reverberation can still affect readings. Changing the target plays the new reference. **Stop microphone** ends the cycle.

The headphone variant listens while the tuning fork plays. Optional **Monitor microphone in headphones** is off by default. Put headphones on first: routing the microphone through speakers can cause feedback. Monitoring uses the default Windows devices, changes no system settings and has hardware and driver dependent latency.

**Two strikes advance to the next note in the selected order** works with the fork and hybrid methods. In Fork, this checkbox alone starts/stops the microphone, including on reopening with the option saved. Separate microphone buttons are hidden. Start hybrids with the microphone button. Two distinct attacks within the selected time advance according to the tuning plan and play the new reference. Fork-only mode uses an acoustic gesture that incidental noises may trigger. Speaker hybrid leaves a quiet window for two taps after the in-tune announcement. Headphone hybrid requires pitch confirmation for both attacks. Listening waits for the app's own fork tone to decay. Automatic fork strikes are at least 6.5 seconds apart with tap navigation enabled. **Ctrl+N** still advances manually.

### Piano tuning order

- **Ascending from selected note** moves up one semitone at a time. The default starting note is A0.
- **Fifths outward from the center** starts on G4 for 85 keys (A0–A7) or A4 for 88 keys (A0–C8). It moves seven semitones to the left, then seven to the right of center, without repeating the starting note. Subsequent blocks continue to the ends of the keyboard.
- **Custom** follows the same pattern with an interval of 1–87 semitones. Every semitone within the blocks is included.

From G4, the first block is G4, F♯4, F4, E4, D♯4, D4, C♯4, C4, then G♯4, A4, A♯4, B4, C5, C♯5, D5. From A4, the first block extends from D4 to E5. The plan guides note selection. For a pitch change on an old piano, follow a [technician’s assessment and pitch-raising procedure](https://www.ptg.org/teacher-resources/caring-for-a-piano/pitch-raising).

### Checking consonance

Under **Check consonance**, choose **Off**, a fifth, an octave, **Major third, fourth, fifth and octave**, or **Custom notes**. Centered tuning defaults to fifths. For a custom set, enter notes with octave numbers separated by commas, such as `c4,g4,a4`. The first note pairs with each subsequent note in order, giving C4–G4 and C4–A4 in this example. The fork plays both notes in the pair together.

For microphone measurements, play the lower note, let it stop, and wait for confirmation. Then play the upper note and let it stop too. A set moves to the next pair after the measurement. Results give deviation from equal temperament in cents, plus estimated ideal-harmonic beats for supported intervals.

**Together — experimental** analyses about 1.4–1.5 seconds of audio; play the pair for about 2 seconds near the selected target (search range ±60 cents). It measures two spectral components, which need not be two separate strings. Especially for octaves, a lower note's harmonic can mimic the upper note. Confirm with separate measurement. It cannot certify that the whole instrument has no audible beats.

An equal-tempered fifth may correctly have slow beats. Piano partials are inharmonic and stretched octaves may be needed. Beat estimates from fundamentals do not measure the actual beating of every partial. [UNSW acoustics explanation](https://newt.phys.unsw.edu.au/jw/musFAQ.html).

## Views and notes

**Strikes that are too weak or too strong can cause inaccurate readings.** Play evenly and avoid microphone clipping. Beginner view also includes this advice. The separate octave list for piano and chromatic modes is available in Beginner view. Open-string presets retain their instrument note lists; switch to chromatic mode for other octaves.

**Beginner view** provides guidance for the selected instrument. **Classic view** uses a compact layout. Tab and Shift+Tab move between controls. Piano and chromatic modes have the full note list in both views. In the list, **Ctrl+Up** goes down an octave and **Ctrl+Down** goes up. **I** or **S** selects the next sharp note, and holding **Shift** selects the previous one. For string instruments, arrows move through open strings and the octave selector is hidden.

Piano and chromatic modes cover up to 88 notes from A0 to C8. The centered piano orders use the selected key count. The defaults are **piano and A0**. Microphone measurement at the extremes depends heavily on hardware and harmonics; synthetic tones have been tested, not every real instrument.

## Instruments

Choose piano, guitar, ukulele, violin, bass guitar or chromatic mode in the **Instrument** list. Standard open-string presets are:

| Instrument | Strings in list order |
| --- | --- |
| Guitar | E2–A2–D3–G3–B3–E4 (strings 6–1) |
| Ukulele | G4–C4–E4–A4 (strings 4–1, high G) |
| Violin | G3–D4–A4–E5 (strings 4–1) |
| Bass guitar | E1–A1–D2–G2 (strings 4–1) |

English **B** is Polish **H**; English **B-flat** is Polish **B**. The presets use the standard tunings described by [Fender for guitar](https://www.fender.com/articles/setup/standard-tuning-how-eadgbe-came-to-be), [Kala for ukulele](https://kalabrand.com/pages/ukulele-tuning), [Yamaha for violin](https://www.yamaha.com/en/musical_instrument_guide/violin/mechanism/mechanism002.html) and [Fender for bass](https://www.fender.com/articles/instruments/5-tips-to-move-from-guitar-to-bass).

In electronic mode, select an open string or **Automatic**. With a string instrument selected, automatic mode compares the input with the nearest open string of that instrument; piano and chromatic modes use the nearest chromatic note. The tuning fork plays the selected pitch. For other alternate tunings, low-G ukulele, five-string bass or fretted notes, use chromatic mode and select the note manually. The instrument is remembered and included in JSON profiles. Older profiles without this field load as piano.

**Piano limitation:** selecting piano does not measure each string's inharmonicity or calculate a stretched-octave tuning curve. A frequency indicator alone cannot replace skilled whole-piano tuning. [Piano Technicians Guild explains stretch tuning](https://my.ptg.org/communities/community-home/digestviewer/viewthread?CommunityKey=6265a40b-9fd2-4152-a628-bd7c7d770cbf&MessageKey=c2e42d9f-6450-4ec6-a2d3-48f3b6a2ae79&tab=digestviewer).

## Settings and profiles

**Ctrl+Q** closes the app and stops microphone capture, tuning fork playback and update checks. **Quit (Ctrl+Q)** is also available in the context menu.

After tuning method, choose instrument and view. The remaining controls are A reference frequency, microphone sensitivity, in-tune tolerance in cents, and target note or string. Octave selection is available for piano and chromatic modes. **A=440 Hz** is the standard. Some older instruments may need a lower pitch such as 430–435 Hz, but age alone does not determine a safe value. **Before raising an old piano to 440 Hz, ask a piano technician to assess its design, condition and appropriate pitch.** Do not assume every nineteenth-century instrument should use 430–435 Hz. [Piano Technicians Guild: pitch raising](https://www.ptg.org/teacher-resources/caring-for-a-piano/pitch-raising) · [PTG: care for older pianos](https://my.ptg.org/ptgmain/piano/care/care-faqs)

Microphone sensitivity has descriptions for quiet instruments, normal conditions and background noise. Tolerance uses cents; the reported difference also includes hertz. Settings are saved locally, including language, theme, method, instrument, view, note and fork interval.

**Ctrl+S** or **Save settings file** in the context menu exports a JSON profile. **Ctrl+O** or **Open settings file** imports one. You can keep profiles for home, a café or a historic instrument. Profiles include the tuning method and no recordings. The **Settings** tab contains language, dark theme and the manual update check. The **Tuner** tab contains the tuning controls and profiles. Both tabs are keyboard accessible and have localized accessibility names.

In **Settings**, **Speech volume, percent** adjusts Stroik’s announcements from 0 to 100%. At 0% announcements are muted and hybrid mode skips the wait for speech. Your screen reader’s settings control its navigation speech.


## Double strikes in 1.07

In electronic mode, after an in-tune result, two distinct strikes at the target pitch can select the next note. **Maximum gap between two strikes** can be set from **0.5 to 2.5 seconds**; the new default is **1.2 seconds**. A longer gap gives more time for the second strike, but may increase accidental advancement. You can turn this feature off or use **Ctrl+N** to advance manually.

The detector allows strikes of different volumes, but both must exceed the microphone threshold and be recognized at the target pitch. If a quiet ukulele is still missed, try the microphone sensitivity for a quiet instrument. Wait for the result announcement to finish before striking. The chosen time is saved locally and in JSON profiles. Behavior with a particular microphone, ukulele or piano still needs a hardware test.

## Tuning fork in 1.06

When **Strike tuning fork automatically** is unchecked, **Alt+U** plays one immediate strike. The **Strike tuning fork** button does the same.

When checked, the fork strikes repeatedly at the selected interval. **Alt+U** pauses or resumes the cycle without unchecking the option. A label below the option reports whether automatic strikes are running, paused, or in manual mode; screen readers can access this status too. A checked automatic mode starts running again when the app is relaunched.
## Fixes in 1.05

Version 1.05 introduced Alt+U for the tuning fork. Its current behavior is described in the 1.06 section above. The automatic-mode choice is saved in settings and profiles.

The updater retries transient network errors and interrupted EXE downloads. Startup and periodic checks do not show connection errors; **Check for updates** retries manually. Before closing the app, it checks write access to the EXE folder. After a successful replacement, the new version retries removing the old copy if it was briefly locked. SHA-256 verification remains mandatory. Diagnostics are stored in `Stroik-data\update.log` beside the EXE.
## New in 1.04

**Hands-free navigation.** In electronic mode, after an in-tune result, wait for the announcement to finish. Two distinct strikes of the same string or key, each recognized at the target pitch, select the next note. Their allowed time can be changed as described in the 1.07 section above. **Ctrl+N** or **Next note** advances manually. Detection depends on the microphone, playing level and instrument; check the selected note before moving a tuning lever.

**Piano order.** Version 1.04 introduced tuning plans. See [Piano tuning order](#piano-tuning-order) for the current options.

**Keyboard guide.** In piano mode, a text description locates each white or black key relative to groups of two and three black keys. Enable graphics in **Settings** for a virtual keyboard with the selected key marked by a dot and a live tuning deviation meter in electronic mode. Graphics default to off when a screen reader is detected. Detection is imperfect, and the setting can always be changed manually.

**Ukulele and string position.** Standard high-G tuning, floor to ceiling, is A4–E4–C4–G4 (strings 1–4). The swapped A/G option is G4–E4–C4–A4. The choice persists in settings and JSON profiles. On guitar, floor to ceiling is E4–B3–G3–D3–A2–E2; G is string 3. [Kala: ukulele string order](https://kalabrand.com/blogs/home/ukulele-tuning-decoded) · [Fender: guitar string numbering](https://www.fender.com/articles/chords/read-guitar-chord-charts)

**Microphone correction.** Enter a manual correction from −100 to +100 cents in **Settings**, after comparing with a known reference. Positive values raise the reading. This is a fixed measurement offset, not automatic microphone calibration. The value is included in JSON profiles.
## Updates

In Settings, disable **Automatically check for updates** or choose an interval from **1 to 1440 minutes** (default 5). Disabling it stops both startup and periodic checks; **Check for updates** still works manually. Choices are saved locally and in JSON profiles.

Since 1.12, checks also run periodically while the app is open (every 5 minutes by default). Background checks do not announce that no update is available or that a connection failed. A release notes dialog appears only when a new version is detected, once per version per app session. After declining, use Check for updates to reopen the offer. Checks do not overlap, and the timer stops when the app closes.

On launch, Stroik checks the latest stable GitHub release. If a newer version is available, it shows the Polish or English release changes in a scrollable confirmation dialog. Choosing **Yes, download and install** downloads the EXE and SHA-256 file, checks the hash, closes the old process, replaces the EXE, launches the new one and deletes the old backup. It attempts rollback on replacement failure. **Check for updates** and **Latest changes** are available in the **Settings** tab. Latest changes shows the installed version's notes even offline. Automatic replacement requires a writable folder and the filename `Stroik.exe`. Recordings and results are never uploaded.

Settings also includes **About Stroik**, **Proszczok website**, **Support via PayPal** and **Support via Revolut**. About explains the app's purpose and credits its creator, Proszczok with Codex, and the original idea by Witold. The other buttons open [proszczok.pl](https://proszczok.pl/), [PayPal](https://paypal.me/proszczok) and [Revolut](https://revolut.me/r_rosiejka) in a browser. Support is voluntary; Stroik does not process payments.

After a checkbox is activated with the mouse or Space, the app announces its name and “checked” or “unchecked” to a screen reader. This applies to dark theme, graphics, automatic tuning fork strikes, double-strike navigation and the octave selector. Loading settings does not produce these announcements. Actual NVDA speech still needs testing on the user's computer.

## Limits and building

Version 1.11 improves short and decaying note detection and completes a measurement when unpitched background noise remains. Changing the target, instrument, reference pitch or sensitivity starts a fresh measurement without restarting the microphone. Capture errors are reported so the microphone can be restarted. Synthetic signal tests do not replace testing in actual playing conditions.

The approximate microphone detection range is 27.5–4200 Hz for one steady note. Displaying 0.1 Hz does not imply guaranteed accuracy. Measurement pauses for 1.5 seconds after a result to avoid mistaking a screen reader's voice for another note. Real microphone, instrument, NVDA and speaker behavior requires hardware testing.

Build on Windows with .NET SDK 10:

```powershell
dotnet run --project tests/PitchChecks.csproj -c Release
dotnet build Stroik.csproj -c Release
powershell -NoProfile -ExecutionPolicy Bypass -File .\build-release.ps1
```

The script keeps the latest EXE, SHA-256 file and ZIP at the top level of `dist`. After a successful new-version build, it moves previous release files and older build and verification directories into `niepotrzebne` at the project root (`F:\stroik\niepotrzebne`) without automatically deleting them. Increase the version in `Stroik.csproj` before the next release. The script blocks an accidental rebuild of an existing version; use `-RebuildSameVersion` only for an intentional rebuild before publication. Source code, tests and the local SDK remain available.

Pitch detection uses YIN, audio input uses Windows waveIn, and accessibility announcements use UI Automation. The project uses the [MIT license](LICENSE). Please report bugs through [Issues](https://github.com/proszczok2002/Stroik/issues).


## Changes in 1.17

- Fixed stale fork audio after changing consonance. Selecting fifths or octaves immediately plays both notes together, including manual mode without microphone capture. Selecting Off immediately restores a single note.
- Direct note-list selection, octave changes and concert-A changes also refresh playback immediately. Arrow and Next note navigation remain supported without duplicate strikes.
- Consonance help and the list accessibility description name both notes. The selected note is the lower note: C4 gives C4 + G4 (261.63 + 392.00 Hz at A=440); G4 gives G4 + D5 for an upward fifth.
- To repeat the same note, clear automatic strikes and press Alt+U or Strike tuning fork. The separate piano-tab suggestion has been recorded for later design; it is not part of this fix.

PCM tests after actual UI events cover fifths, octaves, Off, A=435/440 and manual/automatic fork modes. Listening on the affected computer and NVDA were not tested. This is a Windows fix.


## Changes in 1.18

Piano key positions are included in note-list options. Beginner target changes also announce position; Classic keeps the short note name. For example, G4 is the white key between the first and second black keys of a three-key group. Descriptions include black keys.


## Changes in 1.19

Stroik 1.19

- Classic view hides tuning advice, the 440 Hz standard hint and stale piano guidance after instrument changes. The reference field is labelled Frequency, Hz.
- Hybrids show microphone controls and their acoustic double-strike option. Manual and automatic fork controls belong only to Fork. In-tune confirmed navigation belongs only to Electronic. Detuned attacks cancel an armed gesture; both attacks must meet the configured tolerance with fresh pitch confirmation.
- Shift+Alt+N and Shift+Ctrl+N select the previous planned note; Alt+N and Ctrl+N advance. Plan completion stops active tuning.
- Repair Polish speaker/headphone/interval labels. Numeric entry accepts either decimal separator. Reader notifications are retained; asynchronous SAPI speech is available without a detected screen reader. Speaker hybrid waits for its own SAPI speech to finish.
- Stronger bass levels with quiet upper partials help small speakers. Fifths still play the selected pair together: C4+G4 is 261.63+392.00 Hz at A=440. Tone endings fade smoothly. Bass audibility and perceived octave still depend on speakers; the reference is not transposed.
- The visual target key is red when detuned, green within the selected tolerance and blue before a reading. Text and the meter continue to report the result.

Validation: PL/EN, typed digits and decimal separators, shortcuts, visibility, five consecutive hybrid results, strict attack tolerance, five-octave fifth spectra, actual SAPI start/completion and existing audio/updater regression. Human NVDA listening and the reporter's real instrument remain unverified.

[SAPI completion API](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/ee125654(v=vs.85)).


## Changes in 1.20

Stroik 1.20

- Added German, Russian, French and Spanish alongside Polish and English: interface, messages, notes, guidance, profiles and guides.
- Stronger upper partials support the lowest fork register without transposing it. Small speakers can still limit bass.
- In Fork, the two-strike checkbox owns microphone capture; separate microphone buttons are hidden. Startup requires a brief quiet period so it cannot count as an attack. Automatic playback leaves time for the gesture.
- Beginner hybrid waits for NVDA/SAPI guidance. Other readers get an accessible Start-after-guidance dialog. Classic starts immediately. The new result pause is 3–60 seconds, default 8; NVDA 2026.3+ and SAPI hold the reference while speaking.
- Shorter Classic feedback: Piano, note lists without positions, automatic checkbox without extra manual-mode text. Numbers use a single editable text control with arrow keys and comma/dot entry, without a spin-button role.
- Up/Down select white keys; Left/Right select only black keys. Planned Next/Previous still visits all notes in the selected plan.
- Added purpose descriptions for all four methods and keyboard-accessible instrument guidance in Beginner; F1 also opens it on demand.

NVDA Controller Client: [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md), LGPL 2.1.
