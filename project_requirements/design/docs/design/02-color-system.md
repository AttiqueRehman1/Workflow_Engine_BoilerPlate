# 02 — Colour system

Responsibility: the only colours allowed in the application and where each one is used.
Tokens live in `reference/theme-tokens.css`. Always reference the CSS variable, never the hex.

## Brand (per company — overridable)
| Token | Default | Use |
| --- | --- | --- |
| `--brand` | `#2F5BEA` | Primary buttons, active nav marker, links, selected states, focus ring base |
| `--brand-hover` | `#2447C0` | Hover/pressed state of brand elements |
| `--brand-soft` | `#EAF0FE` | Selected row/chip/card background, icon tiles |
| `--brand-text` | `#1E3FA8` | Text on `--brand-soft` |

The company's colour from registration step 3 replaces `--brand`. Derive the other three
from it (doc 14). If the chosen colour has contrast below 4.5:1 against white, fall back to
the default brand and show a warning in Company settings.

Brand presets offered at registration: `#2F5BEA` blue, `#0E7C66` teal, `#6D28D9` violet,
`#B45309` amber, `#9F1239` maroon, `#1F2937` graphite.

## Navigation (fixed)
| Token | Value | Use |
| --- | --- | --- |
| `--nav-bg` | `#0F1B3D` | Sidebar and auth brand panel background |
| `--nav-text` | `#C3CCE3` | Sidebar item text and icons |
| `--nav-text-muted` | `#7D89A8` | Sidebar group titles, secondary text |
| `--nav-active-bg` | `rgba(255,255,255,.08)` | Active sidebar item background |

## Neutrals (fixed)
| Token | Value | Use |
| --- | --- | --- |
| `--bg` | `#F5F7FB` | Page background behind cards |
| `--surface` | `#FFFFFF` | Cards, dialogs, top bar, inputs |
| `--surface-2` | `#F9FAFC` | Table header, dialog footer, input prefix, upload box |
| `--border` | `#E3E8F0` | Card borders, dividers, table row lines |
| `--border-strong` | `#CBD3E1` | Input borders, secondary button borders |
| `--text` | `#1B2333` | Headings, body text, values |
| `--text-2` | `#5B6478` | Descriptions, labels in tables, secondary text |
| `--text-muted` | `#8A93A6` | Placeholders, hints, timestamps, meta |

## Semantic status colours (fixed — never re-branded)
| Meaning | Solid | Soft background | Text on soft |
| --- | --- | --- | --- |
| Success / active / approved / completed | `--success` `#16A34A` | `--success-soft` `#E7F6EC` | `--success-text` `#11712F` |
| Warning / at risk / send back / sandbox | `--warning` `#D97706` | `--warning-soft` `#FDF3E2` | `--warning-text` `#92500A` |
| Danger / rejected / breached / delete / error | `--danger` `#DC2626` | `--danger-soft` `#FDECEC` | `--danger-text` `#A11B1B` |
| Info / in progress / informational | `--info` `#0284C7` | `--info-soft` `#E3F3FB` | `--info-text` `#075985` |
| Secondary category (scheduled, duplicate) | `--purple` `#7C3AED` | `--purple-soft` `#F1EAFE` | `--purple-text` `#5B21B6` |

## Status → badge mapping (use everywhere)
| Status value | Badge |
| --- | --- |
| Active, Completed, Approved, Published | success |
| At risk, Waiting, Sent back, Sandbox | warning |
| Inactive, Rejected, SLA breached, Failed | danger |
| In progress, Running, Pending | info |
| Draft, Archived, Not linked | neutral (grey) |

## Rules
1. Text on a soft background uses the matching `-text` token, never `--text`.
2. Text on a solid colour (brand, success, danger, warning) is white.
3. Use soft backgrounds for badges, icon tiles and selected states; solid colours only for
   buttons, toggles, progress fills and small dots.
4. Never use status colours for decoration (e.g. a green card just because it looks nice).
5. Icon tiles in tables/cards: soft background + solid icon colour of the same family.
6. Charts: series 1 `--brand`, then `--info`, `--purple`, `--success`, `--warning`.
   Use `--danger` only for a series that means failure or breach.

## Radzen theme mapping
Load the Radzen theme first (`material-base.css` or `standard-base.css`), then
`theme-tokens.css`, which sets the Radzen variables from the tokens:

| Radzen variable | Token |
| --- | --- |
| `--rz-primary` | `--brand` |
| `--rz-primary-dark`, `--rz-primary-darker` | `--brand-hover` |
| `--rz-primary-light`, `--rz-primary-lighter` | `--brand-soft` |
| `--rz-success` / `--rz-warning` / `--rz-danger` / `--rz-info` | semantic solids |
| `--rz-base-background-color` | `--bg` |
| `--rz-text-color` | `--text` |
| `--rz-text-secondary-color` | `--text-2` |
| `--rz-border-radius` | `--r` |
| `--rz-text-font-family` | Inter stack |

Variable names can differ slightly between Radzen versions. Check the installed theme's
CSS and adjust the mapping block in `theme-tokens.css`; do not change token values.
