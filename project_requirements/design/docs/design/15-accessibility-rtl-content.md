# 15 — Accessibility, Arabic RTL and UI wording

Responsibility: accessibility requirements, right-to-left support and how UI text is written.

## Accessibility (WCAG 2.1 AA)
1. Text contrast ≥ 4.5:1 (≥ 3:1 for 18 px+ and icons). All tokens in doc 02 pass on their
   intended backgrounds; don't put `--text-muted` on coloured backgrounds.
2. Every interactive element is reachable by keyboard in visual order; no keyboard traps.
3. Visible focus: 3 px ring in brand at 35 % opacity, 1 px offset. Never remove outlines.
4. Icon-only buttons have `title` and `aria-label` ("Delete module Cases").
5. Inputs have visible labels (never placeholder-only). Errors are linked with
   `aria-describedby` and announced.
6. Dialogs trap focus, close on Esc, return focus to the opener; confirm dialogs use
   `role="alertdialog"`.
7. Status is never colour-only: badges always include text; SLA states include an icon.
8. Tables use real `<th>` headers; stacked mobile cards keep label text for each value.
9. Toasts use `aria-live="polite"`; errors `aria-live="assertive"`.
10. Respect `prefers-reduced-motion`.

## Arabic and RTL
1. Language switcher (EN | عربي) on auth pages and in the top bar. Store the choice per user.
2. Arabic sets `<html dir="rtl" lang="ar">`. Use `RadzenLayout` RTL support
   (`dir` attribute on the root) and resource files (`.resx`) for all strings.
3. Use logical CSS properties: `margin-inline-start`, `padding-inline-end`, `inset-inline-start`,
   `text-align: start`. Never hard-code left/right in new CSS.
4. Mirrors in RTL: sidebar moves to the right, drawers open from the left, breadcrumb and
   arrow icons (`chevron_right`, `arrow_forward`, `arrow_back`) flip, primary button sits leftmost.
5. Does not mirror: codes, keys, JSON, numbers, email addresses, URLs, media/play icons,
   charts' time axis. Wrap these in `dir="ltr"` spans.
6. Dates and numbers formatted with the user's culture; keep Western digits unless the
   company chooses Arabic-Indic digits.
7. Leave ~30 % extra width for translated labels; never fix button widths to English text.

## UI wording
- Sentence case everywhere ("New module", "Save changes").
- No terminal full stop on titles, labels and buttons. Descriptions, hints and empty-state
  body text end with a full stop.
- Buttons: verb + noun, 1–3 words ("Save trigger", "Create workspace").
- Errors: what happened + what to do, no "Error:" prefix, no blame: "Couldn't load modules.
  Try again."
- Validation: an instruction: "Enter a valid work email".
- Empty states: an invitation, not an apology: "Create your first module".
- Confirmations: name the object and the consequence: "Delete module "Cases"? You can't undo this."
- Toasts: short past tense: "Module saved", "Trigger deleted". Never "successfully" or "!".
- Use the product's terms consistently: Module, Trigger, Entity, Field, Workflow, Step,
  Instance, Task, SLA, Company, Workspace. Don't alternate with synonyms (e.g. "event" vs
  "trigger", "record" vs "entity") in labels.
- Address the user as "you/your"; the system never says "I".
- Placeholders show a realistic example ("name@company.com"), not the label again.
