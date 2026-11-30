# 07 — Components and states

Responsibility: which Radzen/Syncfusion component to use for each UI need, and the
required loading, empty, error and validation states.

## Component map
| Need | Use | Notes |
| --- | --- | --- |
| Shell | `RadzenLayout`, `RadzenHeader`, `RadzenSidebar`, `RadzenBody` | Doc 10 |
| Sidebar menu | `RadzenPanelMenu` + `RadzenPanelMenuItem` | Group titles as plain overline text |
| Profile menu | `RadzenProfileMenu` | Profile, Company settings, Sign out |
| Page layout | `RadzenStack`, `RadzenRow`, `RadzenColumn` | Gap values from the spacing scale |
| Card | `RadzenCard` + own `CardHeader` / `CardFooter` | Border + `--shadow-1`, radius 12 |
| Data grid | `RadzenDataGrid` | Server paging/sorting, 10/25/50 page sizes |
| Large grid (> 50k rows, Excel export) | `SfGrid` | Only on its own page, never mixed in one card |
| Form | `RadzenTemplateForm` + `RadzenFormField` | Validators below |
| Text / email / password | `RadzenTextBox`, `RadzenPassword` | |
| Number / decimal | `RadzenNumeric` | Show currency in label, not inside value |
| Dropdown | `RadzenDropDown` (searchable if > 10 items) | `AllowFiltering="true"` |
| Date | `RadzenDatePicker` | Company timezone, `dd MMM yyyy` |
| Yes/No | `RadzenSwitch` | Checkbox only for consent/acknowledgement |
| Choice with explanation | Radio cards (custom, `RadzenRadioButtonList` template) | Trigger type, templates |
| Wizard | `RadzenSteps` | Doc 09 |
| OTP | `RadzenSecurityCode` | 6 digits |
| Upload | `RadzenUpload` | Dashed drop zone style |
| Colour | `RadzenColorPicker` + preset swatches | |
| Tabs | `RadzenTabs` | Underline style, icon + label |
| Dialog | `DialogService.OpenAsync<T>()` | Width 640 (form), 440 (confirm) |
| Side drawer | `DialogService.OpenSideAsync<T>()` | Width 560, right side (left in RTL) |
| Confirm | `DialogService.Confirm` or own `ConfirmDialog` | Doc 05 rule 3 |
| Toast | `NotificationService.Notify` | Success 3 s; errors persist |
| Badge | `RadzenBadge` with `IsPill="true"` | Status mapping in doc 02 |
| Chart | `RadzenChart` | Palette order in doc 02 |
| Progress | `RadzenProgressBar` | Brand fill |
| Code / JSON | `<pre class="code-block">` | Navy background, copy button |
| Workflow canvas (future) | Syncfusion `SfDiagramComponent` | Its own page only |

## Reusable components to create (in `Shared/Components`)
`PageHeader`, `CardHeader`, `CardFooter`, `DataToolbar`, `StatusBadge`, `IconTile`,
`RowActions`, `ConfirmDialog`, `EmptyState`, `ErrorState`, `KpiCard`, `CodeBlock`,
`CopyButton`, `SetupChecklist`. Build each once; never re-implement inline.

`StatusBadge` takes an enum and maps it to colour + label using doc 02. Pages never choose
badge colours directly.

## Required states for every data view
| State | What to show |
| --- | --- |
| Loading (first load) | 5 skeleton rows matching the grid (own `SkeletonRows` component, or `RadzenSkeleton` if your Radzen version has it); never a blank card |
| Loading (refresh/paging) | Keep data visible, show grid's loading indicator |
| Empty (no records yet) | `EmptyState`: icon tile, headline naming the space ("Create your first module"), one-line explanation, primary button with the create action |
| Empty (filters) | "No modules match these filters." + Ghost button "Clear filters" |
| Error | `ErrorState`: `error` icon in danger tile, "Couldn't load modules.", short reason if known, Secondary "Try again" (`refresh`) |
| Forbidden | "You don't have access to this page." + link to Dashboard |
| Populated | Toolbar, grid, footer with count and pager |

## Form validation
- Validate on submit and on blur after the first submit. Show errors under the field in
  12 px `--danger-text`; input border turns `--danger`.
- Messages say what to do: "Enter your company name", "Enter a valid work email",
  "This code is already used. Try another."
- Keep user input after a failed submit. Scroll to and focus the first invalid field.
- Server validation errors map to the same field messages.
- Codes/keys (module code, event key, entity key): lowercase/uppercase rule shown in the
  hint; auto-generate from the name until the user edits the code.

## Tables
- Header 12 px semibold on `--surface-2`; rows 12×16 px padding; hover `#F8FAFE`.
- First column is the "main" cell: icon tile + bold name + muted subtitle.
- Codes and keys render in `code` style (monospace, grey pill).
- Numbers right-aligned only in financial columns; counts may stay left-aligned.
- Dates: "Today, 09:12", "Yesterday", then "22 Nov 2026". Show who changed it below in muted text.
- On mobile the grid becomes stacked cards (doc 08).
