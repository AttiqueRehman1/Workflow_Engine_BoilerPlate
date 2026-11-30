# 04 — Layout and page symmetry

Responsibility: the app shell and the ONE page template every authenticated page follows.
Reference: `reference/screenshots/desktop/06-dashboard.png`, `08-modules-list.png`.

## App shell (MainLayout)
```
┌──────────┬──────────────────────────────────────────────────────────┐
│ Brand    │ ☰  [Company ▾]  [Search… Ctrl K]   Sandbox  文A ? 🔔  ZA ▾ │  top bar 60px
│──────────┼──────────────────────────────────────────────────────────│
│ Sidebar  │  Content area (padding 24px, max-width 1320px, centred)  │
│ 248px    │                                                          │
│ navy     │                                                          │
└──────────┴──────────────────────────────────────────────────────────┘
```
Radzen: `RadzenLayout` > `RadzenHeader` + `RadzenSidebar` + `RadzenBody`. Sidebar content is
`NavMenu.razor` using `RadzenPanelMenu`. Details in doc 10.

## Page template (mandatory for every authenticated page)
```
Breadcrumb:  🏠 Dashboard › Design › Modules
┌─────────────────────────────────────────────┬────────────────────────┐
│ H1 Page title                               │ [Secondary] [Primary]  │  page header
│ One-line description of the concept         │                        │
└─────────────────────────────────────────────┴────────────────────────┘
                         ↕ 20px
┌──────────────────────────────────────────────────────────────────────┐
│ Toolbar: [Search] [Filter] [Filter]          ··· [More filters] [⟳] │  card
│──────────────────────────────────────────────────────────────────────│
│ Data grid / form / content                                           │
│──────────────────────────────────────────────────────────────────────│
│ Footer: "Showing 1–5 of 12"                          [‹] [1] [2] [›] │
└──────────────────────────────────────────────────────────────────────┘
```

Create a reusable component `PageHeader.razor` and use it on every page:
```razor
<PageHeader Title="Modules"
            Description="A module is a business area that owns its triggers, entities and workflows."
            Breadcrumbs="@(new[] { ("Dashboard", "/"), ("Design", null), ("Modules", null) })">
    <Actions>
        <RadzenButton Text="Export" Icon="download" ButtonStyle="ButtonStyle.Base" Variant="Variant.Outlined" />
        <RadzenButton Text="New module" Icon="add" ButtonStyle="ButtonStyle.Primary" Click="@OpenCreate" />
    </Actions>
</PageHeader>
```

## Symmetry rules
1. Breadcrumb, title, description and actions are always in the same place and size.
2. Page actions are right-aligned in the header. Order left→right: secondary actions, then the
   single primary action last (rightmost; leftmost in RTL).
3. The primary "create" action of a list page always reads "New <thing>" with the `add` icon.
4. Filters and search live in the card toolbar, never in the page header.
5. Search is always the first toolbar item (280 px desktop, full width mobile).
6. Refresh is always the last toolbar item (icon button `refresh`).
7. Row actions are always the last column, right-aligned, icon buttons only, in this order:
   view → edit → (page-specific, e.g. test, duplicate) → delete. Delete is always last.
8. Card footer: record count on the left, pagination on the right.
9. Dialog structure is always: header (title + one-line description + close ×) / body /
   footer (Cancel left of primary, both right-aligned). Footer background `--surface-2`.
10. Forms use a 2-column grid on desktop (full-width fields span 2), 1 column on mobile.
    Required fields have a red `*`. Hints sit under the input in 12 px `--text-muted`.
11. Sections inside long forms use an overline title ("BASICS", "HOW IS IT FIRED?").
12. Spacing between page sections is always 20 px; never stack cards without a gap.

## Page types
| Type | Layout | Used by |
| --- | --- | --- |
| List | Page header + one card (toolbar, grid, footer) | Modules, Triggers, Users, Roles, API keys |
| Master–detail | Page header + 300 px list card + detail card | Entities, Roles (permissions) |
| Dashboard | Page header + checklist + KPI row + 2:1 grid | Dashboard, SLA monitor |
| Wizard | AuthLayout, stepper, form card + summary card | Registration, future import flows |
| Canvas | Page header + full-height three-pane designer | Workflow designer (future) |
| Settings | Page header + left tab list + form cards | Company profile, Embed settings |

## Auth pages (AuthLayout)
No sidebar or top bar. Sign-in: 50/50 split (navy brand panel left, form right, form max
width 400 px). Registration: white top bar with logo and language toggle, content
max-width 1120 px, stepper, form card left, summary card (320 px) right. See doc 09.
