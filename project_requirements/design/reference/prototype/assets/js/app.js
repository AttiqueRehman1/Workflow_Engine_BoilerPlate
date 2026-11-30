/* Headless Workflow Engine — prototype behaviour.
   In Blazor, the shell below becomes MainLayout.razor + NavMenu.razor. */
(function () {
  const params = new URLSearchParams(location.search);
  const ic = (name, cls = "") => `<span class="ms ${cls}" aria-hidden="true">${name}</span>`;

  const NAV = [
    { group: null, items: [["dashboard.html", "space_dashboard", "Dashboard"]] },
    { group: "Design", items: [["modules.html", "widgets", "Modules"], ["triggers.html", "bolt", "Triggers"], ["entities.html", "database", "Entities"], ["#", "account_tree", "Workflows"]] },
    { group: "Operate", items: [["#", "list_alt", "Instances"], ["#", "inbox", "Task inbox", 12], ["#", "timer", "SLA monitor"]] },
    { group: "Organization", items: [["#", "group", "Users"], ["#", "admin_panel_settings", "Roles"], ["#", "corporate_fare", "Departments"]] },
    { group: "Integrations", items: [["#", "key", "API keys"], ["#", "webhook", "Webhooks"], ["#", "code_blocks", "Embed settings"]] },
    { group: "Settings", items: [["#", "domain", "Company profile"], ["#", "history", "Audit log"]] },
  ];

  function renderShell() {
    const root = document.querySelector("[data-shell]");
    if (!root) return;
    const page = document.body.dataset.page;
    const content = root.innerHTML;
    const nav = NAV.map(g => `
      <div class="nav-group">${g.group ? `<div class="nav-group-title">${g.group}</div>` : ""}
        ${g.items.map(([href, icon, label, count]) => `
          <a href="${href}" class="${href === page ? "active" : ""}" title="${label}">
            ${ic(icon)}<span class="lbl">${label}</span>${count ? `<span class="count">${count}</span>` : ""}
          </a>`).join("")}
      </div>`).join("");

    root.outerHTML = `
    <div class="app" id="app">
      <aside class="sidebar" aria-label="Main navigation">
        <div class="brand"><div class="logo">${ic("account_tree")}</div>
          <div class="brand-name">FlowEngine<small>Workflow platform</small></div></div>
        <nav class="nav">${nav}</nav>
        <div class="sidebar-foot"><div class="plan"><strong>Business plan</strong>4,210 of 10,000 instances this month<div class="bar"><i></i></div></div></div>
      </aside>
      <div class="backdrop" data-nav-close></div>
      <header class="topbar">
        <button class="icon-btn" data-nav-toggle aria-label="Toggle navigation">${ic("menu")}</button>
        <button class="tenant"><span class="av">MF</span><span class="lbl">Ministry of Finance</span>${ic("expand_more", "sm")}</button>
        <div class="search input-icon">${ic("search")}<input type="search" placeholder="Search instances, workflows, modules…"><span class="trail kbd">Ctrl K</span></div>
        <div class="spacer"></div>
        <span class="badge b-warning env">Sandbox</span>
        <button class="icon-btn only-mobile" aria-label="Search">${ic("search")}</button>
        <button class="icon-btn only-desktop" aria-label="Language">${ic("translate")}</button>
        <button class="icon-btn" aria-label="Help">${ic("help")}</button>
        <button class="icon-btn" aria-label="Notifications">${ic("notifications")}<span class="dot"></span></button>
        <div class="user"><div class="avatar">ZA</div><div class="user-meta"><strong>Zaeem Ahmed</strong><small>Company admin</small></div>${ic("expand_more", "sm only-desktop")}</div>
      </header>
      <main class="content"><div class="page">${content}</div></main>
    </div>`;
  }

  function toast(msg) {
    let t = document.querySelector(".toast");
    if (!t) { t = document.createElement("div"); t.className = "toast"; document.body.appendChild(t); }
    t.innerHTML = `${ic("check_circle", "fill")}<span>${msg}</span>`;
    t.classList.add("show");
    clearTimeout(t._h); t._h = setTimeout(() => t.classList.remove("show"), 2600);
  }

  function wire() {
    if (params.get("embed") === "true") document.documentElement.classList.add("embed");
    const app = document.getElementById("app");

    document.addEventListener("click", e => {
      const t = e.target.closest("[data-nav-toggle],[data-nav-close],[data-open],[data-close],[data-toast],.chip,.tab,.ent-item,.swatch,.icon-pick button,.lang button,[data-add-field],[data-remove-row]");
      if (!t) return;
      if (t.matches("[data-nav-toggle]")) {
        if (window.innerWidth < 768) app.classList.toggle("nav-open");
        else { app.classList.toggle("collapsed"); try { localStorage.setItem("hwe.sidebar", app.classList.contains("collapsed") ? "1" : "0"); } catch (_) {} }
      }
      if (t.matches("[data-nav-close]")) app.classList.remove("nav-open");
      if (t.matches("[data-open]")) document.getElementById(t.dataset.open).classList.add("open");
      if (t.matches("[data-close]")) t.closest(".overlay").classList.remove("open");
      if (t.matches("[data-toast]")) { const o = t.closest(".overlay"); if (o) o.classList.remove("open"); toast(t.dataset.toast); }
      if (t.matches(".chip")) { t.parentElement.querySelectorAll(".chip").forEach(c => c.classList.remove("active")); t.classList.add("active"); }
      if (t.matches(".tab")) { t.parentElement.querySelectorAll(".tab").forEach(c => c.classList.remove("active")); t.classList.add("active"); }
      if (t.matches(".ent-item")) { t.parentElement.querySelectorAll(".ent-item").forEach(c => c.classList.remove("active")); t.classList.add("active");
        const h = document.getElementById("entTitle"); if (h) h.textContent = t.querySelector("strong").textContent; }
      if (t.matches(".swatch")) { t.parentElement.querySelectorAll(".swatch").forEach(c => c.classList.remove("on")); t.classList.add("on");
        document.documentElement.style.setProperty("--brand", t.dataset.c); document.documentElement.style.setProperty("--brand-hover", t.dataset.c); }
      if (t.matches(".icon-pick button")) { t.parentElement.querySelectorAll("button").forEach(c => c.classList.remove("on")); t.classList.add("on"); }
      if (t.matches(".lang button")) { t.parentElement.querySelectorAll("button").forEach(c => c.classList.remove("on")); t.classList.add("on");
        document.documentElement.dir = t.dataset.dir || "ltr"; }
      if (t.matches("[data-add-field]")) addField();
      if (t.matches("[data-remove-row]")) { t.closest("tr").remove(); toast("Field removed"); }
    });

    document.addEventListener("keydown", e => { if (e.key === "Escape") document.querySelectorAll(".overlay.open").forEach(o => o.classList.remove("open")); });
    document.querySelectorAll(".overlay").forEach(o => o.addEventListener("click", e => { if (e.target === o) o.classList.remove("open"); }));

    try { if (app && localStorage.getItem("hwe.sidebar") === "1" && window.innerWidth >= 1200) app.classList.add("collapsed"); } catch (_) {}

    // Screenshot / deep-link states
    if (params.get("open")) document.getElementById(params.get("open"))?.classList.add("open");
    if (params.get("nav") === "open" && app) app.classList.add("nav-open");
    if (params.get("collapsed") === "1" && app) app.classList.add("collapsed");

    initWizard();
  }

  function addField() {
    const tb = document.querySelector("#fieldRows");
    const n = tb.children.length + 1;
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td class="hide-sm">${ic("drag_indicator", "drag")}</td>
      <td class="primary" data-label="Field label"><input type="text" placeholder="New field ${n}"></td>
      <td data-label="Key"><input type="text" class="mono" placeholder="newField${n}"></td>
      <td data-label="Type"><select><option>Text</option><option>Number</option><option>Decimal</option><option>Date</option><option>Yes / No</option><option>Dropdown</option><option>User</option><option>Role</option><option>File</option></select></td>
      <td data-label="Required"><label class="switch"><input type="checkbox"></label></td>
      <td data-label="Use in conditions"><label class="switch"><input type="checkbox" checked></label></td>
      <td class="actions-cell"><div class="actions"><button class="icon-btn delete" data-remove-row title="Delete field" aria-label="Delete field">${ic("delete")}</button></div></td>`;
    tb.appendChild(tr);
    tr.querySelector("input").focus();
  }

  function initWizard() {
    const wiz = document.querySelector("[data-wizard]");
    if (!wiz) return;
    const steps = [...wiz.querySelectorAll(".wiz-step")];
    const sts = [...document.querySelectorAll(".stepper .st")];
    const lines = [...document.querySelectorAll(".stepper .st-line")];
    let cur = Math.min(Math.max(parseInt(params.get("step") || "1", 10) - 1, 0), steps.length - 1);

    function show(i) {
      cur = i;
      steps.forEach((s, k) => s.classList.toggle("on", k === i));
      sts.forEach((s, k) => { s.classList.toggle("done", k < i); s.classList.toggle("cur", k === i);
        s.querySelector(".n").innerHTML = k < i ? ic("check", "sm") : k + 1; });
      lines.forEach((l, k) => l.classList.toggle("done", k < i));
      document.querySelectorAll("[data-sum]").forEach(dd => {
        const src = document.getElementById(dd.dataset.sum);
        const v = src ? (src.value || "") : "";
        dd.innerHTML = v ? v : `<span class="empty">Not set</span>`;
      });
      window.scrollTo(0, 0);
    }

    function valid(step) {
      let ok = true;
      step.querySelectorAll("[required]").forEach(inp => {
        const f = inp.closest(".field");
        const bad = !inp.value.trim() || (inp.type === "email" && !/^\S+@\S+\.\S+$/.test(inp.value));
        f && f.classList.toggle("invalid", bad);
        if (bad) ok = false;
      });
      return ok;
    }

    wiz.addEventListener("click", e => {
      const b = e.target.closest("[data-next],[data-back]");
      if (!b) return;
      if (b.matches("[data-back]") && cur > 0) show(cur - 1);
      if (b.matches("[data-next]")) {
        if (!valid(steps[cur])) return;
        if (cur < steps.length - 1) show(cur + 1); else toast("Workspace created. Redirecting to your dashboard…");
      }
    });
    wiz.addEventListener("input", e => { const f = e.target.closest(".field.invalid"); if (f) f.classList.remove("invalid"); });

    const name = document.getElementById("companyName"), code = document.getElementById("companyCode");
    if (name && code) name.addEventListener("input", () => { if (!code.dataset.touched) code.value = name.value.toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "").slice(0, 24); });
    if (code) code.addEventListener("input", () => code.dataset.touched = "1");

    const pw = document.getElementById("pw");
    if (pw) pw.addEventListener("input", () => {
      const v = pw.value; const s = [v.length >= 8, /[A-Z]/.test(v), /\d/.test(v), /[^A-Za-z0-9]/.test(v)].filter(Boolean).length;
      document.querySelectorAll(".strength i").forEach((b, k) => b.classList.toggle("on", k < s));
    });

    const otp = [...document.querySelectorAll(".otp input")];
    otp.forEach((o, k) => o.addEventListener("input", () => { if (o.value && otp[k + 1]) otp[k + 1].focus(); }));

    show(cur);
  }

  renderShell();
  document.addEventListener("DOMContentLoaded", wire);
  if (document.readyState !== "loading") wire();
})();
