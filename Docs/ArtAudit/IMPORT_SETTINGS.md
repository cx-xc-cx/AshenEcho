# M1 Import Settings

Date: 2026-07-26  
Implementation:
`Assets/AshenEcho/Editor/ArtCompatibilityBuilder.cs`

The builder is idempotent and uses Unity Editor APIs. It mutates only
`Assets/AshenEcho` plus the required screenshot output under `Docs/Images`.
Original delivery files remain outside the Unity project and are not imported
in place.

## Common pixel-texture baseline

| Setting | M1 value |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Pixels Per Unit | 32 |
| Filter Mode | Point |
| Generate Mip Maps | Off |
| Compression | Uncompressed |
| Alpha Is Transparency | On |
| Non-Power-of-Two Scale | None |
| Wrap Mode | Clamp |
| Transform scale | Native 1×; integer 2× only in the explicit comparison group |

The Pixel Perfect Camera uses assets PPU 32, reference resolution 640×360,
upscale render texture, pixel snapping, and no crop/stretch. Captures are
1280×720.

## Character slicing

| Sheet | Cell | Frames | Slice order | Pivot Y |
|---|---:|---:|---|---|
| Player Idle | 120×80 | 10 | left to right | 0.00 |
| Player Run | 120×80 | 10 | left to right | 0.0125, 0, 0, 0.0125, 0.0375, 0.025, 0, 0, 0.0125, 0.0375 |
| Player Attack | 120×80 | 4 | left to right | 0.00 |
| Orc Idle | 100×100 | 6 | left to right | 0.43 |
| Orc Walk | 100×100 | 8 | left to right | 0.43, 0.44, 0.43, 0.43, 0.43, 0.43, 0.42, 0.43 |
| Orc Attack01 | 100×100 | 6 | left to right | 0.43, 0.43, 0.43, 0.38, 0.38, 0.38 |
| Soldier Idle | 100×100 | 6 | left to right | 0.40 |
| Soldier Walk | 100×100 | 8 | left to right | 0.40 |
| Soldier Attack01 | 100×100 | 6 | left to right | 0.40 |
| Blood Monster Idle | 100×100 | 6 | left to right | 0.42–0.43 |
| Blood Monster Walk | 100×100 | 8 | left to right | 0.42–0.44 |
| Blood Monster Attack01 | 100×100 | 8 | left to right | 0.42–0.43 |
| Demon Idle | 100×100 | 6 | left to right | 0.41–0.42 |
| Demon Walk | 100×100 | 8 | left to right | 0.40–0.43 |
| Demon Attack01 | 100×100 | 7 | left to right | 0.40–0.43 |
| NightBorne Idle / Run / Attack / Hurt / Death | 80×80 | 9 / 6 / 12 / 5 / 23 | populated cells in five grid rows | about 0.20; measured Run/Attack offsets |

All character pivots are custom centre-X pivots. The Y values were selected from
alpha-bound foot measurements so animation frames stay on the shared foot line;
they do not rescale or crop away the source mismatch.

Animation clips use 10 fps for Idle/Move and 12 fps for Attack. The audit
controllers expose Idle, Move, and Attack states; the generated UGUI buttons
invoke those states through persistent callbacks.

`NightBorne.png` is a regular 1840×400 grid: 23 columns × 5 rows of
80×80 cells. Only populated cells are sliced. The rows are Idle, Run, Attack,
Hurt, and Death. Its audit controller contains all five states; the common
buttons exercise Idle, Move, and Attack.

## Environment slicing

- `Tiles.png` is 352×384.
- It is sliced as 11 columns × 12 rows.
- Every tile rect is 32×32 with a centre pivot.
- `Background_0.png` and `brush.png` are single sprites with centre pivots.
- The generated scene includes a real `BoxCollider2D`, a cyan unified foot line,
  a wider magenta collider-top guide, and a 0.5-unit height ruler.

## UI atlas slicing

`MediavelFree.png` is an irregular 256×128 atlas. It is not grid-sliced.
Coordinates below are measured from the texture's top-left:

| Sprite | X | Y | Width | Height | Border |
|---|---:|---:|---:|---:|---:|
| UI_HealthBar | 2 | 98 | 61 | 12 | 0 |
| UI_Button | 224 | 34 | 32 | 29 | 6 on all sides |

The scene contains a Canvas, GraphicRaycaster, EventSystem, and
StandaloneInputModule. The three test buttons are therefore interactable with
the project's current legacy-input setting; M1 does not claim a PlayMode input
automation test.

## Validation

`Docs/Tests/EditMode-results-art-update.xml` records 24/24 passing tests for:

- all 20 copied textures using the pixel-safe baseline;
- all sixteen expected character-sheet frame counts;
- all five populated NightBorne row counts;
- generated scene and six Animator Controllers;
- EventSystem, button callbacks, collision guide, and BoxCollider2D.
