# 08 — Responsive web and mobile

Responsibility: how every screen adapts from 1440 px desktop down to a 390 px phone.
Reference: `reference/screenshots/mobile/*.png` and resizing `reference/prototype/*.html`.

## Breakpoints
| Name | Width | Shell |
| --- | --- | --- |
| Desktop | ≥ 1200 px | Sidebar expanded (248 px); user can collapse to 72 px |
| Tablet | 768–1199 px | Sidebar collapsed to icons (72 px) with tooltips; user name hidden in top bar |
| Mobile | < 768 px | Sidebar hidden; opens as a 280 px drawer from the hamburger with a dark backdrop |

Use CSS media queries in `wwwroot/css/app.css` for layout. Use `RadzenMediaQuery`
(or a small JS-interop breakpoint service) only when the C# side must render differently
(e.g. grid vs card list). Do not detect device type from the user agent.

## Shell behaviour
| Element | Desktop | Tablet | Mobile |
| --- | --- | --- | --- |
| Sidebar | Expanded / collapsible | Icons only | Drawer, closes on navigation or backdrop tap |
| Company switcher | Logo + name | Logo + name | Logo initials only |
| Global search | Input in top bar | Input | Search icon → full-screen search |
| Sandbox badge | Visible | Visible | Hidden (shown in profile menu) |
| User | Avatar + name + role | Avatar | Avatar |
| Page padding | 24 px | 24 px | 16 px (+ 88 px bottom for the FAB) |

## Component behaviour
| Component | Mobile (< 768 px) |
| --- | --- |
| Page header actions | Secondary actions move into a `more_vert` menu; the create action becomes a FAB |
| Data grid | Becomes stacked cards: main cell full width on top, other columns as label/value pairs in 2 columns, row actions in a row at the bottom separated by a dashed line. Hide low-value columns (e.g. "Last updated") |
| Toolbar | Search and filters stack full-width; "More filters" opens a bottom sheet |
| Chips (module filter) | Single row, horizontal scroll |
| Forms | 1 column; field order unchanged |
| Dialogs | Bottom sheet: full width, max 92 vh, 16 px top radius, buttons equal width |
| Side drawers | Same bottom sheet as dialogs |
| KPI row | 2 × 2 grid, icon above the value |
| Dashboard 2:1 grid | Single column; checklist steps stack vertically |
| Master–detail (Entities) | List becomes a horizontal scroll strip above the detail card |
| Tabs | Horizontal scroll, never wrap labels |
| Wizard stepper | Numbers only; label shown for the current step |
| Registration summary card | Hidden |
| Sign-in | Brand panel hidden; logo shown above the form |
| Toast | Full width, above the FAB |
| Workflow designer (future) | Read-only diagram with "Edit on a larger screen" notice |

## Rules
1. Build mobile layouts with CSS first; keep one Razor markup tree for all sizes.
   Exception: data grids may render a card list component on mobile.
2. Never cause horizontal page scroll. Grids and code blocks scroll inside their card.
   Use `minmax(0, 1fr)` for grid columns that contain wide content.
3. Touch targets ≥ 44 px on mobile. Icon buttons keep a 34 px visual inside a 44 px hit area.
4. Inputs are at least 16 px font on iOS-sensitive fields if zoom becomes an issue.
5. Test every page at 390, 768, 1280 and 1440 px before finishing (doc 16).
6. Respect `prefers-reduced-motion`: no sliding animations when set.
7. Embed mode (`?embed=true`) uses the same breakpoints but no shell (doc 14).
