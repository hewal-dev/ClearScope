#!/usr/bin/env python3
"""Nexus-Promo-Bilder für ClearScope erzeugen (Autorenwerkzeug, optional).

Aufruf:
    python3 tools/build_nexus_media.py screenshot1.png screenshot2.png screenshot3.png
    NEXUS_SOURCES="a.png:b.png:c.png" python3 tools/build_nexus_media.py
    # oder Bilder nach media/sources/ legen und ohne Argumente starten

Erwartet in dieser Reihenfolge:
    1 = gezoomter Kreis auf Zombie (HUD sichtbar)
    2 = normale Sicht ohne Zielen (ruhige Szene, Hintergrund)
    3 = gezoomter Kreis auf Bär

Schreibt Thumbnail, Header, Galerie und Kontaktbogen nach media/nexus/.
Benötigt Pillow sowie DejaVu-Schriften (überschreibbar per NEXUS_FONT_BOLD / NEXUS_FONT_REGULAR).
"""
import os
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "media" / "nexus"
OUT.mkdir(parents=True, exist_ok=True)

SLUG = "clearscope"
NAME = "CLEARSCOPE"
TAGLINE = "SCOPE ZOOM WITHOUT THE BLACK BORDER"


def resolve_sources() -> list[Path]:
    """Bildquellen aus Argumenten, NEXUS_SOURCES oder media/sources/."""
    raw = list(sys.argv[1:])
    if not raw and os.environ.get("NEXUS_SOURCES"):
        raw = [p for p in os.environ["NEXUS_SOURCES"].split(os.pathsep) if p]
    if not raw:
        default_dir = ROOT / "media" / "sources"
        if default_dir.is_dir():
            raw = sorted(str(p) for p in default_dir.glob("*.png"))
    if not raw:
        raise SystemExit(
            "FEHLER: Keine Bildquellen angegeben.\n"
            "  python3 tools/build_nexus_media.py <shot1.png> <shot2.png> <shot3.png>\n"
            'oder NEXUS_SOURCES="a.png:b.png:c.png" setzen oder Bilder in media/sources/ legen.'
        )
    paths = [Path(p).expanduser() for p in raw]
    missing = [str(p) for p in paths if not p.is_file()]
    if missing:
        raise SystemExit("FEHLER: Diese Bildquellen fehlen:\n  " + "\n  ".join(missing))
    return paths


SOURCES: list[Path] = []

FONT_BOLD = os.environ.get("NEXUS_FONT_BOLD", "/usr/share/fonts/TTF/DejaVuSansCondensed-Bold.ttf")
FONT_REGULAR = os.environ.get("NEXUS_FONT_REGULAR", "/usr/share/fonts/TTF/DejaVuSans.ttf")
WHITE = (244, 246, 244, 255)
MUTED = (177, 184, 180, 255)
ORANGE = (232, 137, 42, 255)
GREEN = (36, 225, 67, 255)
RED = (244, 48, 45, 255)
GOLD = (236, 158, 50, 255)


def font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont:
    path = FONT_BOLD if bold else FONT_REGULAR
    if not Path(path).is_file():
        candidates = [
            "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf" if bold
            else "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
            "/usr/share/fonts/TTF/DejaVuSans.ttf",
        ]
        path = next((p for p in candidates if Path(p).is_file()), "")
        if not path:
            raise SystemExit(
                "FEHLER: Schriftart nicht gefunden.\n"
                "Per NEXUS_FONT_BOLD / NEXUS_FONT_REGULAR übergeben oder DejaVu installieren."
            )
    return ImageFont.truetype(path, size)


def cover(img: Image.Image, size: tuple[int, int]) -> Image.Image:
    iw, ih = img.size
    tw, th = size
    scale = max(tw / iw, th / ih)
    resized = img.resize((round(iw * scale), round(ih * scale)), Image.Resampling.LANCZOS)
    left = (resized.width - tw) // 2
    top = (resized.height - th) // 2
    return resized.crop((left, top, left + tw, top + th))


def contain(img: Image.Image, size: tuple[int, int]) -> Image.Image:
    iw, ih = img.size
    tw, th = size
    scale = min(tw / iw, th / ih)
    return img.resize((max(1, round(iw * scale)), max(1, round(ih * scale))), Image.Resampling.LANCZOS)


def background(img: Image.Image, size: tuple[int, int]) -> Image.Image:
    bg = cover(img, size).filter(ImageFilter.GaussianBlur(30)).convert("RGBA")
    bg.alpha_composite(Image.new("RGBA", size, (4, 8, 8, 218)))
    draw = ImageDraw.Draw(bg, "RGBA")
    for y in range(size[1]):
        alpha = round(40 + 90 * y / max(size[1] - 1, 1))
        draw.line((0, y, size[0], y), fill=(0, 0, 0, alpha))
    draw.polygon([(0, 0), (size[0] * 0.68, 0), (size[0] * 0.40, size[1]), (0, size[1])], fill=(5, 9, 9, 90))
    return bg


def paste_card(canvas: Image.Image, img: Image.Image, xy: tuple[int, int], max_size: tuple[int, int],
               accent=ORANGE, border: int = 3, shadow: int = 22) -> tuple[int, int, int, int]:
    card = contain(img.convert("RGBA"), max_size)
    x, y = xy
    shadow_img = Image.new("RGBA", (card.width + shadow * 2, card.height + shadow * 2), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow_img, "RGBA")
    sd.rounded_rectangle((shadow, shadow, shadow + card.width, shadow + card.height), radius=8, fill=(0, 0, 0, 205))
    shadow_img = shadow_img.filter(ImageFilter.GaussianBlur(shadow // 2))
    canvas.alpha_composite(shadow_img, (x - shadow, y - shadow))
    frame = Image.new("RGBA", (card.width + border * 2, card.height + border * 2), accent)
    frame.alpha_composite(card, (border, border))
    canvas.alpha_composite(frame, (x - border, y - border))
    return x, y, card.width, card.height


def chip(draw: ImageDraw.ImageDraw, xy: tuple[int, int], text: str, color, size: int = 20) -> int:
    x, y = xy
    f = font(size, True)
    tw = draw.textbbox((0, 0), text, font=f)[2]
    draw.rounded_rectangle((x, y, x + tw + 42, y + size + 23), radius=18, fill=(15, 20, 20, 235), outline=color, width=2)
    draw.text((x + 21, y + 9), text, font=f, fill=WHITE)
    return int(x + tw + 58)


def build_thumbnail(images: list[Image.Image]) -> None:
    canvas = background(images[1], (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")

    title_font = font(132, True)
    draw.text((104, 72), NAME, font=title_font, fill=WHITE, stroke_width=2, stroke_fill=(0, 0, 0, 150))
    title_width = draw.textbbox((0, 0), NAME, font=title_font)[2]
    draw.rounded_rectangle((108 + title_width, 99, 108 + title_width + 114, 124), radius=11, fill=ORANGE)
    draw.text((110, 230), TAGLINE, font=font(42, True), fill=ORANGE)
    draw.text((110, 286), "Aim through the scope, keep sight of everything else", font=font(28), fill=MUTED)

    cx = 1254
    cy = 275
    chip(draw, (cx, cy), "7 DAYS TO DIE V3.4", GREEN, 20)

    # Two proof shots: long range zombie and a bear at close range.
    paste_card(canvas, images[0], (72, 366), (860, 540), ORANGE)
    paste_card(canvas, images[2], (988, 366), (860, 540), ORANGE)

    # Feature chips close the composition at the bottom, centred under the cards.
    chips = [("NO BLACK BORDER", GREEN), ("HUD STAYS VISIBLE", ORANGE), ("2x / 4x-8x / 8x-16x", GOLD)]
    probe = ImageDraw.Draw(canvas, "RGBA")
    widths = [int(probe.textbbox((0, 0), t, font=font(26, True))[2]) + 42 for t, _ in chips]
    fx: int = (1920 - (sum(widths) + 16 * (len(chips) - 1))) // 2
    for idx, (text, color) in enumerate(chips):
        chip(draw, (fx + sum(widths[:idx]) + 16 * idx, 946), text, color, 26)

    canvas.convert("RGB").save(OUT / f"{SLUG}-thumbnail-1920x1080.jpg", quality=94, optimize=True, progressive=True)


def build_header(images: list[Image.Image] | None = None) -> None:
    """Build just the header from gallery 02 when the original shots are unavailable."""
    size = (1300, 372)
    glow = Image.radial_gradient("L").resize((1400, 740)).crop((0, 285, 1300, 657))
    canvas = Image.composite(Image.new("RGBA", size, (8, 11, 12)),
                             Image.new("RGBA", size, (43, 42, 38)), glow)
    draw = ImageDraw.Draw(canvas, "RGBA")
    draw.rectangle((0, 0, 1299, 4), fill=ORANGE)
    bottom = Image.linear_gradient("L").rotate(90).resize((300, 5))
    canvas.paste(ORANGE, (442, 367), bottom)
    draw.rectangle((742, 367, 1299, 371), fill=ORANGE)

    # Keep the entire brand above the Nexus breadcrumbs and page title.
    scale = 3
    block = Image.new("RGBA", (442 * scale, 176 * scale))
    draw = ImageDraw.Draw(block)

    def line(label, x, y, width, height, colour=WHITE):
        face = font(2 * height * scale, True)
        mask = face.getmask(label, mode="L")
        ink = Image.frombytes("L", mask.size, bytes(mask))
        ink = ink.crop(ink.getbbox()).resize((width * scale, height * scale), Image.Resampling.LANCZOS)
        block.paste(colour, (x * scale, y * scale), ink)

    draw.rectangle((32 * scale, 14 * scale, 39 * scale, 172 * scale), fill=ORANGE)
    line(NAME, 60, 19, 278, 58)
    for x in (350, 370, 390):
        draw.polygon([((x + dx) * scale, (19 + dy) * scale)
                      for dx, dy in [(16, 0), (29, 0), (13, 58), (0, 58)]], fill=ORANGE)
    line(TAGLINE, 60, 96, 359, 19, ORANGE)
    draw.rounded_rectangle((60 * scale, 134 * scale, 419 * scale, 170 * scale),
                           radius=11 * scale, fill=(10, 14, 14), outline=ORANGE, width=5)
    line("FULL HUD / VANILLA RETICLE", 81, 144, 317, 16)
    canvas.alpha_composite(block.resize((442, 176), Image.Resampling.LANCZOS))

    if images is None:
        with Image.open(OUT / f"{SLUG}-gallery-02-bear-1920x1080.jpg") as gallery:
            bear = gallery.crop((338, 320, 1582, 1019))
    else:
        bear = images[2]
    # Start just above the health bar, below the compass and game version.
    crop = bear.crop((0, round(bear.height * 0.077), bear.width, bear.height))
    card = contain(crop, (812, 334))
    paste_card(canvas, card, (861 - card.width // 2, 186 - card.height // 2),
               card.size, border=3, shadow=28)

    canvas.convert("RGB").save(OUT / f"{SLUG}-header-1300x372.jpg", quality=94, optimize=True, progressive=True)


def gallery_page(source: Image.Image, title: str, subtitle: str, filename: str,
                 max_card: tuple[int, int] = (1660, 700)) -> None:
    canvas = background(source, (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")
    draw.text((110, 78), title, font=font(72, True), fill=WHITE)
    draw.rectangle((112, 172, 560, 181), fill=ORANGE)
    draw.text((112, 208), subtitle, font=font(30), fill=MUTED)
    card = contain(source.convert("RGBA"), max_card)
    x = (1920 - card.width) // 2
    y = 320 + (max_card[1] - card.height) // 2
    paste_card(canvas, source, (x, y), max_card, ORANGE, border=4, shadow=30)
    canvas.convert("RGB").save(OUT / filename, quality=94, optimize=True, progressive=True)


def build_gallery(images: list[Image.Image]) -> None:
    gallery_page(images[0], "THE ZOOM SITS IN A CIRCLE",
                 "Only the circle is magnified - the rest of the screen keeps the normal view",
                 f"{SLUG}-gallery-01-zombie-1920x1080.jpg")
    gallery_page(images[2], "SCOPES STAY SCOPES",
                 "2x, 4x-8x and 8x-16x with the mouse wheel, original reticle kept",
                 f"{SLUG}-gallery-02-bear-1920x1080.jpg")

    # Third page: the same proof shot with a short legend of what stays on screen.
    source = images[0]
    canvas = background(source, (1920, 1080))
    draw = ImageDraw.Draw(canvas, "RGBA")
    draw.text((110, 78), "WHAT STAYS ON SCREEN", font=font(72, True), fill=WHITE)
    draw.rectangle((112, 172, 560, 181), fill=ORANGE)
    draw.text((112, 208), "Aiming no longer covers your interface", font=font(30), fill=MUTED)

    max_card = (1160, 700)
    card = contain(source.convert("RGBA"), max_card)
    x = 110
    y = 300 + (max_card[1] - card.height) // 2
    paste_card(canvas, source, (x, y), max_card, ORANGE, border=4, shadow=30)

    items = [
        ("Ammo and magazine", "count stays readable while aiming"),
        ("Health, stamina, food, water", "the whole bottom left corner"),
        ("Hotbar", "all ten slots, unchanged"),
        ("Compass", "heading is never hidden"),
        ("Quest tracker", "current objective stays visible"),
    ]
    tx = 1352
    ty = 330
    for head, note in items:
        draw.rectangle((tx, ty + 12, tx + 14, ty + 26), fill=ORANGE)
        draw.text((tx + 38, ty), head, font=font(34, True), fill=WHITE)
        draw.text((tx + 38, ty + 42), note, font=font(27), fill=MUTED)
        ty += 122

    canvas.convert("RGB").save(OUT / f"{SLUG}-gallery-03-hud-1920x1080.jpg", quality=94, optimize=True, progressive=True)


def build_contact_sheet() -> None:
    files = [
        OUT / f"{SLUG}-thumbnail-1920x1080.jpg",
        OUT / f"{SLUG}-header-1300x372.jpg",
        OUT / f"{SLUG}-gallery-01-zombie-1920x1080.jpg",
        OUT / f"{SLUG}-gallery-02-bear-1920x1080.jpg",
        OUT / f"{SLUG}-gallery-03-hud-1920x1080.jpg",
    ]
    thumbs = []
    for path in files:
        img = Image.open(path).convert("RGB")
        thumbs.append((path.name, contain(img, (720, 405))))
    sheet = Image.new("RGB", (1540, 1400), (18, 22, 22))
    draw = ImageDraw.Draw(sheet)
    positions = [(30, 55), (790, 55), (30, 500), (790, 500), (410, 945)]
    for (name, img), (x, y) in zip(thumbs, positions):
        sheet.paste(img, (x, y + 34))
        draw.text((x, y), name, font=font(18, True), fill=(235, 238, 236))
    sheet.save(OUT / f"{SLUG}-nexus-media-preview.jpg", quality=91, optimize=True)


def main() -> None:
    global SOURCES
    SOURCES = resolve_sources()
    images = [Image.open(path).convert("RGBA") for path in SOURCES]
    build_thumbnail(images)
    build_header(images)
    build_gallery(images)
    build_contact_sheet()
    print(f"Created Nexus media in {OUT}")


if __name__ == "__main__":
    main()
