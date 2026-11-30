# 09 — Screens: sign-in and company registration

Responsibility: layout, fields and behaviour of the anonymous screens. Both use `AuthLayout`.
Screenshots: `01-sign-in.png`, `02`–`05-register-step*.png` (desktop and mobile).

## Sign-in (`/signin`)
Layout: 50/50 split. Left: navy brand panel (`--nav-bg`) with logo, headline "Design and run
any business workflow, without code", one-line description, a 3-node sample flow, footer links.
Right: language toggle (EN | عربي) top-right, form centred, max width 400 px.

| Field | Component | Rules |
| --- | --- | --- |
| Company code | `RadzenTextBox` with `flowengine.app/` prefix | Required. Prefill from subdomain or last used value |
| Work email | `RadzenTextBox` + `mail` icon | Required, email validator |
| Password | `RadzenPassword` + `lock` icon + show/hide button | Required. "Forgot password?" link right of the label |
| Keep me signed in | `RadzenCheckBox` | Default on |

Buttons: "Sign in" (Primary, full width, `login`), divider "or", "Sign in with Microsoft"
(Secondary, full width, Microsoft logo) shown only if the company enabled SSO.
Below: "New to FlowEngine? Register your company".

Behaviour:
- Wrong credentials: one form-level danger notice above the button: "Email or password is
  incorrect." Never say which one.
- Lock after repeated failures: "Too many attempts. Try again in 15 minutes."
- Unknown company code: field error "We couldn't find this company code."
- After sign-in: go to the originally requested URL, else `/dashboard`.
- Mobile: brand panel hidden; small logo top-left, language toggle top-right.

## Company registration (`/register`) — 4-step wizard
Layout: white top bar (logo, "Company registration", language toggle, "Already registered?
Sign in"). Content max 1120 px: title + description, `RadzenSteps` stepper, then a
two-column grid: form card (left) and Summary card (right, 320 px) listing values entered so far.
Wizard footer inside the form card: Back (Secondary) left, Continue (Primary) right.
Last step button: "Create workspace".

### Step 1 — Company
| Field | Required | Notes |
| --- | --- | --- |
| Company name | Yes | Full width |
| Industry | Yes | Government, Insurance, Legal, Banking and finance, Healthcare, Other |
| Company size | No | 1–50, 51–200, 201–1,000, 1,000+ |
| Country | Yes | Searchable dropdown |
| Time zone | Yes | Default from country |
| Default language | No | Arabic and English / English / Arabic |
| Company code | Yes | Prefix `flowengine.app/`; auto-generated from name (lowercase, dashes, max 24) until edited; checked for uniqueness on blur |

### Step 2 — Admin account
Full name*, Job title, Work email*, Mobile number, Password* (strength meter with 4
segments: 8+ chars, capital, number, symbol), Confirm password*.
This user becomes Company admin.

### Step 3 — Workspace
- Company logo: `RadzenUpload` drop zone (PNG/SVG, ≤ 1 MB), preview after upload.
- Brand colour: 6 preset swatches + hex input (`RadzenColorPicker`). Selecting a swatch
  live-previews the brand colour on the page. Hint: "Status colours never change."
- Starter template (radio cards): Blank workspace, Simple approval, Case management,
  Insurance endorsement.

### Step 4 — Verify
6-digit email code (`RadzenSecurityCode`), "Resend code" with 60 s countdown, info notice
"Your workspace starts in Sandbox…", terms checkbox (required) with links.

### Wizard behaviour
- Validate the current step on Continue; do not advance on errors. Back never validates.
- Keep all entered data when moving back and forth; keep it on refresh (session storage).
- Completed steps show a green check; current step has a brand ring.
- On success: create tenant + admin, sign in, redirect to `/dashboard` with the setup
  checklist and a toast "Workspace created".
- Mobile: summary card hidden, stepper shows numbers only, footer buttons equal width.
