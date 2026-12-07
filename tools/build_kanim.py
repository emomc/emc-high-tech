"""Pack the module sprites as ONI KAnim assets. Run with Python and Pillow."""

import math
import struct
from pathlib import Path

from PIL import Image, ImageDraw, ImageOps


ROOT = Path(__file__).resolve().parents[1]
ATLAS_SIZE = 256
METER_WIDTH = 36
METER_HEIGHT = 9
METER_STEPS = 8
STATES = ("idle", "off", "on", "working_pre", "working_loop", "working_pst", "broken")


def pack(fmt, *values):
    return struct.pack("<" + fmt, *values)


def string(text):
    encoded = text.encode("utf-8")
    return pack("i", len(encoded)) + encoded


def symbol_hash(text):
    value = 0
    for character in text.lower():
        value = (value * 65599 + ord(character)) & 0xFFFFFFFF
    return value


def hash_table(names):
    return pack("i", len(names)) + b"".join(
        pack("I", symbol_hash(name)) + string(name) for name in names
    )


def build_data(name, symbols, atlas_size):
    data = bytearray(b"BILD")
    data += pack("3i", 10, len(symbols), sum(len(frames) for frames in symbols.values()))
    data += string(name)
    for symbol, frames in symbols.items():
        data += pack("5I", symbol_hash(symbol), symbol_hash(symbol), 0, 0, len(frames))
        for index, (x, y, width, height, center_y) in enumerate(frames):
            data += pack("3i4f", index, 1, 0, 0, center_y, width * 2, height * 2)
            data += pack("4f", x / atlas_size, y / atlas_size,
                         (x + width) / atlas_size, (y + height) / atlas_size)
    data += hash_table(symbols)
    return data


def anim_data(name, clips):
    all_frames = [frame for clip in clips.values() for frame in clip]
    data = bytearray(b"ANIM")
    data += pack("4i", 5, sum(len(elements) for _, elements in all_frames), len(all_frames), len(clips))
    for clip, frames in clips.items():
        data += string(clip) + pack("Ifi", symbol_hash(name), 12, len(frames))
        for bounds, elements in frames:
            data += pack("4fi", *bounds, len(elements))
            for order, (symbol, sprite_frame, y) in enumerate(elements):
                key = symbol_hash(symbol)
                data += pack("IiII", key, sprite_frame, key, 0)
                data += pack("4f", 1, 1, 1, 1)  # Alpha and RGB multipliers.
                data += pack("7f", 1, 0, 0, 1, 0, y, order)  # Affine transform and draw order.
    names = dict.fromkeys((name, *clips))
    names.update(dict.fromkeys(symbol for _, elements in all_frames for symbol, _, _ in elements))
    data += pack("i", max(len(elements) for _, elements in all_frames))
    data += hash_table(names)
    return data


def add_meter(atlas, symbols, clips, body_height, *, width=METER_WIDTH, top=198,
              height_from_floor=0.065, colors=("#25201a", "#8f764f", "#a2b673", "#414831")):
    # Battery's MeterController tracks meter_target and samples the meter clip.
    symbols["meter_target"] = [(atlas.width - 2, atlas.height - 2, 1, 1, 0)]
    symbols["meter_frame"] = symbols["meter_target"]
    symbols["meter_ol"] = symbols["meter_target"]
    symbols["meter_fill"] = []
    meter_frames = []
    draw = ImageDraw.Draw(atlas)
    background, border, lit, unlit = colors
    bar_width = (width - 4) // METER_STEPS
    for step in range(METER_STEPS + 1):
        x = 2 + (width + 3) * (step % 4)
        y = top + (METER_HEIGHT + 3) * (step // 4)
        draw.rounded_rectangle((x, y, x + width - 1, y + METER_HEIGHT - 1),
                               radius=3, fill=background, outline=border)
        for bar in range(METER_STEPS):
            left = x + 2 + bar * bar_width
            color = lit if bar < step else unlit
            draw.rectangle((left, y + 3, left + bar_width - 2, y + 5), fill=color)
        symbols["meter_fill"].append((x, y, width, METER_HEIGHT, 0))
        bounds = (0, 0, width * 2, METER_HEIGHT * 2)
        meter_frames.append((bounds, [("meter_fill", step, 0)]))
    clips["meter"] = meter_frames

    for state in STATES:
        for _, elements in clips[state]:
            elements.append(("meter_target", 0, -body_height * height_from_floor * 2))


def load_sprite(filename, size):
    sprite = Image.open(ROOT / "art" / filename).convert("RGBA")
    visible_bounds = sprite.getchannel("A").point(lambda a: 255 if a >= 8 else 0).getbbox()
    if visible_bounds is None:
        raise ValueError(f"{filename} has no visible pixels")
    return ImageOps.contain(sprite.crop(visible_bounds), size, Image.Resampling.LANCZOS)


def make_body(name, sprite, atlas_size):
    width, height = sprite.size
    atlas = Image.new("RGBA", (atlas_size, atlas_size))
    atlas.paste(sprite, (2, 2))
    body = name + "_body"
    sprite_frame = [(2, 2, width, height, -height)]
    symbols = {body: sprite_frame, "ui": sprite_frame, "place": sprite_frame}
    bounds = (0, -height, width * 2, height * 2)
    clips = {state: [(bounds, [(body, 0, 0)])] for state in ("ui", "place", *STATES)}
    return atlas, symbols, clips


def save_kanim(name, atlas, symbols, clips):
    folder = ROOT / "anim" / "assets" / name
    folder.mkdir(parents=True, exist_ok=True)
    atlas.save(folder / f"{name}_0.png", optimize=True)
    (folder / f"{name}_build.bytes").write_bytes(build_data(name, symbols, atlas.width))
    (folder / f"{name}_anim.bytes").write_bytes(anim_data(name, clips))


def export_module(module, has_meter):
    name = f"emc_hv_{module}"
    sprite = load_sprite(f"{module}-reference-v1.png", (94, 190))
    atlas, symbols, clips = make_body(name, sprite, ATLAS_SIZE)
    if has_meter:
        add_meter(atlas, symbols, clips, sprite.height)
    save_kanim(name, atlas, symbols, clips)


def flow_frame(sprite, position):
    frame = sprite.copy()
    source = sprite.load()
    target = frame.load()
    # Apply the motion only inside the blue glass of the generated cabinet.
    left, right = round(sprite.width * 0.14), round(sprite.width * 0.85)
    top, bottom = round(sprite.height * 0.375), round(sprite.height * 0.69)
    for x in range(left, right):
        u = (x - left) / (right - left)
        wave = math.sin(math.tau * (u - position))
        horizontal_fade = math.sin(math.pi * u)
        for y in range(top, bottom):
            red, green, blue, alpha = source[x, y]
            glass = min(1, max(0, (blue - red - 22) / 58))
            if glass == 0:
                continue
            v = (y - top) / (bottom - top)
            fade = glass * horizontal_fade * math.sin(math.pi * v)
            sample_y = y + 5.0 * wave * fade
            lower_y = math.floor(sample_y)
            blend = sample_y - lower_y
            low, high = source[x, lower_y], source[x, lower_y + 1]
            gleam = max(0, math.cos(math.tau * (u - position + 0.18 * v))) ** 3
            gleam *= 0.38 * fade
            channels = [
                round((low[i] * (1 - blend) + high[i] * blend) * (1 - gleam) + light * gleam)
                for i, light in enumerate((105, 215, 255))
            ]
            target[x, y] = (*channels, alpha)
    return frame


def export_cabinet():
    name = "emc_hv_cabinet"
    sprite = load_sprite("cabinet.png", (188, 188))
    atlas, symbols, clips = make_body(name, sprite, 1024)
    width, height = sprite.size
    flowing_symbol = name + "_flow"
    symbols[flowing_symbol] = []
    clips["working_loop"] = []
    bounds = (0, -height, 2 * width, 2 * height)
    frame_count = 20
    for frame_no in range(frame_count):
        tile = frame_no + 1
        x, y = 2 + (tile % 5) * 192, 2 + (tile // 5) * 192
        atlas.paste(flow_frame(sprite, frame_no / frame_count), (x, y))
        symbols[flowing_symbol].append((x, y, width, height, -height))
        clips["working_loop"].append((bounds, [(flowing_symbol, frame_no, 0)]))

    add_meter(atlas, symbols, clips, height, width=58, top=970, height_from_floor=0.105,
              colors=("#16253d", "#516b89", "#6de5ff", "#2c4566"))
    save_kanim(name, atlas, symbols, clips)


if __name__ == "__main__":
    export_module("transformer", has_meter=False)
    export_module("storage", has_meter=True)
    export_cabinet()
