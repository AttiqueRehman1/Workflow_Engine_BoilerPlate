# 14 — Blazor implementation rules

Responsibility: how to implement layouts, library choice, per-company theming and embed
mode in Blazor. Adapt names to the project's existing structure; keep the behaviour.

## Rule 1 — Two layouts
- `AuthLayout.razor`: no sidebar, no top bar. Used by sign-in, registration, forgot/reset
  password and email verification.
- `MainLayout.razor`: full shell (top bar, sidebar, content). Used by every other page.
- Pages require sign-in by default; auth pages opt out:
```razor
@* Pages/_Imports.razor *@
@attribute [Authorize]

@* Pages/Auth/SignIn.razor *@
@page "/signin"
@layout AuthLayout
@attribute [AllowAnonymous]
```

## Rule 2 — One library for the shell
- Use Radzen for layout, forms, grids, menus, dialogs, notifications and icons.
- Do not mix Radzen and Syncfusion styling in the same layout, form or grid.
- Use Syncfusion only where it is clearly stronger — `SfDiagramComponent` for the workflow
  designer, `SfGrid` only for very large data pages — and only on their own page or panel.
- When Syncfusion is used, set its accent colours from the same tokens (`var(--brand)`) in
  a scoped stylesheet so it matches.

## Rule 3 — Theme from company settings
- Store per company (from registration step 3, editable in Company profile):
  `LogoUrl`, `BrandColor` (hex). Load them once per session into a scoped `TenantTheme` service.
- Derive the other brand tokens in C# (`BrandHover` = 15 % darker, `BrandSoft` = 90 % mixed
  with white, `BrandText` = 35 % darker). If contrast of `BrandColor` on white < 4.5:1,
  use the default `#2F5BEA`.
- Apply in `MainLayout` (and the embed widgets) through CSS variables:
```razor
@inject TenantTheme Theme
<HeadContent>
    <style>
        :root {
            --brand: @Theme.Brand; --brand-hover: @Theme.BrandHover;
            --brand-soft: @Theme.BrandSoft; --brand-text: @Theme.BrandText;
            --rz-primary: @Theme.Brand; --rz-primary-dark: @Theme.BrandHover;
            --rz-primary-light: @Theme.BrandSoft; --rz-primary-lighter: @Theme.BrandSoft;
        }
    </style>
</HeadContent>
```
- Validate the hex server-side (`^#[0-9A-Fa-f]{6}$`) before rendering it into CSS.
- Logo shows in the sidebar brand tile (fallback: `account_tree` icon on brand colour).
- Status colours are never overridden by company settings.

## Rule 4 — Collapsed sidebar and embed mode
- Remember the sidebar's collapsed state per user: save it to the user's preferences
  through the API (so it follows them across devices) and mirror it in local storage for
  instant load. Below 1200 px the sidebar is collapsed automatically, regardless of the setting.
- Embed mode: when a page opens with `?embed=true` (inside a client app's iframe), hide the
  top bar, sidebar and breadcrumb completely and render content only.
```razor
@* MainLayout.razor (sketch) *@
@inject NavigationManager Nav
@if (IsEmbed)
{
    <main class="embed-content">@Body</main>
}
else
{
    <RadzenLayout>
        <RadzenHeader> <TopBar OnToggle="ToggleSidebar" /> </RadzenHeader>
        <RadzenSidebar @bind-Expanded="sidebarExpanded"> <NavMenu /> </RadzenSidebar>
        <RadzenBody> <div class="page">@Body</div> </RadzenBody>
    </RadzenLayout>
}
@code {
    bool sidebarExpanded = true;
    bool IsEmbed => QueryHelpers.ParseQuery(new Uri(Nav.Uri).Query)
                    .TryGetValue("embed", out var v) && v == "true";
}
```
- Keep `embed=true` on every internal link while in embed mode (helper `NavLinkBuilder`).
- Embedded pages still require a valid token (passed by the host app); never allow
  anonymous access because of `embed=true`.
- Send events to the host page with `window.parent.postMessage` through JS interop
  (`task.completed`, `instance.moved`, `height.changed`) and only to the company's
  registered allowed origins (Embed settings). Configure `frame-ancestors` CSP from the same list.
- Report content height on render so the host iframe can resize without a double scrollbar.

## File placement
| File | Location |
| --- | --- |
| `theme-tokens.css` | `wwwroot/css/` — loaded after the Radzen theme CSS |
| `app.css` (layout + responsive rules) | `wwwroot/css/` — loaded last |
| `AuthLayout`, `MainLayout`, `TopBar`, `NavMenu` | `Shared/Layout/` (or the project's layout folder) |
| Reusable UI (doc 07 list) | `Shared/Components/` |
| `TenantTheme`, `EmbedState`, `UserPreferences` | `Services/Ui/` |

## Load order in `App.razor` / `_Host`
1. Radzen theme CSS (`_content/Radzen.Blazor/css/material-base.css` or chosen theme)
2. `css/theme-tokens.css`
3. Syncfusion theme CSS (only if a page uses Syncfusion)
4. `css/app.css`
5. `_content/Radzen.Blazor/Radzen.Blazor.js`
