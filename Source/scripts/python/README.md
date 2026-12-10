# Python tools

[Product overview](https://camera-control-studio.briankristensen.dk/?lang=en)

Run these commands from the repository root with Python 3.

- `python Source/scripts/python/update_guide_subtitles.py --all --check` checks guide subtitles against the version in `Source/Directory.Build.props`.
- `python Source/scripts/python/update_guide_subtitles.py da/SETUP.md en/SETUP.md de/SETUP.md` updates the guides you name. Use `--all` after reviewing the guides for a release.
- `python Source/scripts/python/render_guide_print_review.py <preview-folder>` checks the printed rules and combines page headers and footers into one PNG. Install Pillow first. Use Poppler’s `pdftoppm -f 1 -l 1 -singlefile -png -r 120` to render one `*-first.png` per guide. Pass `--dpi` if you render at a different resolution.

Keep one-off edit scripts and generated previews in a temporary folder.

## Quick guide

Use the SVG in `docs/images/templates/app-quick-guide.svg` and update the labels in `quick_guide_strings.json`. Capture a 1040 × 660 `main.png` in each app language. The renderer keeps the template artwork and checks that every label fits.

From `Source`, run this command with the path to Chromium or Microsoft Edge and the folder containing the localized captures.

```powershell
python scripts/python/render_quick_guide.py --browser <browser.exe> --screenshots <capture-folder> --output docs/images/quick-guide
```
