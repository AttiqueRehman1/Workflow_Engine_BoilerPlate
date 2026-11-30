# 03 — Typography, spacing and shape

Responsibility: text sizes, spacing scale, corner radius, shadows and control sizes.

## Font
- Family: `Inter, system-ui, -apple-system, "Segoe UI", sans-serif`.
- Arabic: browsers fall back to the system Arabic font. If the client requires a specific
  Arabic font (e.g. "Noto Kufi Arabic"), add it as the second family. Do not swap Inter.
- Monospace (codes, keys, JSON): `ui-monospace, "Cascadia Code", Consolas, monospace`.
- Weights: 400 regular, 500 medium (labels, buttons, nav), 600 semibold (headings, key values).
  Never 700+.

## Type scale
| Role | Size / line height | Weight | Where |
| --- | --- | --- | --- |
| Page title (h1) | 22 / 30 px (mobile 20 / 28) | 600 | Page header title |
| Auth title | 26 / 34 px | 600 | Sign-in, registration headline |
| Section title (h2) | 18 / 26 px | 600 | Card titles that lead a page section, dialog titles |
| Card title (h3) | 15 / 22 px | 600 | Card headers |
| Body | 14 / 21 px | 400 | Default text, table cells, inputs |
| Small | 13 / 19 px | 400–500 | Descriptions, labels, buttons-sm, breadcrumbs |
| Caption | 12 / 16 px | 400–500 | Hints, badges, timestamps, table headers |
| Overline | 11 px, uppercase, +0.06em | 600 | Sidebar group titles, form section titles |
| KPI value | 24 / 32 px (mobile 20 / 26) | 600 | Dashboard numbers |

Rules:
- Sentence case for all titles, buttons, labels and menu items ("New module", not "New Module").
  Uppercase only for overlines.
- Minimum text size 12 px (11 px only for overlines and count pills).
- Table header text: 12 px, 600, `--text-2`, on `--surface-2`.

## Spacing scale (4 px grid)
`--s1` 4 · `--s2` 8 · `--s3` 12 · `--s4` 16 · `--s5` 20 · `--s6` 24 · `--s8` 32

| Space | Value |
| --- | --- |
| Page padding (desktop / mobile) | 24 / 16 px |
| Gap between page sections | 20 px |
| Card header / body padding | 16×20 / 20 px |
| Form field gap (grid) | 16 px |
| Label to input | 6 px |
| Button icon to text | 6 px |
| Buttons side by side | 8 px |
| Table cell padding | 12×16 px |
| Sidebar item height / padding | 38 px / 12 px |

Never use values outside the scale (no 10, 14, 18 px gaps).

## Shape
| Token | Value | Use |
| --- | --- | --- |
| `--r-sm` | 6 px | Pagination buttons, small tags |
| `--r` | 8 px | Buttons, inputs, selects, menu items, icon buttons, upload box |
| `--r-lg` | 12 px | Cards, dialogs |
| pill | 999 px | Badges, chips, count pills, toggles |
| Bottom sheet (mobile dialogs) | 16 px top corners | Dialogs on < 768 px |

## Elevation
| Token | Use |
| --- | --- |
| `--shadow-1` | Cards (always together with a 1 px `--border`) |
| `--shadow-2` | Dialogs, drawers, toasts, mobile FAB, open mobile sidebar |

No other shadows. No gradients. No blur effects.

## Control sizes
| Control | Height |
| --- | --- |
| Input, select, button (default) | 38 px |
| Small button, chip, pagination | 32 px |
| Icon button (table actions, top bar) | 34 × 34 px |
| Inputs inside table rows | 34 px |
| Top bar | 60 px (mobile 56 px) |
| Sidebar width (expanded / collapsed / mobile drawer) | 248 / 72 / 280 px |
| Mobile FAB | 56 × 56 px, radius 16 px |
| Touch target minimum on mobile | 44 × 44 px (pad the hit area if the visual is smaller) |
