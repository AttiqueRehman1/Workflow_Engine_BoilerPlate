# 16 — Design review checklist

Responsibility: the checks to run before reporting any UI task as done.
Go through every item; report any you could not satisfy and why.

## Layout and symmetry
- [ ] Page uses the correct layout (`MainLayout` or `AuthLayout`).
- [ ] `PageHeader` used: breadcrumb, title, one-line description, actions on the right.
- [ ] Only one primary button in each region (header, dialog footer, card footer).
- [ ] Search first and Refresh last in the toolbar; filters in the toolbar, not the header.
- [ ] Row actions are icon buttons, last column, order view → edit → specific → delete.
- [ ] Card footer: count left, pager right.
- [ ] 20 px between page sections; spacing values only from the scale.
- [ ] Compared with the closest screenshot in `reference/screenshots`.

## Colour, type, icons
- [ ] No hard-coded hex values in `.razor` or component CSS; only tokens.
- [ ] Status badges come from `StatusBadge` and match the mapping in doc 02.
- [ ] Red used only for destructive, rejected, breached or error states.
- [ ] Every button's style, label and icon match the action map in doc 05.
- [ ] Every icon is a Material Symbols Rounded name from doc 06.
- [ ] Sentence case for titles, labels and buttons.

## Behaviour
- [ ] Loading, empty, filtered-empty, error and populated states implemented.
- [ ] Forms validate on submit, show field-level messages, keep input on error, focus the first error.
- [ ] Destructive actions open a confirm dialog; high-impact deletes require typing the code.
- [ ] Busy state on submit buttons; double submit prevented.
- [ ] Success toast after save/delete; errors persist until dismissed.
- [ ] Unsaved changes prompt when leaving an edited form.
- [ ] Menu items and actions hidden for roles that can't use them.

## Responsive
- [ ] Checked at 390, 768, 1280 and 1440 px.
- [ ] No horizontal page scroll at any width.
- [ ] Grids become stacked cards on mobile; dialogs become bottom sheets.
- [ ] Create action becomes the FAB on mobile; touch targets ≥ 44 px.
- [ ] Sidebar: expanded ≥ 1200, icons 768–1199, drawer < 768.

## Accessibility and RTL
- [ ] Keyboard-only walkthrough works; focus ring visible; dialogs trap focus and close on Esc.
- [ ] Icon-only buttons have `title` and `aria-label`.
- [ ] Switched to Arabic: layout mirrors, codes/JSON stay LTR, no clipped labels.
- [ ] All strings come from resource files.

## Theming and embed
- [ ] Changing the company brand colour updates buttons, active nav and selection, and
      nothing else.
- [ ] `?embed=true` hides top bar, sidebar and breadcrumb; links keep the parameter.
- [ ] Embedded page still requires authentication.
