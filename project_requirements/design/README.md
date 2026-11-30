# Headless Workflow Engine — UI design kit

For people: this kit defines the look and behaviour of the Blazor (Radzen) frontend.
For the coding agent: start at `CLAUDE.md`.

## Contents
| Path | What it is |
| --- | --- |
| `CLAUDE.md` | Entry point for the agent: rules and which doc to read when |
| `docs/design/01`–`16` | One rule set per file (principles, colours, type, layout, buttons, icons, components, responsive, each screen, Blazor implementation, accessibility/RTL, review checklist) |
| `reference/theme-tokens.css` | Design tokens + Radzen variable mapping, ready for `wwwroot/css` |
| `reference/screenshots/desktop` | 1440 px screenshots of every screen and state |
| `reference/screenshots/mobile` | 390 px screenshots of every screen and state |
| `reference/prototype` | Clickable HTML prototype. Open `index.html`; resize below 768 px for mobile |

## Screens covered
Sign-in · Company registration (4 steps) · Shell and dashboard (expanded, collapsed, mobile
drawer) · Modules (list, create dialog, delete confirm) · Triggers (list, create drawer) ·
Entities (field builder, create dialog) · Embed mode (`?embed=true`).

## Prototype interactions
Wizard Continue/Back with validation · brand colour swatches re-theme the page · EN/عربي
toggles RTL · sidebar collapse (remembered) and mobile drawer · dialogs, drawers, toasts ·
add/remove entity fields · `?embed=true` hides the shell.

Names and sample data (FlowEngine, Ministry of Finance, users) are placeholders.
