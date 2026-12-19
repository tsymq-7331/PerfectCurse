from pathlib import Path

from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
GENERATED = Path.home() / ".codex" / "generated_images" / "019ffb1f-da99-7720-9e00-eb356cdf8e81"
ASSETS = {
    "theft": "exec-2f3a9c1c-5bdb-42ef-accc-e852a99762ce.png",
    "parasite": "exec-527f73b5-9a9a-4ecf-8d48-33d3c6d6df57.png",
    "burningalive": "exec-4f96f9c0-8809-4c85-9d90-a8c019cb9a79.png",
    "betrayal": "exec-65188dab-7275-4c77-8edd-44406c9587a4.png",
    "blank": "exec-f0d3566d-29ea-4f03-b1cd-a4ee8910e23a.png",
    "indoctrination": "exec-e25be354-effd-4a67-bb49-da57c332ddbf.png",
    "assimilation": "exec-cb718b63-4646-4d60-ab60-7e930b330964.png",
    "weightlessness": "exec-fb947f1b-50e2-410f-9cae-354345dc8d68.png",
    "dissociation": "exec-d3988219-19f9-4dec-b76f-db3c73b20a28.png",
    "brutality": "exec-b9ff9652-64c5-4aea-a17f-02a3df73b800.png",
    "lust": "exec-63d63acf-031f-45e4-a6ed-27bb91e74123.png",
    "prejudice": "exec-3085cca6-a8c1-48ec-ad56-9b5b0e340712.png",
    "amnesia": "exec-8caab703-b57e-4c44-8863-807de4b91915.png",
    "gluttony": "exec-52d7211f-4d63-4429-8eff-fb3ae3503a82.png",
    "selfabasement": "exec-69f88ef8-cfb6-4e15-89b8-29253340b600.png",
    "selfdestruction": "exec-b227a940-35a3-4f04-b23e-f716bc03a7b3.png",
    "maliciousinfusion": "exec-25522008-0abf-4653-964f-c57d6564c553.png",
}

POWER_ASSETS = {
    "assimilationpower": "exec-b3886923-997f-4c9d-977e-d56b90279d6f.png",
    "betrayalpower": "exec-a3d35ff2-7a28-4bde-829c-1f9febeb4f6f.png",
}

small_dir = ROOT / "PerfectCurse" / "images" / "card_portraits"
big_dir = small_dir / "big"
small_dir.mkdir(parents=True, exist_ok=True)
big_dir.mkdir(parents=True, exist_ok=True)

for name, filename in ASSETS.items():
    source_group = "character_cards" if name == "maliciousinfusion" else "curses"
    source_dir = ROOT / "art_source" / source_group
    source_dir.mkdir(parents=True, exist_ok=True)
    source = Image.open(GENERATED / filename).convert("RGB")
    source.save(source_dir / f"{name}.png")

    target_ratio = 1000 / 760
    source_ratio = source.width / source.height
    if source_ratio > target_ratio:
        crop_width = round(source.height * target_ratio)
        left = (source.width - crop_width) // 2
        crop = (left, 0, left + crop_width, source.height)
    else:
        crop_height = round(source.width / target_ratio)
        top = (source.height - crop_height) // 2
        crop = (0, top, source.width, top + crop_height)

    portrait = source.crop(crop)
    portrait.resize((1000, 760), Image.Resampling.LANCZOS).save(big_dir / f"{name}.png")
    portrait.resize((250, 190), Image.Resampling.LANCZOS).save(small_dir / f"{name}.png")
    print(name, source.size, crop)

power_source_dir = ROOT / "art_source" / "powers"
power_dir = ROOT / "PerfectCurse" / "images" / "powers"
power_big_dir = power_dir / "big"
power_source_dir.mkdir(parents=True, exist_ok=True)
power_dir.mkdir(parents=True, exist_ok=True)
power_big_dir.mkdir(parents=True, exist_ok=True)

for name, filename in POWER_ASSETS.items():
    source = Image.open(GENERATED / filename).convert("RGBA")
    source.save(power_source_dir / f"{name}.png")

    small_thumb = source.copy()
    small_thumb.thumbnail((60, 60), Image.Resampling.LANCZOS)
    icon = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    icon.alpha_composite(small_thumb, ((64 - small_thumb.width) // 2, (64 - small_thumb.height) // 2))
    icon.save(power_dir / f"{name}.png")

    big_thumb = source.copy()
    big_thumb.thumbnail((240, 240), Image.Resampling.LANCZOS)
    big_icon = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    big_icon.alpha_composite(big_thumb, ((256 - big_thumb.width) // 2, (256 - big_thumb.height) // 2))
    big_icon.save(power_big_dir / f"{name}.png")
    print(name, small_thumb.size, big_thumb.size)
