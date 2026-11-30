# 06 — Icons

Responsibility: the icon set and the fixed icon for every action, concept and status.

## Set
- Google Material Symbols, Rounded style, weight 400, unfilled (FILL 0).
  Filled only for a completed check (`check_circle` in success colour).
- Radzen renders Material Symbols by name: `<RadzenIcon Icon="add" />`,
  `<RadzenButton Icon="save" Text="Save module" />`.
- Sizes: 20 px default, 18 px inside buttons and badges, 16 px in breadcrumbs, 24 px in
  icon tiles. Decorative icons get `aria-hidden="true"`; icon-only buttons need `title` and
  `aria-label`.
- Never mix in Font Awesome, Syncfusion icons, Bootstrap icons or emoji.

## Actions
| Action | Icon | Action | Icon |
| --- | --- | --- | --- |
| Create / add | `add` | Save | `save` |
| Edit | `edit` | Delete | `delete` |
| View | `visibility` | Duplicate / copy | `content_copy` |
| Close | `close` | Cancel / reject | `cancel` |
| Approve | `check_circle` | Send back | `undo` |
| Submit / send | `send` | Publish | `publish` |
| Deactivate | `block` | Activate | `play_circle` |
| Test / run | `play_arrow` | Reassign | `person_search` |
| Search | `search` | Filter | `filter_list` |
| Refresh | `refresh` | Sort | `swap_vert` |
| Export / download | `download` | Import / upload | `upload` |
| Drag handle | `drag_indicator` | More actions | `more_vert` |
| Back | `arrow_back` | Next | `arrow_forward` |
| Expand | `expand_more` | Breadcrumb separator | `chevron_right` |
| Show password | `visibility` | Hide password | `visibility_off` |
| Sign in | `login` | Sign out | `logout` |
| Copy key | `content_copy` | Revoke key | `key_off` |
| Upload area | `cloud_upload` | Attach | `attach_file` |

## Navigation and concepts
| Item | Icon | Item | Icon |
| --- | --- | --- | --- |
| Dashboard | `space_dashboard` | Modules | `widgets` |
| Triggers | `bolt` | Entities | `database` |
| Workflows | `account_tree` | Instances | `list_alt` |
| Task inbox | `inbox` | SLA monitor | `timer` |
| Users | `group` | Roles | `admin_panel_settings` |
| Departments | `corporate_fare` | API keys | `key` |
| Webhooks | `webhook` | Embed settings | `code_blocks` |
| Company profile | `domain` | Audit log | `history` |
| Notifications | `notifications` | Help | `help` |
| Language | `translate` | Menu (sidebar toggle) | `menu` |
| Home (breadcrumb) | `home` | Calendar / date range | `calendar_month` |
| JSON schema | `data_object` | API docs | `api` |

## Trigger types
| Type | Icon | Badge colour |
| --- | --- | --- |
| API call | `api` | brand |
| Manual | `touch_app` | neutral |
| Scheduled | `schedule` | purple |
| Entity event | `sync_alt` | info |

## Entity field types
| Type | Icon | Type | Icon |
| --- | --- | --- | --- |
| Text | `tag` | Number | `123` |
| Decimal / money | `payments` | Date | `calendar_today` |
| Yes / No | `toggle_on` | Dropdown | `arrow_drop_down_circle` |
| User | `person` | Role | `admin_panel_settings` |
| File | `attach_file` | Long text | `notes` |

## Workflow step types (for the future designer)
| Step | Icon | Step | Icon |
| --- | --- | --- | --- |
| Start | `play_circle` | End | `stop_circle` |
| Role task | `person` | Decision | `call_split` |
| Parallel | `fork_right` | Timer / SLA | `timer` |
| Notification | `notifications` | Webhook / API | `webhook` |
| Sub-workflow | `account_tree` | | |

## Status
| Status | Icon | Status | Icon |
| --- | --- | --- | --- |
| Completed | `check_circle` (filled) | At risk | `warning` |
| Breached | `timer_off` | In progress | `play_circle` |
| Pending | `pending_actions` | Info notice | `info` |

## Module icons (company picks one when creating a module)
`gavel`, `shield`, `edit_document`, `event`, `payments`, `folder`, `badge`, `inventory_2`.
Add more only from Material Symbols, keeping the outline style.
