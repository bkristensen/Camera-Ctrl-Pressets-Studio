"""Render the editable SVG quick guide with localized screenshots and labels."""
import argparse
import base64
import json
from pathlib import Path
import re
import struct
import subprocess
import tempfile
from xml.etree import ElementTree as ET

SVG = "http://www.w3.org/2000/svg"
XLINK = "http://www.w3.org/1999/xlink"
ET.register_namespace("", SVG)
ET.register_namespace("xlink", XLINK)
ET.register_namespace("affinity", "https://www.affinity.studio/")
SOURCE = Path(__file__).resolve().parents[2]
LABEL_AREAS = (
    ("Title", 925, 435),
    ("Callout-Text", 126.322, 292),
    ("Callout-Text1", 126.322, 193),
    ("Callout-Text2", 126.322, 222),
    ("Callout-Text3", 126.322, 331),
    ("Callout-Text4", 126.322, 143),
    ("Callout-Text5", 948, 245),
)
FIT_TEXT = r"""
const svg = document.querySelector('svg');
const NS = svg.namespaceURI;
function fit(group) {
    const text = group.querySelector('text');
    const words = text.textContent.split(/\s+/u);
    const y = [...group.querySelectorAll('text')].map(t => parseFloat(t.getAttribute('y')));
    for (const extra of [...group.querySelectorAll('text')].slice(1)) extra.remove();
    text.removeAttribute('letter-spacing');
    const width = Number(group.dataset.width);
    const title = y.length === 1;
    const minSize = title ? 36 : 24;
    const measure = value => {
        text.textContent = value;
        return text.getComputedTextLength();
    };
    for (let size = title ? 72 : 36; size >= minSize; size--) {
        text.style.fontSize = size + 'px';
        const line = words.join(' ');
        if (measure(line) <= width) {
            text.setAttribute('y', (y[0] + y[y.length - 1]) / 2);
            return;
        }
        if (title) continue;
        let best;
        for (let i = 1; i < words.length; i++) {
            const lines = [words.slice(0, i).join(' '), words.slice(i).join(' ')];
            const longest = Math.max(...lines.map(measure));
            if (longest <= width && (!best || longest < best.longest)) best = {lines, longest};
        }
        if (!best) continue;
        text.textContent = '';
        for (let i = 0; i < 2; i++) {
            const span = document.createElementNS(NS, 'tspan');
            span.setAttribute('x', text.getAttribute('x'));
            span.setAttribute('y', y[i]);
            span.textContent = best.lines[i];
            text.append(span);
        }
        return;
    }
    throw new Error('Text does not fit: ' + words.join(' '));
}
document.fonts.ready.then(() => {
    try {
        for (const group of svg.querySelectorAll('[data-width]')) fit(group);
        document.documentElement.dataset.layout = 'ok';
    } catch (error) {
        document.documentElement.dataset.layout = error.message;
    }
});
"""


def find(root, node_id):
    return next(node for node in root.iter() if node.get("id") == node_id)


def localized_svg(screenshot, labels, locale):
    root = ET.parse(SOURCE / "docs/images/templates/app-quick-guide.svg").getroot()
    root.set("width", "1504")
    root.set("height", "1046")
    data = screenshot.read_bytes()
    if data[:8] != b"\x89PNG\r\n\x1a\n" or struct.unpack(">II", data[16:24]) != (1040, 660):
        raise ValueError(f"{screenshot} must be a 1040 × 660 PNG")
    image = find(root, "_Image1")
    image.set(f"{{{XLINK}}}href", "data:image/png;base64," + base64.b64encode(data).decode("ascii"))

    rtl = locale in {"ar", "ur"}
    if rtl:
        find(root, "main.png").set("transform", "translate(237.45262 193)")
        find(root, "Callouts").set("transform", "translate(1504 0) scale(-1 1)")

    for (node_id, x, width), label in zip(LABEL_AREAS, labels, strict=True):
        group = find(root, node_id)
        nodes = list(group.iter(f"{{{SVG}}}text"))
        for node in nodes:
            for child in list(node):
                node.remove(child)
        text = nodes[0]
        text.text = label
        group.set("data-width", str(width))
        title = node_id == "Title"
        text.set("x", str(x + width if rtl and not title else x))
        if title:
            text.set("text-anchor", "middle")
        if rtl:
            reflection = 2 * x if title else 2 * x + width
            text.set("transform", f"translate({reflection} 0) scale(-1 1)")
            text.set("direction", "rtl")
            text.set("unicode-bidi", "isolate")
        style = text.attrib["style"]
        text.set("style", ";".join(value for value in style.split(";") if not value.startswith("letter-spacing:")))

    return ET.tostring(root, encoding="unicode")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--browser", required=True, type=Path, help="Chromium or Microsoft Edge executable")
    parser.add_argument("--screenshots", required=True, type=Path, help="Directory holding <language>/main.png")
    parser.add_argument("--output", required=True, type=Path, help="Directory for the localized PNGs")
    args = parser.parse_args()
    strings = json.loads(Path(__file__).with_name("quick_guide_strings.json").read_text(encoding="utf-8"))
    locales = {path.stem for path in (SOURCE / "Shared/Locales").glob("*.xml")}
    if set(strings) != locales:
        parser.error("Quick guide translations must match the app languages.")
    args.output.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as working:
        folder = Path(working)
        for locale, entries in sorted(strings.items()):
            svg = localized_svg(args.screenshots / locale / "main.png", entries[:-1], locale)
            page = folder / f"{locale}.html"
            page.write_text(
                f'<!doctype html><html lang="{locale}"><meta charset="utf-8">'
                '<style>html,body{margin:0}svg{display:block}</style>'
                f'{svg}<script>{FIT_TEXT}</script>', encoding="utf-8"
            )
            output = folder / f"{locale}.png"
            result = subprocess.run(
                [str(args.browser), "--headless", "--disable-gpu", "--no-first-run",
                 "--hide-scrollbars", "--window-size=1504,1046", "--force-device-scale-factor=1",
                 "--default-background-color=00000000", "--virtual-time-budget=2000",
                 f"--user-data-dir={folder / 'chromium'}", f"--screenshot={output}", "--dump-dom", page.as_uri()],
                capture_output=True, timeout=30
            )
            if result.returncode or b'data-layout="ok"' not in result.stdout or not output.is_file():
                status = re.search(rb'data-layout="([^"]*)"', result.stdout)
                detail = status[1].decode("utf-8") if status else result.stderr.decode(errors="replace")[-1000:]
                raise RuntimeError(f"Unable to render and fit quick guide for {locale}: {detail}")
            data = output.read_bytes()
            if struct.unpack(">II", data[16:24]) != (1504, 1046):
                raise ValueError(f"Unexpected rendered dimensions for {locale}")
            (args.output / f"{locale}.png").write_bytes(data)
            print(f"{locale}: all labels fit")


if __name__ == "__main__":
    main()
