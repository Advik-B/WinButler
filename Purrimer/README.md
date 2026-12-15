# Purrimer (generated)

Everything in this folder except this README is **generated** by
[purrimer-build](https://github.com/Advik-B/purrimer-build) from the Purrimer design system's
`tokens.json`. Don't edit it by hand: the next regeneration overwrites your changes.

To regenerate after a token or template change:

```powershell
pwsh tools/purrimer/regen.ps1                     # expects ../purrimer-build
pwsh tools/purrimer/regen.ps1 -BuildRepo <path>   # or point at the clone
```

The script builds with `--avalonia-namespace WinButler.Purrimer --avalonia-assembly WinButler`,
so the generated `avares://WinButler/Purrimer/...` URIs resolve from this folder.

| File | What it is |
| --- | --- |
| `Purrimer.axaml` | Tokens: lengths, radii, motion, fonts, text styles; colours per theme variant (Light = Blanc, Dark = Noir) |
| `Icons.axaml` | Octicons as `PmIcon<Name>16` / `PmIcon<Name>24` geometries |
| `Controls.axaml` | Control themes. Button, CheckBox, RadioButton, ToggleSwitch, ProgressBar and TabControl get them by default; the rest are `pm:` controls |
| `Controls/*.cs`, `PurrimerThemes.cs` | The `pm:` control classes, theme variants and easing helpers |
| `Fonts/` | Static TTFs: Mona Sans, Mona Sans Mono, Quicksand, JetBrains Mono, Playwrite GB S |

App-specific styles that Purrimer doesn't cover (the sidebar nav item, list rows, text style
classes) live in `Themes/WinButler.axaml` and are built only from these `Pm*` tokens.
