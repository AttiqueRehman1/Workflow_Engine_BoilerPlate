# UI design rules — Headless Workflow Engine (Blazor)

## Purpose
This folder is the single source of truth for how every screen of the Headless Workflow
Engine looks and behaves. Follow it for every page, component and layout you build.
If a request conflicts with these rules, follow the request and flag the conflict in your reply.

## Stack (fixed)
- Blazor (.NET), Radzen Blazor for shell, forms, grids, dialogs, menus and icons.
- Syncfusion only where it is clearly stronger (e.g. `SfDiagramComponent` for the workflow designer).
- Icons: Material Symbols Rounded via `RadzenIcon` / the `Icon` parameter. No other icon set.
- Font: Inter, falling back to system UI fonts.

## Read order
Read only the docs the task needs. Each doc has one responsibility.

| When you are… | Read |
| --- | --- |
| Starting any UI work | `docs/design/01-design-principles.md` |
| Choosing any colour | `docs/design/02-color-system.md` |
| Setting text size, spacing, radius | `docs/design/03-typography-spacing-shape.md` |
| Building a page or layout | `docs/design/04-layout-and-page-symmetry.md` |
| Adding any button | `docs/design/05-action-buttons.md` |
| Adding any icon | `docs/design/06-icons.md` |
| Picking a Radzen / Syncfusion component, or building states | `docs/design/07-components.md` |
| Making anything responsive | `docs/design/08-responsive-web-mobile.md` |
| Sign-in or registration | `docs/design/09-screen-auth.md` |
| Shell, navigation, dashboard | `docs/design/10-screen-shell-dashboard.md` |
| Modules screens | `docs/design/11-screen-modules.md` |
| Triggers screens | `docs/design/12-screen-triggers.md` |
| Entities screens | `docs/design/13-screen-entities.md` |
| Layouts, theming, embed mode in code | `docs/design/14-blazor-implementation.md` |
| Accessibility, Arabic RTL, UI wording | `docs/design/15-accessibility-rtl-content.md` |
| Before you say a UI task is done | `docs/design/16-design-review-checklist.md` |

## Visual references
- `reference/screenshots/desktop/*.png` (1440 px) and `reference/screenshots/mobile/*.png` (390 px):
  the target look. Match spacing, hierarchy and colour, not pixel-perfect.
- `reference/prototype/*.html`: clickable HTML prototype. Open `index.html` in a browser.
  Read its markup to see structure and states. Do NOT copy its HTML into Blazor; rebuild with Radzen.
- `reference/theme-tokens.css`: the design tokens. Copy it to `wwwroot/css/theme-tokens.css`
  and load it after the Radzen theme stylesheet.

## Non-negotiable rules
1. Every authenticated page uses `MainLayout` and the page template in doc 04. Same header,
   same breadcrumb, same action placement, same card structure on every page.
2. Colours come only from tokens in `theme-tokens.css`. Never hard-code a hex value in a
   `.razor` file or a component stylesheet.
3. Button colour is decided by the action's meaning (doc 05), never by taste.
4. Every action icon comes from the icon map (doc 06). Same action = same icon everywhere.
5. At most one primary (filled brand) button per view region (page header, dialog footer, card footer).
6. Every page works at 390 px, 768 px, 1280 px and 1440 px widths (doc 08).
7. Every data view has loading, empty, error and populated states (doc 07).
8. Every destructive action asks for confirmation in a dialog (doc 05).
9. All UI text supports English and Arabic; layouts must mirror in RTL (doc 15).
10. Brand colour is per company and may change. Status colours (success, warning,
    danger, info) never change.

## Do not
- Do not mix Radzen and Syncfusion components in the same shell, form or grid.
- Do not add new colours, fonts, shadows or icon sets.
- Do not create one-off page layouts. Extend the template in doc 04 instead.
- Do not use red for anything that is not destructive, rejected, breached or an error.
- Do not put business logic in layout components.
