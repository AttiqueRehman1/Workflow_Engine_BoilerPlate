# 10 — Screens: shell, navigation and dashboard

Responsibility: top bar, sidebar navigation and the dashboard page.
Screenshots: `06-dashboard.png`, `07-dashboard-sidebar-collapsed.png`, mobile `16-mobile-nav-drawer.png`.

## Top bar (`RadzenHeader`, 60 px, white, bottom border)
Left → right:
1. Sidebar toggle (`menu` icon button). Desktop: collapse/expand. Mobile: open drawer.
2. Company switcher: initials tile + company name + `expand_more`. Lists companies the user
   belongs to; switching reloads the tenant context and theme.
3. Global search (max 460 px): "Search instances, workflows, modules…" with `Ctrl K` hint.
   Results grouped by type; instance reference numbers jump straight to the instance.
4. Spacer.
5. Environment badge: "Sandbox" (warning) or "Live" (success).
6. Language (`translate`), Help (`help`), Notifications (`notifications` + red dot when unread).
7. User: avatar initials, name, role, `expand_more` → `RadzenProfileMenu`:
   My profile, Company settings, Switch to Live/Sandbox (admins), Sign out (`logout`).

## Sidebar (`RadzenSidebar`, navy, 248 px)
Top: logo tile (brand colour) + "FlowEngine" + "Workflow platform".
Menu groups (overline titles; items 38 px, icon + label):

| Group | Items (icon) | Visible to |
| --- | --- | --- |
| — | Dashboard (`space_dashboard`) | All |
| Design | Modules (`widgets`), Triggers (`bolt`), Entities (`database`), Workflows (`account_tree`) | Admin, Designer |
| Operate | Instances (`list_alt`), Task inbox (`inbox`, red count), SLA monitor (`timer`) | All (Inbox for task users) |
| Organization | Users (`group`), Roles (`admin_panel_settings`), Departments (`corporate_fare`) | Admin |
| Integrations | API keys (`key`), Webhooks (`webhook`), Embed settings (`code_blocks`) | Admin, Developer |
| Settings | Company profile (`domain`), Audit log (`history`) | Admin |

Bottom: plan usage box ("Business plan · 4,210 of 10,000 instances this month" + bar).
Active item: lighter background, white text, light-blue icon, 3 px brand bar on the inner edge.
Hide items the user's role cannot access (do not show disabled items).
Collapsed (72 px): icons only, tooltips with labels, group titles replaced by thin dividers.

## Dashboard (`/dashboard`)
Page header: breadcrumb "Dashboard", title "Good morning, {FirstName}" (morning/afternoon/
evening by company time zone), description "Here's what's happening in your workspace today.",
actions: date range (Secondary, `calendar_month`, "Last 30 days"), "New workflow" (Primary).

Sections, top to bottom (20 px gaps):
1. **Setup checklist** (admins only, hidden once all 5 steps done or dismissed):
   left: title, description, progress bar, "2 of 5 completed"; right: 5 step tiles —
   Create a module → Add a trigger → Define an entity → Design a workflow → Generate API key.
   Done = green soft tile + filled check; current = brand border + soft ring; to-do = grey icon.
   Each tile links to its page.
2. **KPI row** (4 `KpiCard`s): Active workflows (brand), Running instances (info),
   Pending tasks (warning, "12 assigned to you"), SLA breaches (danger value).
   Each: icon tile, label, value, trend line (green up / red down / muted).
   Cards are clickable and open the filtered list.
3. **2:1 grid**:
   - Left: "Recent instances" card — Reference (+ "Filed 2 days ago"), Workflow, Current
     step, Assignee, Status badge, View action. 5 rows, "View all" ghost link in the header.
   - Right: "Pending by role" horizontal bars (top 5 roles, brand fill, count right) and
     "Quick actions" 2×2 tiles: New module, New trigger, New entity, Invite user.

Role variants:
- Task user (no design rights): no checklist; KPIs become My pending tasks, Due today,
  Overdue, Completed this week; left card becomes "My tasks".
- Empty workspace: KPIs show 0 with muted text "No data yet"; Recent instances shows the
  EmptyState "Your instances will appear here once a trigger fires."

Mobile: KPIs 2×2, checklist steps stacked, grid single column, "New workflow" → FAB.
