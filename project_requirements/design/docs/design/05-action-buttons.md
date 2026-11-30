# 05 — Action buttons

Responsibility: which colour, style, icon and label every action button uses.
Button colour is decided by what the action DOES, never by where it sits.

## Button styles
| Style | Look | Radzen |
| --- | --- | --- |
| Primary | Solid `--brand`, white text | `ButtonStyle.Primary`, `Variant.Filled` |
| Success | Solid `--success`, white text | `ButtonStyle.Success`, `Variant.Filled` |
| Danger | Solid `--danger`, white text | `ButtonStyle.Danger`, `Variant.Filled` |
| Warning outline | White, `--warning-text` text, amber border | `ButtonStyle.Warning`, `Variant.Outlined` |
| Danger outline | White, `--danger-text` text, red border | `ButtonStyle.Danger`, `Variant.Outlined` |
| Secondary | White, `--text`, `--border-strong` border | `ButtonStyle.Base`, `Variant.Outlined` |
| Ghost | Transparent, `--text-2` | `ButtonStyle.Base`, `Variant.Text` |
| Icon button | 34 px, transparent, `--text-2`; tinted on hover | `ButtonStyle.Base`, `Variant.Text`, icon only |

## Action map (use exactly this)
| Action | Label | Style | Icon |
| --- | --- | --- | --- |
| Create / add (page) | New <thing> | Primary | `add` |
| Add inside a section | Add <thing> | Secondary (sm) | `add` |
| Save form | Save <thing> / Save changes | Primary | `save` |
| Submit (send into workflow) | Submit | Primary | `send` |
| Continue (wizard) | Continue | Primary | `arrow_forward` (trailing) |
| Back (wizard) | Back | Secondary | `arrow_back` |
| Cancel / close dialog | Cancel | Ghost | none |
| Edit | Edit | Icon button (brand hover) or Secondary | `edit` |
| View / open | View | Icon button (info hover) | `visibility` |
| Duplicate | Duplicate | Icon button (purple hover) | `content_copy` |
| Delete (row) | Delete | Icon button (danger hover) | `delete` |
| Delete (confirm in dialog) | Delete <thing> | Danger | `delete` |
| Approve | Approve | Success | `check_circle` |
| Reject | Reject | Danger | `cancel` |
| Send back / return | Send back | Warning outline | `undo` |
| Reassign / delegate | Reassign | Secondary | `person_search` |
| Publish workflow | Publish | Success | `publish` |
| Unpublish / deactivate | Deactivate | Danger outline | `block` |
| Activate | Activate | Success | `play_circle` |
| Test / test fire | Test | Secondary | `play_arrow` |
| Export | Export | Secondary | `download` |
| Import / upload | Import | Secondary | `upload` |
| Copy (key, schema, URL) | Copy | Secondary or icon button | `content_copy` |
| Generate API key | Generate key | Primary | `key` |
| Regenerate / revoke key | Revoke | Danger outline | `key_off` |
| Refresh | — | Icon button | `refresh` |
| Filters | More filters | Ghost (sm) | `filter_list` |
| Sign in | Sign in | Primary, full width | `login` |
| Sign out | Sign out | Menu item | `logout` |

## Rules
1. One Primary (or Success for approve/publish) button per region: page header, dialog
   footer, card footer, wizard footer. Everything else is Secondary or Ghost.
2. Approve/Reject/Send back appear together in this order (LTR): Send back, Reject, Approve.
   Approve is rightmost. Never show them as icon-only.
3. Destructive actions never execute on first click. Open a confirm dialog:
   red circle icon, title "Delete module "Cases"?", consequences in one or two sentences,
   "You can't undo this.", Cancel (ghost) + Danger button with the same verb.
   For high-impact deletes (module, entity, published workflow) require typing the code.
4. Labels are a verb + noun in sentence case ("Save module", not "Save" when ambiguous,
   never "OK", "Submit form" or "Click here").
5. Buttons with text always have an icon on the left, except Continue (trailing arrow)
   and Cancel (no icon).
6. While an action runs: keep the button enabled-looking, show `IsBusy="true"` with a
   busy label ("Saving…"), and block double submit.
7. Prefer keeping buttons enabled and showing validation on click. Disable only when the
   action is impossible; then add a tooltip explaining why.
8. Row actions: icon buttons with `title` and `aria-label`. Hover tint: view→info,
   edit→brand, duplicate→purple, delete→danger.
9. Mobile: page-level "New <thing>" becomes a floating action button (56 px, `add` icon,
   bottom-right). Dialog footer buttons become equal-width.
10. After a successful action show a toast (bottom-right, dark, green check icon,
    e.g. "Module saved"). Use `NotificationService` with a 3 s duration. Errors use a
    danger notification that stays until dismissed.
