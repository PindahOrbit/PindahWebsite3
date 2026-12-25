import { writeFileSync } from "fs";
import { join, dirname } from "path";
import { fileURLToPath } from "url";

const __dirname = dirname(fileURLToPath(import.meta.url));

function scriptDoc({
  slug,
  title,
  guide,
  length,
  audience,
  coldOpen,
  menuItems,
  setupScenes,
  dailyScenes,
  reportScenes,
  journeys,
  integrations,
  demoChecklist,
  related,
  troubleshooting = [],
}) {
  const menuTable = menuItems
    .map((m) => `| ${m.name} | ${m.path || "—"} | ${m.url || "—"} |`)
    .join("\n");

  const setup = setupScenes
    .map(
      (s, i) => `### SCENE S${i + 1} — ${s.name}

**PATH:** ${s.path}
${s.url ? `**URL:** \`${s.url}\`\n` : ""}
**SAY:**  
${s.say}

**DO:**
${s.do.map((d) => `${d}`).join("\n")}
`
    )
    .join("\n---\n\n");

  const daily = dailyScenes
    .map(
      (s, i) => `### SCENE D${i + 1} — ${s.name}

**PATH:** ${s.path}
${s.url ? `**URL:** \`${s.url}\`\n` : ""}
**SAY:**  
${s.say}

**DO:**
${s.do.map((d) => `${d}`).join("\n")}
`
    )
    .join("\n---\n\n");

  const reports = reportScenes
    .map(
      (s, i) => `### SCENE R${i + 1} — ${s.name}

**PATH:** ${s.path}
${s.url ? `**URL:** \`${s.url}\`\n` : ""}
**SAY:**  
${s.say}

**DO:**
${s.do.map((d) => `${d}`).join("\n")}
`
    )
    .join("\n---\n\n");

  const journeyBlocks = journeys
    .map(
      (j) => `### ${j.name}

${j.steps.map((st, n) => `${n + 1}. ${st}`).join("\n")}
`
    )
    .join("\n");

  const integ = integrations.map((x) => `- ${x}`).join("\n");
  const checklist = demoChecklist.map((x) => `- [ ] ${x}`).join("\n");
  const relatedList = related.map((r) => `- [\`${r}.script.md\`](./${r}.script.md)`).join("\n");
  const trouble =
    troubleshooting.length === 0
      ? "_None specific — stay on path if UI differs slightly by org config._"
      : [
          "| Snag | Line to say | Fix |",
          "|------|-------------|-----|",
          ...troubleshooting.map((t) => `| ${t.snag} | ${t.say} | ${t.fix} |`),
        ].join("\n");

  return `# ${title} — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **${title}** in **Pindah Basa**.  
> **Product guide:** [\`../product-guides/${guide}\`](../product-guides/${guide})  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** ${length}  
> **Audience:** ${audience}

---

## How to use this script

| Cue | Meaning |
|-----|---------|
| **SCENE** | One continuous camera segment |
| **PATH / URL** | Where to navigate |
| **SAY** | Voiceover / presenter lines (paraphrase freely) |
| **DO** | Exact clicks and demo actions |
| **CUT** | Optional shorter-video skip |

---

## Part A — Orientation

### SCENE A1 — Cold open

**SAY:**  
${coldOpen}

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
${menuTable}

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

${setup || "_No dedicated setup scenes — skip to daily operations._"}

---

## Part C — Daily operations

${daily || "_Covered in end-to-end journeys below._"}

---

## Part D — Reports & review

${reports || "_Use the module dashboard / list filters as the review surface._"}

---

## Part E — End-to-end journeys (demo spine)

${journeyBlocks}

---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

${integ}

---

## Part G — Close

**SAY:**  
That is **${title}** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

${checklist}

---

## Troubleshooting lines

${trouble}

---

## Related scripts

${relatedList}
- [\`accounting.script.md\`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · ${title} walkthrough script · Pindah Private Limited*
`;
}

const modules = [
  {
    slug: "inventory-stock",
    title: "Inventory & Stock Management",
    guide: "inventory-stock.md",
    length: "30–40 minutes",
    audience: "Warehouse staff, store managers, inventory controllers, procurement, finance",
    coldOpen:
      "Welcome to Inventory and Stock in Pindah Basa — the answer to what we have, where it is, and how it moved. Catalogue, receipts, transfers, stock takes, pricing, and reports — all feeding sales and the general ledger.",
    menuItems: [
      { name: "Dashboard", path: "Stock → Dashboard", url: "/stock/dashboard" },
      { name: "Inventory", path: "Stock → Inventory", url: "/stock/inventory/list" },
      { name: "Packages", path: "Stock → Packages", url: "/stock/inventory/packages" },
      { name: "Stock Takes", path: "Stock → Stock Takes", url: "/stock/stocktakes" },
      { name: "Categories / Suppliers / Locations / Units / Pack Sizes / Tills", path: "Stock → masters", url: "/stock/…" },
      { name: "Orders / Receive", path: "Stock → Orders", url: "/stock/orders" },
      { name: "Transfers", path: "Stock → Transfers", url: "/stock/transfers" },
      { name: "Issue/Transfer", path: "Stock → Issue/Transfer", url: "/accounting/sales/create/transfer" },
      { name: "Markup Rules / Price Approvals", path: "Stock → Pricing", url: "/stock/inventory/markups" },
      { name: "Reports", path: "Stock → Reports", url: "/stock/reports" },
    ],
    setupScenes: [
      {
        name: "Locations, tills, units",
        path: "Stock → Locations → Tills → Units / Pack Sizes",
        say: "Quantities live per location. POS needs a till tied to a location. Units and pack sizes keep the catalogue consistent.",
        do: [
          "1. Open Locations — show Default warehouse.",
          "2. Open Tills — show till code linked to location.",
          "3. Glance Units and Pack Sizes.",
        ],
      },
      {
        name: "Categories, suppliers, products",
        path: "Stock → Categories → Suppliers → Inventory",
        url: "/stock/inventory/list",
        say: "Build the catalogue: categories, suppliers, then products with cost, sell price, barcode, and reorder level.",
        do: [
          "1. Show Categories hierarchy.",
          "2. Open Suppliers — one vendor row.",
          "3. Inventory list: code, cost, LPC, sell, stock (green/red), min.",
          "4. Add or edit one product; mention bulk add and barcodes.",
        ],
      },
      {
        name: "Markup rules",
        path: "Stock → Markup Rules",
        url: "/stock/inventory/markups",
        say: "Markup priority is Product, then Supplier, Category, Global. Applying rules can queue price approvals.",
        do: ["1. Show a Global or Category rule.", "2. Mention Apply → Price Approvals queue."],
      },
    ],
    dailyScenes: [
      {
        name: "Stock Dashboard",
        path: "Stock → Dashboard",
        url: "/stock/dashboard",
        say: "Carrying value (IAS 2), stock health, receipts versus issues, reorder proposals, and NRV or dead-stock candidates — filter by location.",
        do: [
          "1. Filter location.",
          "2. Point at KPIs and Top reorder / NRV tables.",
          "3. Open Actions: Add Product, Receive Stock, Transfer, Reports.",
        ],
      },
      {
        name: "Receive Stock (GRN)",
        path: "Stock → Orders / Receive",
        url: "/stock/orders/receive",
        say: "Receiving raises on-hand quantity and can post Inventory versus GRNI into Accounting when cost is present.",
        do: [
          "1. Receive against supplier / PO if linked.",
          "2. Enter qty and cost; batch/expiry if used.",
          "3. Complete receipt → show stock increase on product.",
        ],
      },
      {
        name: "Transfers",
        path: "Stock → Transfers",
        url: "/stock/transfers",
        say: "Controlled moves: Request → Approve → In transit → Received → Completed.",
        do: [
          "1. Create or open a transfer between two locations.",
          "2. Walk status actions available on the demo transfer.",
        ],
      },
      {
        name: "Stock take",
        path: "Stock → Stock Takes",
        url: "/stock/stocktakes",
        say: "Physical count versus system quantity. Completing a take posts variances.",
        do: [
          "1. Open or start a stock take.",
          "2. Enter counts on a few lines.",
          "3. Show variance; Complete if safe for demo.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Stock reports",
        path: "Stock → Reports",
        url: "/stock/reports",
        say: "Item movements, purchases, sales, issues, and summaries by item or customer prove the trail from receipt to sale.",
        do: ["1. Run Item Movements for today.", "2. Optionally Sales / Purchases reports."],
      },
    ],
    journeys: [
      {
        name: "Smoke test journey",
        steps: [
          "Receive opening stock for one product.",
          "Sell one unit on Accounting POS (till selected).",
          "Transfer a quantity between locations.",
          "Run a mini stock take on that product.",
          "Open Item Movements and Account Activity on Inventory if Accounting is in scope.",
        ],
      },
    ],
    integrations: [
      "Accounting POS / invoices reduce stock and post COGS",
      "Procurement / Accounting POs and supplier bills",
      "Pharmacy FEFO batches",
      "Organisation roles and permissions",
    ],
    demoChecklist: [
      "At least two locations and one till",
      "Products with cost, sell price, and stock",
      "One supplier",
      "Markup rule or approved prices",
      "Presenter can access Stock + Accounting POS",
    ],
    related: ["procurement", "accounting", "pharmacy", "mobile-scanner"],
    troubleshooting: [
      {
        snag: "POS shows no products",
        say: "Till or location has no stock.",
        fix: "Select till; confirm quantities at that location",
      },
      {
        snag: "Transfer stuck",
        say: "Someone still needs to approve, dispatch, or receive.",
        fix: "Advance the transfer lifecycle at each site",
      },
    ],
  },
  {
    slug: "procurement",
    title: "Procurement",
    guide: "procurement.md",
    length: "35–45 minutes",
    audience: "Requesters, approvers, procurement officers, warehouse, AP clerks, finance",
    coldOpen:
      "Welcome to Procurement in Pindah Basa — source to pay. From internal requisition through approval, RFQ, purchase order, goods receipt, three-way match, and supplier payment — woven into Stock and Accounting.",
    menuItems: [
      { name: "Command Center", path: "Procurement → Dashboard", url: "/procurement/dashboard" },
      { name: "Requisitions", path: "Procurement → Requisitions", url: "/procurement/requisitions" },
      { name: "Approvals", path: "Procurement → Approvals", url: "/procurement/approvals" },
      { name: "RFQs", path: "Procurement → RFQs", url: "/procurement/rfqs" },
      { name: "Purchase Orders", path: "Accounting → Purchase Orders", url: "/accounting/purchase-orders" },
      { name: "Receive Stock", path: "Stock → Receive", url: "/stock/orders/receive" },
      { name: "Supplier Invoices", path: "Procurement → Supplier Invoices", url: "/procurement/supplier-invoices" },
      { name: "Payments", path: "Procurement → Payments", url: "/procurement/payments" },
      { name: "Settings", path: "Procurement → Settings", url: "/procurement/settings" },
    ],
    setupScenes: [
      {
        name: "Prerequisites & settings",
        path: "Procurement → Settings (+ Stock/Accounting masters)",
        url: "/procurement/settings",
        say: "Suppliers, products, locations, currencies, and payment methods must exist. Settings control auto-approve limits, RFQ rules, variance tolerance, and fiscal verification.",
        do: [
          "1. Show Settings: auto-approve below, variance %, fiscal gate, prefixes.",
          "2. Confirm Stock suppliers/products/locations exist.",
        ],
      },
    ],
    dailyScenes: [
      {
        name: "Command Center",
        path: "Procurement → Dashboard",
        url: "/procurement/dashboard",
        say: "Six lifecycle cards — Request, Approve, Quote, Order, Receive, Match and Pay — plus KPIs for work waiting.",
        do: [
          "1. Click through lifecycle cards.",
          "2. Point at PRs awaiting approval, overdue POs, AP aging, spend by supplier.",
          "3. Quick actions: New Requisition, New PO, Receive Stock.",
        ],
      },
      {
        name: "Purchase requisition",
        path: "Procurement → Requisitions → Create",
        url: "/procurement/requisitions/create",
        say: "Departments request before money is committed. Draft or Submit for Approval.",
        do: [
          "1. Supplier, priority, required-by, justification.",
          "2. Add line items with estimated cost.",
          "3. Submit for Approval (or Save Draft).",
        ],
      },
      {
        name: "Approvals",
        path: "Procurement → Approvals",
        url: "/procurement/approvals",
        say: "Managers approve or reject with reason. Below-threshold PRs may auto-approve.",
        do: ["1. Open pending PR.", "2. Approve (demo) or show Reject with reason."],
      },
      {
        name: "RFQ competitive path",
        path: "Procurement → RFQs",
        url: "/procurement/rfqs",
        say: "Invite multiple suppliers, record responses, compare side by side, Award — optionally create PO. No GL on RFQs.",
        do: [
          "1. Open an RFQ or create quickly.",
          "2. Show invites/responses/compare.",
          "3. Award → Create PO if available.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Pipeline & AP views",
        path: "Procurement → Dashboard",
        url: "/procurement/dashboard",
        say: "Date presets drive spend, pipeline donut, and aging — the operational report for buyers and finance.",
        do: ["1. Switch 7 days / 30 days / This month.", "2. Open overdue PO or unmatched invoice from KPI."],
      },
    ],
    journeys: [
      {
        name: "Standard source-to-pay",
        steps: [
          "Create PR → Submit → Approve.",
          "Convert to PO (or RFQ → Award → PO).",
          "Send / Accept PO.",
          "Stock → Receive Stock (link PO).",
          "Supplier Invoice → link PO + GRN → matched → Approve.",
          "Payments → Process against Approved invoice.",
          "Optional: Accounting → Supplier Statement.",
        ],
      },
      {
        name: "Express path",
        steps: ["Direct PO from Command Center → Receive → Invoice → Pay."],
      },
    ],
    integrations: [
      "Inventory — GRN, costing, suppliers",
      "Accounting — POs, journals, banks, payment methods",
      "Organisation — requester/approver roles",
    ],
    demoChecklist: [
      "Procurement settings saved",
      "Supplier + products + location",
      "Payment method with Settles Into",
      "Two users or dual role: requester + approver (or auto-approve)",
      "Open fiscal period",
    ],
    related: ["inventory-stock", "accounting"],
    troubleshooting: [
      { snag: "Cannot convert PR", say: "Supplier is required before conversion.", fix: "Edit PR → set Supplier" },
      { snag: "Unmatched invoice", say: "PO and GRN must link — same supplier.", fix: "Link documents; check tolerance %" },
      { snag: "Payment blocked", say: "Invoice must be Approved first.", fix: "Complete match → Approve" },
    ],
  },
  {
    slug: "hr-payroll",
    title: "HR & Payroll",
    guide: "hr-payroll.md",
    length: "30–40 minutes",
    audience: "HR managers, payroll officers, line managers, employees (self-service)",
    coldOpen:
      "Welcome to HR and Payroll — the people hub of Pindah Basa. Employee records, groups, onboarding, payroll, performance, announcements, and timetables in one place.",
    menuItems: [
      { name: "Dashboard", path: "HR → Dashboard", url: "/hr/…" },
      { name: "Users", path: "HR → Users", url: "/hr/…" },
      { name: "User Groups", path: "HR → User Groups", url: "/hr/…" },
      { name: "Payroll / Pay Periods", path: "HR → Payroll", url: "/hr/…" },
      { name: "Onboarding / Offboarding", path: "HR → Onboarding", url: "/hr/…" },
      { name: "Performance", path: "HR → Performance", url: "/hr/performance/users" },
      { name: "Announcements", path: "HR → Announcements", url: "/hr/…" },
      { name: "Timetables", path: "HR → Timetables", url: "/hr/…" },
      { name: "Roles", path: "Organisation → Roles", url: "/organisation/roles/roles" },
    ],
    setupScenes: [
      {
        name: "Roles, periods, groups, performance setup",
        path: "Organisation → Roles; HR → Pay Periods; Groups; Performance Setup",
        say: "Roles gate access. Pay periods must exist before payroll. Groups structure teams. Performance needs scorecards and metrics before tracking.",
        do: [
          "1. Show Organisation Roles briefly.",
          "2. Open Pay Periods.",
          "3. Show a User Group / group type.",
          "4. Open Performance Setup — scorecard outline.",
        ],
      },
    ],
    dailyScenes: [
      {
        name: "HR Dashboard",
        path: "HR → Dashboard",
        say: "Headcount, performance trends, onboarding and offboarding pipelines, birthdays, announcements — optional AI analysis.",
        do: ["1. Point at KPI cards and charts.", "2. Use quick navigation tiles."],
      },
      {
        name: "Employees",
        path: "HR → Users",
        say: "Directory with inline edit, import, invite, and QR where enabled.",
        do: [
          "1. Search an employee.",
          "2. Show Add / Invite / Import.",
          "3. Assign group or role path via More menu.",
        ],
      },
      {
        name: "Onboarding",
        path: "HR → Onboarding",
        say: "Start a checklist template for a new hire — HR, IT, Manager, Finance tasks.",
        do: ["1. Start onboarding for demo user.", "2. Tick one task; show ownership."],
      },
      {
        name: "Payroll run",
        path: "HR → Payroll",
        say: "Create or duplicate payroll records for a pay period — base, bonuses, deductions — then Send Slips.",
        do: [
          "1. Select pay period.",
          "2. Open one payroll record.",
          "3. Show Download Excel/PDF and Send Slips (do not spam real emails).",
        ],
      },
      {
        name: "Performance cycle",
        path: "HR → Performance → Tracking / Reviews",
        say: "Enter metrics, Consolidate, then open Reviews.",
        do: ["1. Tracking — enter a metric.", "2. Mention Consolidate Metrics.", "3. Open Reviews list."],
      },
    ],
    reportScenes: [
      {
        name: "Announcements & exports",
        path: "HR → Announcements; Metric Overseers",
        say: "Publish an announcement; export overseer or review data for leadership packs.",
        do: ["1. Open Announcements list.", "2. Mention bulk email carefully in demos."],
      },
    ],
    journeys: [
      {
        name: "Hire to first payslip",
        steps: [
          "Invite or Add employee → assign role and groups.",
          "Start Onboarding checklist.",
          "Ensure Pay Period exists → create payroll record → Send Slips.",
          "Assign scorecard for ongoing reviews.",
        ],
      },
      {
        name: "Exit",
        steps: ["Start Offboarding → complete asset/access tasks → final pay → Archive."],
      },
    ],
    integrations: [
      "Organisation — roles and security",
      "School — streams, classrooms, timetables",
      "Clinic — departments and schedules",
      "Accounting — payroll journals where configured",
      "Authentication — invites and 2FA",
    ],
    demoChecklist: [
      "Roles configured",
      "At least one pay period",
      "Demo employee with email for invite story",
      "Onboarding template",
      "Performance scorecard (optional but preferred)",
    ],
    related: ["organisation", "authentication", "school", "account-settings"],
    troubleshooting: [
      { snag: "Invite email missing", say: "Check spam or resend the invite.", fix: "HR → Users → resend invite" },
      { snag: "Payslip blocked", say: "Needs a payroll record and self-service permission.", fix: "Permissions + record" },
    ],
  },
  {
    slug: "crm",
    title: "CRM",
    guide: "crm.md",
    length: "20–30 minutes",
    audience: "Sales, BD, customer success, sales managers, marketing",
    coldOpen:
      "Welcome to CRM in Pindah Basa — attract, track, and serve customers through the full sales cycle: leads, pipeline, accounts, activities, cases, and quotes.",
    menuItems: [
      { name: "Dashboard", path: "CRM → Dashboard", url: "/crm/…" },
      { name: "Leads", path: "CRM → Leads", url: "/crm/…" },
      { name: "Opportunities / Pipeline", path: "CRM → Pipeline", url: "/crm/…" },
      { name: "Accounts / Contacts / Customers", path: "CRM → Accounts", url: "/crm/…" },
      { name: "Activities / Cadences", path: "CRM → Activities", url: "/crm/…" },
      { name: "Cases", path: "CRM → Cases", url: "/crm/…" },
      { name: "Quotes", path: "CRM → Quotes", url: "/crm/…" },
      { name: "Reports / Config", path: "CRM → Reports", url: "/crm/…" },
    ],
    setupScenes: [
      {
        name: "Pipeline stages & lead sources",
        path: "CRM → Config",
        say: "Configure pipeline stages and lead sources before a live sales demo so the board tells a clear story.",
        do: ["1. Show Pipeline Stages.", "2. Show Lead Sources."],
      },
    ],
    dailyScenes: [
      {
        name: "Capture & convert a lead",
        path: "CRM → Leads",
        say: "Create a lead with source and owner, then convert when qualified.",
        do: [
          "1. New Lead — name, company, source, notes, owner.",
          "2. Convert to opportunity / account / contact.",
        ],
      },
      {
        name: "Pipeline board",
        path: "CRM → Pipeline",
        say: "Drag deals across stages; keep value and close date honest for forecasting.",
        do: ["1. Open Pipeline board.", "2. Move one opportunity one stage."],
      },
      {
        name: "Activities, cases, quotes",
        path: "CRM → Activities / Cases / Quotes",
        say: "Log calls and tasks, run cadences, resolve cases, send quotes that can flow into Accounting.",
        do: [
          "1. Log an Activity on the deal.",
          "2. Open Cases briefly.",
          "3. Open or create a Quote — mention convert to invoice.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "CRM reports",
        path: "CRM → Reports",
        say: "Conversion, pipeline value, activity volumes, case resolution — for the sales meeting.",
        do: ["1. Open Reports.", "2. Highlight one chart relevant to the demo deal."],
      },
    ],
    journeys: [
      {
        name: "Lead to customer",
        steps: [
          "Create Lead → assign owner.",
          "Convert → Opportunity on Pipeline.",
          "Log Activities / Cadence.",
          "Quote → win → Customer linked to Accounting invoice path.",
        ],
      },
    ],
    integrations: [
      "Accounting — customers and invoices",
      "Insurance — broker/client pipeline",
      "School — parents and admissions follow-up",
    ],
    demoChecklist: [
      "Pipeline stages configured",
      "Lead sources configured",
      "Demo lead/company data",
      "Optional Accounting customer link",
    ],
    related: ["accounting", "insurance", "school"],
  },
  {
    slug: "pharmacy",
    title: "Pharmacy",
    guide: "pharmacy.md",
    length: "30–40 minutes",
    audience: "Pharmacists, dispensary assistants, pharmacy managers, finance",
    coldOpen:
      "Welcome to Pharmacy — dispensary operations on Pindah Basa. Quick Dispense, verification queue, refills, FEFO stock, labels, and payments — sharing patients with Clinic and products with Stock.",
    menuItems: [
      { name: "Dashboard", path: "Pharmacy → Dashboard", url: "/pharmacy/…" },
      { name: "Quick Dispense", path: "Pharmacy → Quick Dispense", url: "/pharmacy/dispense" },
      { name: "Dispense Queue", path: "Pharmacy → Dispense Queue", url: "/pharmacy/…" },
      { name: "Dispensing Records", path: "Pharmacy → Records", url: "/pharmacy/…" },
      { name: "Pending Refills", path: "Pharmacy → Pending Refills", url: "/pharmacy/…" },
      { name: "Patients / Products / Mixtures", path: "Pharmacy → masters", url: "/pharmacy/…" },
      { name: "Dosage Cyphers", path: "Pharmacy → Settings", url: "/pharmacy/…" },
      { name: "Reports", path: "Pharmacy → Reports", url: "/pharmacy/…" },
    ],
    setupScenes: [
      {
        name: "First-time checklist",
        path: "Stock + Pharmacy Settings",
        say: "Locations and tills, medicine stock with batches, dosage cyphers, payment methods, and patient records.",
        do: [
          "1. Confirm location/till.",
          "2. Pharmacy → Dosage Cyphers — OD, BD, TDS…",
          "3. Show a medicine product with stock/expiry.",
        ],
      },
    ],
    dailyScenes: [
      {
        name: "Command Center",
        path: "Pharmacy → Dashboard",
        say: "Today’s dispenses, overdue refills, awaiting verification, low stock, near-expiry batches.",
        do: ["1. Point at each KPI.", "2. Click New Dispense."],
      },
      {
        name: "Quick Dispense",
        path: "Pharmacy → Quick Dispense",
        url: "/pharmacy/dispense",
        say: "Three-column workstation: patient, medicines, payment and labels. Stock deducts FEFO on save.",
        do: [
          "1. Select location.",
          "2. Search patient (P) — show allergy alert if present.",
          "3. Add medicine (M) — dosing with cypher e.g. BD.",
          "4. Attach script if required.",
          "5. Save (Ctrl+S) → Process Sale → Print Labels.",
        ],
      },
      {
        name: "Queue & refills",
        path: "Pharmacy → Dispense Queue / Pending Refills",
        say: "Statuses Dispensed → Verified → Collected → Paid. Refills appear on the pending worklist.",
        do: [
          "1. Verify the dispense; show kanban if available.",
          "2. Open Pending Refills — Process / Reschedule / Cancel.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Five pharmacy reports",
        path: "Pharmacy → Reports",
        say: "Dispensing Summary, Product Movement, Refill Compliance, Expiry Tracking, Patient History.",
        do: ["1. Run Expiry Tracking (90 days).", "2. Open Dispensing Summary for today."],
      },
    ],
    journeys: [
      {
        name: "Walk-in dispense",
        steps: [
          "Patient search → allergy check → lines → save.",
          "Verify → Collect → Process Sale → labels.",
          "Confirm stock drop and sale in Accounting if in scope.",
        ],
      },
    ],
    integrations: [
      "Inventory — FEFO batches and locations",
      "Clinic — shared patients and allergies",
      "Accounting — dispense sales / POS",
      "Pharmacy Delivery + Logistics — home delivery",
    ],
    demoChecklist: [
      "Medicine with batch/expiry at location",
      "Patient with optional allergy",
      "Dosage cyphers seeded",
      "Payment method ready",
      "Pharmacist permission set",
    ],
    related: ["inventory-stock", "clinic-healthcare", "pharmacy-delivery", "accounting"],
    troubleshooting: [
      { snag: "Product not found", say: "No stock at the selected location.", fix: "Change location or receive stock" },
      { snag: "Script warning", say: "Policy wants a prescription attachment.", fix: "Attach script or adjust policy" },
    ],
  },
  {
    slug: "pharmacy-delivery",
    title: "Pharmacy Home Delivery",
    guide: "pharmacy-delivery.md",
    length: "20–30 minutes",
    audience: "Dispensary, dispatch, riders, pharmacy managers",
    coldOpen:
      "Welcome to Pharmacy Home Delivery — from verified dispense to multi-stop trip, proof of delivery, and collection status, using Logistics under the hood.",
    menuItems: [
      { name: "Quick Dispense / Queue", path: "Pharmacy", url: "/pharmacy/dispense" },
      { name: "Trips", path: "Logistics → Trips", url: "/logistics/…" },
      { name: "Command Center", path: "Logistics → Command Center", url: "/logistics/…" },
      { name: "Drivers / Vehicles", path: "Logistics → Drivers", url: "/logistics/…" },
    ],
    setupScenes: [
      {
        name: "Patient address, drivers, POD policy",
        path: "Pharmacy Patients + Logistics masters",
        say: "Patients need phone and delivery address. Drivers and vehicles must exist. Agree OTP, signature, or photo POD.",
        do: ["1. Open patient with address.", "2. Show a Driver and Vehicle.", "3. State POD method for the demo."],
      },
    ],
    dailyScenes: [
      {
        name: "Dispense & verify for dispatch",
        path: "Pharmacy → Quick Dispense → Queue",
        say: "Never load a trip before the dispense is verified and set aside.",
        do: ["1. Complete dispense.", "2. Verify in queue.", "3. Note special handling (Fridge/Urgent)."],
      },
      {
        name: "Plan & dispatch trip",
        path: "Logistics → Trips",
        say: "Create trip: origin pharmacy, driver, stops, tags. Smart allocate if available, then dispatch.",
        do: ["1. New trip with two stops if possible.", "2. Assign driver/vehicle.", "3. Dispatch."],
      },
      {
        name: "POD & Command Center",
        path: "Logistics → Command Center / rider flow",
        say: "Rider marks Arrived → captures POD → Delivered or Failed. Monitor live on Command Center; mark Collected after success.",
        do: [
          "1. Show Command Center map.",
          "2. Simulate or show stop completion + POD fields.",
          "3. Failed path: reason → return stock → reschedule.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Delivery KPIs",
        path: "Logistics / Pharmacy dashboards",
        say: "On-time rate, completion, proof capture, time per stop, driver scorecards.",
        do: ["1. Point at delivery KPIs available in the demo org."],
      },
    ],
    journeys: [
      {
        name: "Order to doorstep",
        steps: [
          "Dispense & Verify.",
          "Create multi-stop trip with handling tags.",
          "Dispatch → POD → Delivered.",
          "Mark Collected; reconcile payment path.",
        ],
      },
    ],
    integrations: [
      "Pharmacy — dispense/verify/stock",
      "Logistics — trips and map",
      "Clinic — shared patients",
      "Accounting — pay at dispense or delivery",
    ],
    demoChecklist: [
      "Verified dispense ready",
      "Driver + vehicle",
      "Patient phone + address",
      "POD method decided",
    ],
    related: ["pharmacy", "logistics", "inventory-stock"],
    troubleshooting: [
      { snag: "OTP fails", say: "Regenerate OTP or fall back to signature/photo.", fix: "POD policy fallback" },
      { snag: "Fridge too long", say: "Fail the stop, return, assess viability.", fix: "Failed delivery workflow" },
    ],
  },
  {
    slug: "clinic-healthcare",
    title: "Healthcare (Clinic)",
    guide: "clinic-healthcare.md",
    length: "25–35 minutes",
    audience: "Doctors, nurses, reception, lab, billing coordinators",
    coldOpen:
      "Welcome to Healthcare Clinic on Pindah Basa — appointments, patients, EMR encounters, lab, teleconsult, and claims for outpatient-focused facilities.",
    menuItems: [
      { name: "Dashboard", path: "Clinic → Dashboard", url: "/clinic/dashboard" },
      { name: "Patients", path: "Clinic → Patients", url: "/clinic/patients" },
      { name: "Appointments / Waitlist", path: "Clinic → Appointments", url: "/clinic/appointments/waitlist" },
      { name: "My Queue / Encounters", path: "Clinic → OPD", url: "/clinic/outpatient/my-queue" },
      { name: "Lab Orders / Samples", path: "Clinic → Lab", url: "/clinic/…" },
      { name: "Insurance Claims", path: "Clinic → Billing", url: "/clinic/billing/insurance-claims" },
      { name: "Teleconsult / Schedules / Consents", path: "Clinic → …", url: "/clinic/…" },
      { name: "Admissions / Wards / OR (facility-dependent)", path: "Clinic → IPD/Surgery", url: "/clinic/…" },
    ],
    setupScenes: [
      {
        name: "Facility type & clinical masters",
        path: "Organisation + Clinic Admin",
        say: "Facility type drives which menus appear. Set doctor schedules, consent templates, and lab catalogue before go-live.",
        do: [
          "1. Mention healthcare_facility_type.",
          "2. Open Doctor Schedules.",
          "3. Glance lab test catalog / ICD-CPT if available.",
        ],
      },
    ],
    dailyScenes: [
      {
        name: "Register & book",
        path: "Clinic → Patients / Appointments",
        say: "Register the patient, book or waitlist, check in on arrival.",
        do: ["1. Add/find patient.", "2. Book appointment → mark Arrived."],
      },
      {
        name: "Encounter",
        path: "Clinic → My Queue → Encounter",
        say: "Start encounter — SOAP notes, ICD-10, orders, prescriptions.",
        do: [
          "1. My Queue → Start.",
          "2. Document SOAP briefly.",
          "3. Add diagnosis; create lab order; write Rx.",
        ],
      },
      {
        name: "Lab & claims",
        path: "Clinic → Lab / Insurance Claims",
        say: "Collect samples, track, post results to chart. Draft medical-aid claims separately from the Insurance broker module.",
        do: ["1. Open lab order / sample tracking.", "2. Open Insurance Claims list."],
      },
    ],
    reportScenes: [
      {
        name: "Clinic dashboard & reports",
        path: "Clinic → Dashboard / Reports",
        say: "Utilisation, volumes, and financial snapshots for the facility.",
        do: ["1. Return to Dashboard KPIs.", "2. Open Reports if enabled."],
      },
    ],
    journeys: [
      {
        name: "OPD visit",
        steps: [
          "Register → appointment → check-in.",
          "Encounter → lab → Rx.",
          "Pharmacy dispense (separate module).",
          "Invoice / medical-aid claim as applicable.",
        ],
      },
    ],
    integrations: [
      "Pharmacy — shared patients, Rx fulfilment",
      "Accounting — invoices and payments",
      "Inventory — meds and supplies",
      "HR — doctors and departments",
      "HMS guide — fuller hospital story",
    ],
    demoChecklist: [
      "Facility type set",
      "Doctor user flagged",
      "Patient demographics ready",
      "Lab test defined (optional)",
      "Pharmacy module if showing Rx fulfilment",
    ],
    related: ["hms", "pharmacy", "accounting", "hr-payroll"],
    troubleshooting: [
      {
        snag: "Missing IPD/OR menus",
        say: "Facility type is clinic-only.",
        fix: "Use hospital/surgery type or switch to HMS script",
      },
    ],
  },
  {
    slug: "hms",
    title: "Hospital Management System (HMS)",
    guide: "hms.md",
    length: "45–60 minutes",
    audience: "Hospital admins, reception, clinicians, ward/theatre, lab, billing, pharmacy",
    coldOpen:
      "Welcome to Hospital Management on Pindah Basa — from front desk through OPD, IPD, lab, theatre-ready workflows, medical-aid claims, and the embedded Pharmacy module — one patient, one bill path.",
    menuItems: [
      { name: "Hospital Dashboard", path: "Hospital → Dashboard", url: "/clinic/dashboard" },
      { name: "Patients / Appointments / Waitlist", path: "Front Desk", url: "/clinic/patients" },
      { name: "My Queue / EMR / Teleconsult / Consents", path: "OPD", url: "/clinic/outpatient/my-queue" },
      { name: "Admissions / Wards & Beds", path: "IPD", url: "/clinic/…" },
      { name: "Operating Rooms", path: "Surgery", url: "/clinic/surgery/operating-rooms" },
      { name: "Lab Orders / Samples", path: "Lab", url: "/clinic/…" },
      { name: "Invoices / Insurance Claims", path: "Billing", url: "/clinic/billing/insurance-claims" },
      { name: "Pharmacy (full)", path: "Pharmacy menu", url: "/pharmacy/…" },
      { name: "Master Data / Schedules", path: "Admin", url: "/clinic/admin/*" },
    ],
    setupScenes: [
      {
        name: "Activate vertical stack",
        path: "Organisation → Modules",
        say: "Turn on Hospital, Pharmacy, Accounting, Inventory. Set facility type. Seed ICD-10/CPT, lab defs, medical aid societies, meds, cyphers, roles.",
        do: [
          "1. Modules list — Hospital + Pharmacy + Accounting + Stock.",
          "2. Mention clinic_is_doctor on clinician users.",
          "3. Glance Master Data admin screens.",
        ],
      },
    ],
    dailyScenes: [
      {
        name: "Front desk to OPD",
        path: "Patients → Appointments → My Queue",
        say: "Register, book, check-in, start encounter with SOAP, coding, labs, and Rx.",
        do: [
          "1. Add Patient / Book Appointment from context menu if available.",
          "2. Check-in → My Queue → Start encounter.",
          "3. ICD-10 + lab order + prescription.",
        ],
      },
      {
        name: "IPD path",
        path: "Admissions → Wards & Beds",
        say: "Admit, assign bed, care through stay, discharge into billing/claims.",
        do: ["1. Create admission.", "2. Show ward board / bed occupy.", "3. Narrate discharge → invoice/claim."],
      },
      {
        name: "Pharmacy inside the hospital",
        path: "Pharmacy → Quick Dispense",
        say: "Same Pharmacy module — search hospital patient, FEFO dispense, verify, collect, pay. Prescriptions do not always auto-push; search the patient.",
        do: ["1. Dispense for the encounter patient.", "2. Verify → pay."],
      },
    ],
    reportScenes: [
      {
        name: "Command Center & pharmacy reports",
        path: "Hospital Dashboard + Pharmacy Reports",
        say: "Operational KPIs for the facility; pharmacy expiry and dispensing summaries for the dispensary.",
        do: ["1. Hospital Dashboard tiles.", "2. Pharmacy Expiry Tracking."],
      },
    ],
    journeys: [
      {
        name: "Full OPD",
        steps: [
          "Register → appointment → arrived.",
          "Encounter → lab → results on chart.",
          "Rx → Pharmacy dispense → payment.",
          "Optional medical-aid claim.",
        ],
      },
      {
        name: "IPD + claim",
        steps: ["Admit → bed → (surgery narrate if UI limited) → discharge → invoice/claim."],
      },
    ],
    integrations: [
      "Patient = customer; Rx/dispense = invoice modes",
      "Inventory batches; Accounting journals",
      "HR departments and doctor schedules",
      "Distinct from Insurance brokerage module",
    ],
    demoChecklist: [
      "Hospital + Pharmacy + Stock + Accounting on",
      "Facility type hospital/multi-specialty",
      "Doctor user + ward/bed",
      "Meds in stock",
      "Medical aid society (for claims demo)",
    ],
    related: ["clinic-healthcare", "pharmacy", "inventory-stock", "accounting", "hr-payroll"],
    troubleshooting: [
      {
        snag: "Menus missing",
        say: "Facility type, module flag, or role permission.",
        fix: "Organisation Modules + Roles + facility type",
      },
      {
        snag: "Surgery UI limited",
        say: "Some theatre screens may still be API-first — narrate the workflow.",
        fix: "Use OPD/IPD/Pharmacy for live clicks",
      },
    ],
  },
  {
    slug: "school",
    title: "School Management (Frame)",
    guide: "school.md",
    length: "35–45 minutes",
    audience: "Head, deputy, registrar, teachers, students, IT admin",
    coldOpen:
      "Welcome to Frame — School Management on Pindah Basa. Learners, stages, subjects, assessments, marks, report cards, and attendance for Zimbabwe primary and secondary structures — connected to HR, Accounting fees, and CRM parents.",
    menuItems: [
      { name: "Dashboard", path: "Frame → Dashboard", url: "/frame/…" },
      { name: "Students / Staff", path: "Frame → Students / Staff", url: "/frame/…" },
      { name: "Stages / Subjects / Grading", path: "Frame → Grading", url: "/frame/…" },
      { name: "Assessments / Mark sheets", path: "Frame → Assessments / Reports", url: "/frame/…" },
      { name: "Report Cards", path: "Frame → Reports", url: "/frame/…" },
      { name: "Attendance", path: "Frame → Attendance", url: "/frame/…" },
      { name: "E-Learning", path: "Frame → E-Learning", url: "/frame/…" },
      { name: "Periods / School settings", path: "Organisation", url: "/organisation/…" },
    ],
    setupScenes: [
      {
        name: "Term, stages, subjects, grading",
        path: "Organisation → Periods; Frame → Stages / Subjects / Grading System",
        say: "Create the academic period, stage and classroom tree, subjects, then grading scales per stream — ZIMSEC versus Cambridge can be separate groups.",
        do: [
          "1. Show period e.g. 2026 Term 1.",
          "2. Stages + classrooms.",
          "3. Subjects catalogue.",
          "4. Assign grading system to a stream.",
        ],
      },
      {
        name: "Students & teachers",
        path: "Frame → Students; HR → Users",
        say: "Add students with Form/Classroom. Teachers are HR users. Student usernames use the stf prefix and Student role only.",
        do: ["1. Open a student profile.", "2. Show Staff link into HR.", "3. Mention stf username rule."],
      },
    ],
    dailyScenes: [
      {
        name: "Attendance",
        path: "Frame → Attendance Registers",
        say: "Mark Present, Absent, Late — Mark All Present for speed.",
        do: ["1. Open today’s register.", "2. Mark a few statuses."],
      },
      {
        name: "Assessment & marks",
        path: "Frame → Assessments → User Scores",
        say: "Create assessment, add questions, enter marks or let students write online, weight mark sheets, Excel import/export.",
        do: [
          "1. Open an assessment.",
          "2. Show mark sheet weights.",
          "3. Mention Sync Marks before report cards.",
        ],
      },
      {
        name: "Report cards",
        path: "Frame → Reports",
        say: "Select stream, period, assessments, weights. Test Mode for one student. Sync Marks → Refresh Grades → Generate Remarks → comments → Class PDF.",
        do: [
          "1. Open Generate Reports.",
          "2. Prefer Test Mode in recording.",
          "3. Show PDF with stamp if configured.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Dashboards & attendance report",
        path: "Frame → Dashboard / Attendance Report",
        say: "Filter enrolment and performance; run attendance report for the period.",
        do: ["1. Dashboard filters: period/stage/class/subject.", "2. Attendance Report."],
      },
    ],
    journeys: [
      {
        name: "Term go-live",
        steps: [
          "Period → stages → subjects → grading.",
          "Enrol students; link teachers.",
          "Attendance live.",
          "Pilot assessments → marks → Test Mode report card → bulk generate.",
        ],
      },
    ],
    integrations: [
      "Organisation — periods, stamps, branding",
      "HR — staff, timetables, performance",
      "Accounting — fees and tuckshop",
      "CRM — parents/admissions",
      "Logistics — buses",
    ],
    demoChecklist: [
      "Academic period open",
      "Stage + classroom + subjects",
      "Grading assigned to stream",
      "Students enrolled",
      "Assessment with marks for report demo",
      "School stamp in Organisation settings (for PDF)",
    ],
    related: ["organisation", "hr-payroll", "accounting", "crm", "logistics"],
    troubleshooting: [
      {
        snag: "Student missing from assessment",
        say: "Form/Stage or Classroom mismatch.",
        fix: "Fix enrolment fields",
      },
      {
        snag: "Wrong grade letters",
        say: "Grading group on stream — Refresh Grades.",
        fix: "Assign grading + refresh",
      },
      { snag: "Username rejected", say: "Student usernames must start with stf.", fix: "Rename username" },
    ],
  },
  {
    slug: "insurance",
    title: "Insurance",
    guide: "insurance.md",
    length: "40–50 minutes",
    audience: "Brokers, underwriters, claims, compliance, finance, executives",
    coldOpen:
      "Welcome to Insurance on Pindah Basa — submissions to quotes, placements, policies, renewals, claims, reinsurance, client money, and AI-assisted portfolio insights for brokers and insurers.",
    menuItems: [
      { name: "Command Center / Insights", path: "Insurance → Dashboard", url: "/insurance/…" },
      { name: "Submissions", path: "Insurance → Submissions", url: "/insurance/…" },
      { name: "Quotes / Compare / AI Quote", path: "Insurance → Quotes", url: "/insurance/…" },
      { name: "Placements / Policies / Endorsements / Renewals", path: "Insurance → Policies", url: "/insurance/…" },
      { name: "Claims FNOL", path: "Insurance → Claims", url: "/insurance/…" },
      { name: "Reinsurance", path: "Insurance → Reinsurance", url: "/insurance/…" },
      { name: "Client Money / Commissions", path: "Insurance → Finance", url: "/insurance/…" },
      { name: "Workflows / Products / Reports", path: "Insurance → Config/Reports", url: "/insurance/…" },
    ],
    setupScenes: [
      {
        name: "Products, workflows, portals",
        path: "Insurance → Products / Workflows / Rules",
        say: "Activate Insurance module and roles. Configure products, workflows, rules, optional broker/client portals.",
        do: ["1. Products catalogue.", "2. Workflows/Rules glance.", "3. Dashboard pipeline empty-state vs live."],
      },
    ],
    dailyScenes: [
      {
        name: "Submission to quote",
        path: "Insurance → Submissions → Quotes",
        say: "New submission with risk items and documents; AI Quote where permitted; save and compare quotes.",
        do: [
          "1. New Submission.",
          "2. Attach doc / risk item.",
          "3. AI Quote or manual quote → Save.",
          "4. Compare Quotes.",
        ],
      },
      {
        name: "Placement & policy",
        path: "Insurance → Placements → Policies",
        say: "Place the risk, issue the policy, handle endorsements and renewals with AI Renewal Strategy when useful.",
        do: ["1. New Placement from winning quote.", "2. Issue Policy.", "3. Open Renewals queue."],
      },
      {
        name: "Claims & reinsurance",
        path: "Insurance → Claims / Reinsurance",
        say: "File FNOL, triage with AI, set reserves and payments. Maintain treaties, layers, allocations.",
        do: [
          "1. File FNOL on a demo policy.",
          "2. Show reserve/payment fields.",
          "3. Open a reinsurance contract briefly.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "AI analytics & client money",
        path: "Insurance → Reports / Client Money",
        say: "Executive, premium, claims, broker performance AI reports. Client money and commission statements for finance.",
        do: [
          "1. Run or open one AI report (respect permissions).",
          "2. Open Commissions / Statements briefly.",
        ],
      },
    ],
    journeys: [
      {
        name: "New business",
        steps: ["Submission → Quote (AI) → Compare → Placement → Issue Policy."],
      },
      {
        name: "Claim",
        steps: ["FNOL → AI Triage → reserve → payment → close."],
      },
    ],
    integrations: [
      "CRM — brokers/clients",
      "Accounting — premiums and commissions",
      "Documents — policy and claim files",
      "Analyst — natural-language portfolio questions",
      "Not the same as HMS medical-aid claims",
    ],
    demoChecklist: [
      "Insurance module + roles",
      "Product configured",
      "Demo submission/policy",
      "Documents storage available",
      "AI features permitted for presenter role",
    ],
    related: ["crm", "accounting", "documents", "analyst"],
  },
  {
    slug: "logistics",
    title: "Logistics",
    guide: "logistics.md",
    length: "20–30 minutes",
    audience: "Dispatchers, drivers, fleet managers, customer service",
    coldOpen:
      "Welcome to Logistics — drivers, vehicles, clients, trips, and a live Command Center map for deliveries, school transport, and distribution.",
    menuItems: [
      { name: "Dashboard", path: "Logistics → Dashboard", url: "/logistics/…" },
      { name: "Drivers", path: "Logistics → Drivers", url: "/logistics/…" },
      { name: "Vehicles", path: "Logistics → Vehicles", url: "/logistics/…" },
      { name: "Clients", path: "Logistics → Clients", url: "/logistics/…" },
      { name: "Trips", path: "Logistics → Trips", url: "/logistics/…" },
      { name: "Command Center", path: "Logistics → Command Center", url: "/logistics/…" },
    ],
    setupScenes: [
      {
        name: "Fleet masters",
        path: "Drivers → Vehicles → Clients",
        say: "Register drivers, vehicles, and clients before dispatching trips.",
        do: ["1. Open a Driver.", "2. Open a Vehicle.", "3. Open a Client with addresses."],
      },
    ],
    dailyScenes: [
      {
        name: "Create & dispatch trip",
        path: "Logistics → Trips",
        say: "Build stops, assign driver and vehicle, dispatch, update stop statuses.",
        do: [
          "1. New Trip — origin, stops, assignee.",
          "2. Dispatch.",
          "3. Mark a stop arrived/complete.",
        ],
      },
      {
        name: "Command Center",
        path: "Logistics → Command Center",
        say: "Live map for active deliveries — reassign when something slips.",
        do: ["1. Show active trips on map.", "2. Open one trip for ETA/GPS detail."],
      },
    ],
    reportScenes: [
      {
        name: "Utilisation dashboard",
        path: "Logistics → Dashboard",
        say: "Active trips and fleet utilisation at a glance.",
        do: ["1. Point at dashboard KPIs."],
      },
    ],
    journeys: [
      {
        name: "Plan to complete",
        steps: ["Masters ready → Create trip → Dispatch → Monitor Command Center → Complete stops."],
      },
    ],
    integrations: [
      "Pharmacy Home Delivery",
      "School transport use cases",
      "HR for driver performance where used",
    ],
    demoChecklist: ["Driver", "Vehicle", "Client with geo/address", "At least one trip to show on map"],
    related: ["pharmacy-delivery", "school", "crm"],
  },
  {
    slug: "projects",
    title: "Projects",
    guide: "projects.md",
    length: "15–25 minutes",
    audience: "Project managers, field service, operations",
    coldOpen:
      "Welcome to Projects — plan work, track issues, and run job cards for workshop or field service on Pindah Basa.",
    menuItems: [
      { name: "Dashboard", path: "Projects → Dashboard", url: "/projects/…" },
      { name: "All Projects", path: "Projects → All Projects", url: "/projects/…" },
      { name: "Job Cards", path: "Projects → Job Cards", url: "/projects/…" },
    ],
    setupScenes: [
      {
        name: "Create a project",
        path: "Projects → All Projects",
        say: "Name, dates, owner, team, milestones — status Planned to In Progress to Complete.",
        do: ["1. Create or open a project.", "2. Show team and milestones."],
      },
    ],
    dailyScenes: [
      {
        name: "Issues & job cards",
        path: "Project detail / Job Cards",
        say: "Track blockers as issues. Job cards capture customer, location, parts/labour lines, assigned technician.",
        do: [
          "1. Add or close an Issue.",
          "2. Create/open Job Card — lines + assignee.",
          "3. Complete job card when done.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Projects dashboard",
        path: "Projects → Dashboard",
        say: "Active projects and open job cards — the operational board.",
        do: ["1. Show open work counts.", "2. Drill into one project."],
      },
    ],
    journeys: [
      {
        name: "Field job",
        steps: [
          "Create project or standalone job card.",
          "Assign technician + parts/labour.",
          "Log issues if blocked.",
          "Complete card; optional Accounting expense link via job.",
        ],
      },
    ],
    integrations: [
      "Documents on project",
      "Accounting Record Expense can link job cards",
      "Frame assessments engine shares project primitives internally",
    ],
    demoChecklist: ["Project with owner", "Job card customer", "Optional parts products in Stock"],
    related: ["documents", "accounting", "assets"],
  },
  {
    slug: "assets",
    title: "Asset Management",
    guide: "assets.md",
    length: "10–15 minutes",
    audience: "IT, facilities, finance, department managers",
    coldOpen:
      "Welcome to Asset Management — register laptops, vehicles, furniture, and equipment; know who has what and where it is.",
    menuItems: [
      { name: "Asset register", path: "Assets", url: "/assets/…" },
      { name: "Create / Assign / History", path: "Assets → detail", url: "/assets/…" },
    ],
    setupScenes: [
      {
        name: "Register assets",
        path: "Assets → Add",
        say: "Description, serial, purchase date and value, category, location.",
        do: ["1. Add or open an asset.", "2. Show key register fields."],
      },
    ],
    dailyScenes: [
      {
        name: "Assign & return",
        path: "Asset detail",
        say: "Assign to employee or department; record returns; keep history for audits.",
        do: ["1. Assign to a user.", "2. Show history timeline.", "3. Filter register for audit/maintenance."],
      },
    ],
    reportScenes: [
      {
        name: "Register export",
        path: "Assets list",
        say: "Filter and export the register for audits.",
        do: ["1. Apply filters.", "2. Export/download if available."],
      },
    ],
    journeys: [
      { name: "Device lifecycle", steps: ["Register → assign → return on offboarding → audit history."] },
    ],
    integrations: ["HR employees and offboarding", "Mobile Scanner", "School IT devices"],
    demoChecklist: ["Few assets with serials", "Employee to assign to"],
    related: ["hr-payroll", "mobile-scanner", "organisation"],
  },
  {
    slug: "agriculture",
    title: "Agriculture & Feed",
    guide: "agriculture.md",
    length: "20–30 minutes",
    audience: "Feed formulators, nutritionists, production planners",
    coldOpen:
      "Welcome to Agriculture and Feed — design animal feed formulas from nutrients and raw materials, tied into Inventory for materials and costing.",
    menuItems: [
      { name: "Dashboard", path: "Agriculture → Dashboard", url: "/agriculture/…" },
      { name: "Nutrients", path: "Agriculture → Nutrients", url: "/agriculture/…" },
      { name: "Raw Materials", path: "Agriculture → Raw Materials", url: "/agriculture/…" },
      { name: "Nutrient Matrix", path: "Agriculture → Nutrient Matrix", url: "/agriculture/…" },
      { name: "Feed Formulas", path: "Agriculture → Feed Formulas", url: "/agriculture/…" },
      { name: "Setup", path: "Agriculture → Setup", url: "/agriculture/…" },
    ],
    setupScenes: [
      {
        name: "Setup → nutrients → materials → matrix",
        path: "Agriculture → Setup / Nutrients / Raw Materials / Matrix",
        say: "Define units and defaults, nutrient catalogue, raw materials, then fill the nutrient matrix accurately — bad matrix means bad formulas.",
        do: [
          "1. Setup defaults.",
          "2. Show Nutrients list.",
          "3. Raw Materials row.",
          "4. Open Nutrient Matrix cells for one material.",
        ],
      },
    ],
    dailyScenes: [
      {
        name: "Design a feed formula",
        path: "Agriculture → Feed Formulas",
        say: "Create formula, add ingredients and percentages, compare nutrients to targets, optimise if available, save for production.",
        do: [
          "1. New/open formula.",
          "2. Add ingredients.",
          "3. Review nutrient totals versus targets.",
          "4. Save.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Agriculture dashboard",
        path: "Agriculture → Dashboard",
        say: "Active formulas and material usage overview.",
        do: ["1. Point at dashboard tiles."],
      },
    ],
    journeys: [
      {
        name: "Formula to production readiness",
        steps: [
          "Complete nutrient matrix.",
          "Design formula to targets.",
          "Review cost/nutrition balance.",
          "Approve for production; materials via Stock/Procurement.",
        ],
      },
    ],
    integrations: ["Inventory raw materials", "Procurement purchasing", "Accounting costing"],
    demoChecklist: ["Nutrients seeded", "Raw materials with matrix values", "One target formula"],
    related: ["inventory-stock", "procurement", "accounting"],
  },
  {
    slug: "organisation",
    title: "Organisation",
    guide: "organisation.md",
    length: "15–25 minutes",
    audience: "Owners, system admins, IT, finance leads",
    coldOpen:
      "Welcome to Organisation settings — how your company appears and operates in Pindah Basa: branding, modules, users, roles, billing, periods, emails, and security.",
    menuItems: [
      { name: "General", path: "Organisation → General", url: "/organisation/…" },
      { name: "Modules", path: "Organisation → Modules", url: "/organisation/…" },
      { name: "Users / Roles", path: "Organisation → Users / Roles", url: "/organisation/…" },
      { name: "Apps / Sales & Inventory / Documents", path: "Organisation → tabs", url: "/organisation/…" },
      { name: "Billing / Periods", path: "Organisation → Billing / Periods", url: "/organisation/…" },
      { name: "Emails", path: "Organisation → Emails", url: "/organisation/…" },
      { name: "Security", path: "Organisation → Security", url: "/organisation/…" },
    ],
    setupScenes: [
      {
        name: "Profile & modules",
        path: "Organisation → General → Modules",
        say: "Set name, logo, contacts, regional options. Activate only the modules you need — they appear in the sidebar after save and permission refresh.",
        do: ["1. General tab fields.", "2. Modules toggles — save.", "3. Note users may Refresh permissions."],
      },
      {
        name: "Users, roles, security",
        path: "Organisation → Roles / Users / Security",
        say: "Define roles, invite users, enforce password and 2FA policies.",
        do: ["1. Open a Role permissions matrix briefly.", "2. Users list.", "3. Security policies."],
      },
    ],
    dailyScenes: [
      {
        name: "Periods & billing",
        path: "Organisation → Periods / Billing",
        say: "Periods drive school and accounting windows. Billing shows subscription status.",
        do: ["1. Open Periods.", "2. Open Billing overview."],
      },
      {
        name: "Email templates",
        path: "Organisation → Emails",
        say: "Templates for invites, documents, and operational mail.",
        do: ["1. Open one template preview."],
      },
    ],
    reportScenes: [],
    journeys: [
      {
        name: "New org day-one",
        steps: [
          "General branding.",
          "Activate modules.",
          "Roles → invite users → refresh permissions.",
          "Periods + security + email templates.",
        ],
      },
    ],
    integrations: ["Foundation for every module", "HR user overlap", "Authentication / 2FA"],
    demoChecklist: ["Admin login", "Safe to toggle a non-critical module or show only", "Demo role to display"],
    related: ["authentication", "account-settings", "core-platform", "hr-payroll"],
    troubleshooting: [
      {
        snag: "Module missing in sidebar",
        say: "Either the module is off or the role lacks access.",
        fix: "Modules tab + Roles + Refresh permissions",
      },
    ],
  },
  {
    slug: "authentication",
    title: "Authentication & Security",
    guide: "authentication.md",
    length: "10–15 minutes",
    audience: "All users; admins configuring security; new staff on invites",
    coldOpen:
      "Welcome to Authentication and Security — sign-in, registration, password reset, invites, two-factor authentication, and role-based access after login.",
    menuItems: [
      { name: "Login", path: "Org URL → Login", url: "/login" },
      { name: "Register / Reset / Invite", path: "Auth flows", url: "/…" },
      { name: "2FA Setup / Verify", path: "Two-factor screens", url: "/…" },
      { name: "Preview as Role", path: "Profile → Preview as Role", url: "/…" },
    ],
    setupScenes: [
      {
        name: "Org security policy",
        path: "Organisation → Security",
        say: "Admins decide password rules and whether 2FA is required.",
        do: ["1. Show require-2FA / password policy toggles."],
      },
    ],
    dailyScenes: [
      {
        name: "Login & 2FA",
        path: "Login",
        say: "Sign in with email and password; enter authenticator code when prompted.",
        do: ["1. Login.", "2. 2FA verify if enabled.", "3. Land on Dashboard."],
      },
      {
        name: "Invite & reset",
        path: "Invite link / Password Reset",
        say: "Invited users set a password from the email link. Forgot password uses the reset email flow.",
        do: [
          "1. Narrate or complete invite acceptance on a test user.",
          "2. Show Forgot password screen (do not abuse real inboxes).",
        ],
      },
      {
        name: "Preview as Role",
        path: "Profile → Preview as Role",
        say: "Admins can preview menus as another role before go-live — invaluable for UAT.",
        do: ["1. Preview as a restricted role.", "2. Exit preview."],
      },
    ],
    reportScenes: [],
    journeys: [
      {
        name: "New user onboarding",
        steps: ["Admin invites → user sets password → optional 2FA enroll → role-gated menus."],
      },
    ],
    integrations: ["Organisation Security", "HR Invite Users", "Account Settings personal 2FA"],
    demoChecklist: ["Test user inbox or disposable", "Authenticator app for 2FA demo", "Admin with Preview as Role"],
    related: ["organisation", "account-settings", "hr-payroll"],
    troubleshooting: [
      { snag: "Not authorized", say: "Role or modules — not a bad password.", fix: "Organisation Roles/Modules" },
      { snag: "Email missing", say: "Check spam; resend invite/reset.", fix: "Resend from HR/Organisation" },
    ],
  },
  {
    slug: "account-settings",
    title: "Account Settings",
    guide: "account-settings.md",
    length: "5–10 minutes",
    audience: "Every signed-in user",
    coldOpen:
      "Account Settings is your personal corner — profile, password, theme, and personal security options — separate from organisation-wide policies.",
    menuItems: [
      { name: "Settings", path: "Avatar → Settings", url: "/settings/…" },
    ],
    setupScenes: [],
    dailyScenes: [
      {
        name: "Profile & password",
        path: "Settings",
        say: "Update name, contact, photo. Change password with current plus new twice.",
        do: ["1. Edit profile fields → Save.", "2. Show password change form (do not reveal real passwords on camera)."],
      },
      {
        name: "Preferences & personal 2FA",
        path: "Settings → Preferences / Security",
        say: "Theme and display preferences. Personal 2FA or devices where the organisation allows.",
        do: ["1. Toggle theme if safe.", "2. Open personal security section."],
      },
    ],
    reportScenes: [],
    journeys: [
      { name: "Self-service hygiene", steps: ["Update profile photo → change password → enable 2FA if offered."] },
    ],
    integrations: ["Authentication", "Organisation Security (org policy wins)"],
    demoChecklist: ["Presenter own test account"],
    related: ["authentication", "organisation"],
  },
  {
    slug: "dashboard",
    title: "Dashboard",
    guide: "dashboard.md",
    length: "5–10 minutes",
    audience: "Executives, managers, any user after sign-in",
    coldOpen:
      "The Dashboard is home after sign-in — cross-module summaries and shortcuts based on what your organisation activated and what your role can see.",
    menuItems: [
      { name: "Home / Dashboard", path: "Sidebar → Dashboard", url: "/" },
    ],
    setupScenes: [
      {
        name: "What appears depends on modules & roles",
        path: "Organisation → Modules + Roles",
        say: "Missing tiles usually mean a module is off or the role lacks permission — not a broken dashboard.",
        do: ["1. Narrate with sidebar modules visible.", "2. Optional: Preview as Role to contrast."],
      },
    ],
    dailyScenes: [
      {
        name: "Morning scan",
        path: "Dashboard",
        say: "Scan KPIs for your areas — finance, stock, HR, school, CRM, logistics, insurance, agriculture, projects — then click through exceptions.",
        do: [
          "1. Pan available sections.",
          "2. Click one tile into a detail screen.",
          "3. Breadcrumb Home back.",
        ],
      },
    ],
    reportScenes: [],
    journeys: [
      { name: "Exception drill-down", steps: ["Open Dashboard → click warning/KPI → act on detail → return Home."] },
    ],
    integrations: ["Surfaces all activated modules the user can access"],
    demoChecklist: ["Org with several modules on", "Role that sees more than one section"],
    related: ["core-platform", "organisation", "accounting", "inventory-stock"],
  },
  {
    slug: "core-platform",
    title: "Core Platform",
    guide: "core-platform.md",
    length: "10–15 minutes",
    audience: "Owners, team leads, any logged-in user",
    coldOpen:
      "The Core Platform is the shell of Pindah Basa — navigation, branding, module access, profile menu, Help, and Analyst — the frame every industry module sits inside.",
    menuItems: [
      { name: "Sidebar + search", path: "Left nav", url: "—" },
      { name: "Breadcrumbs", path: "Top", url: "—" },
      { name: "Header actions", path: "Refresh / Maximise / Help / Analyst / Account", url: "—" },
      { name: "Organisation Modules", path: "Organisation → Modules", url: "/organisation/…" },
      { name: "Profile menu", path: "Avatar", url: "—" },
    ],
    setupScenes: [
      {
        name: "Branding & modules",
        path: "Organisation",
        say: "Confirm organisation name and logo. Activate modules your subscription includes.",
        do: ["1. Point at branded header/sidebar.", "2. Organisation → Modules."],
      },
    ],
    dailyScenes: [
      {
        name: "Navigate like a power user",
        path: "Sidebar / Ctrl+K / Help / Analyst",
        say: "Search the sidebar, use Ctrl+K, open Help without leaving the page, ask Analyst, refresh permissions after role changes.",
        do: [
          "1. Ctrl+K → jump to a screen.",
          "2. Open Help panel.",
          "3. Open Analyst panel.",
          "4. Profile → Refresh permissions.",
        ],
      },
    ],
    reportScenes: [],
    journeys: [
      {
        name: "First hour in the product",
        steps: ["Sign in → Dashboard → Organisation modules → Profile settings → Help → open first business module."],
      },
    ],
    integrations: ["Foundation for every module; Angular UI on Operations API"],
    demoChecklist: ["Branded demo org", "Help content available", "Analyst enabled if showing it"],
    related: ["dashboard", "organisation", "guides-help", "analyst", "authentication"],
  },
  {
    slug: "documents",
    title: "Documents",
    guide: "documents.md",
    length: "10–15 minutes",
    audience: "All staff; admins managing templates",
    coldOpen:
      "Documents is the shared library — folders, upload and download, templates where supported, and attachments that also appear on insurance, projects, and other records.",
    menuItems: [
      { name: "Documents library", path: "Documents", url: "/documents/…" },
      { name: "Folders / Search", path: "Documents → tree", url: "/documents/…" },
    ],
    setupScenes: [
      {
        name: "Folder structure",
        path: "Documents",
        say: "Create a sensible hierarchy — department, year, project — and permissions if used.",
        do: ["1. Create or open folders.", "2. Explain permission visibility."],
      },
    ],
    dailyScenes: [
      {
        name: "Upload & find",
        path: "Documents",
        say: "Upload files, preview, download, create from template when available. Search by name.",
        do: ["1. Upload a harmless demo PDF.", "2. Search for it.", "3. Open from a linked record if available."],
      },
    ],
    reportScenes: [],
    journeys: [
      {
        name: "Central vs contextual",
        steps: [
          "Upload policy to Documents library.",
          "Attach evidence on an Insurance or Project record.",
          "Retrieve either via library search or the record.",
        ],
      },
    ],
    integrations: ["Projects", "Insurance", "CRM", "HR announcements", "School policies"],
    demoChecklist: ["Upload permission", "Sample PDF", "Optional linked module record"],
    related: ["insurance", "projects", "organisation"],
  },
  {
    slug: "forms",
    title: "Forms & Surveys",
    guide: "forms.md",
    length: "10–15 minutes",
    audience: "HR, ops, marketing, quality",
    coldOpen:
      "Forms and Surveys — build forms with a drag-and-drop builder, share public links, collect and review responses.",
    menuItems: [
      { name: "All Forms", path: "Forms → All Forms", url: "/forms/…" },
      { name: "Create Form", path: "Forms → Create", url: "/forms/…" },
      { name: "Publish / Responses", path: "Form detail", url: "/forms/…" },
    ],
    setupScenes: [
      {
        name: "Build a form",
        path: "Forms → Create Form",
        say: "Add fields, mark required, set validation, save.",
        do: ["1. Create form with 3–4 fields.", "2. Save."],
      },
    ],
    dailyScenes: [
      {
        name: "Publish & collect",
        path: "Form → Publish",
        say: "Publish, copy the public link, submit a response (often no login).",
        do: [
          "1. Publish.",
          "2. Open link in private window → submit.",
          "3. Back to Responses — show the row.",
        ],
      },
    ],
    reportScenes: [
      {
        name: "Review responses",
        path: "Form → Responses",
        say: "Filter and export responses for analysis.",
        do: ["1. Open Responses.", "2. Export if available."],
      },
    ],
    journeys: [
      { name: "Survey in a day", steps: ["Build → publish → collect → export."] },
    ],
    integrations: ["School admissions/parent surveys", "Documents for related files"],
    demoChecklist: ["Forms module on", "Public link allowed in demo environment"],
    related: ["school", "hr-payroll", "documents"],
  },
  {
    slug: "chat",
    title: "Chat",
    guide: "chat.md",
    length: "5–10 minutes",
    audience: "All staff",
    coldOpen:
      "Chat keeps official team messaging inside Pindah Basa — direct and group conversations from the profile menu.",
    menuItems: [
      { name: "Chat", path: "Profile → Chat", url: "/chat/…" },
    ],
    setupScenes: [],
    dailyScenes: [
      {
        name: "Message a colleague",
        path: "Profile → Chat",
        say: "Open Chat, start or select a conversation, send a message, switch threads.",
        do: [
          "1. Open Chat.",
          "2. Select/create conversation with a test user.",
          "3. Send a short message.",
        ],
      },
    ],
    reportScenes: [],
    journeys: [
      { name: "Replace informal channels", steps: ["Agree team channel → message ops update → keep audit inside the product."] },
    ],
    integrations: ["Core Platform profile menu", "School staff coordination"],
    demoChecklist: ["Two users or second browser/profile", "Chat permission"],
    related: ["core-platform", "school"],
  },
  {
    slug: "mobile-scanner",
    title: "Mobile Scanner",
    guide: "mobile-scanner.md",
    length: "10–15 minutes",
    audience: "Warehouse/store staff, lab, field teams",
    coldOpen:
      "Mobile Scanner turns a phone camera into a barcode and QR tool for stock counts, receiving, and other field workflows — then verify on desktop.",
    menuItems: [
      { name: "Scanner (mobile)", path: "Mobile URL / menu", url: "mobile scanner entry" },
      { name: "Verify on desktop", path: "Stock inventory / orders", url: "/stock/…" },
    ],
    setupScenes: [
      {
        name: "Phone prep",
        path: "Mobile browser",
        say: "Sign in on the phone and allow camera permission before recording.",
        do: ["1. Login on phone.", "2. Grant camera."],
      },
    ],
    dailyScenes: [
      {
        name: "Scan session",
        path: "Scanner",
        say: "Aim at codes, confirm items, adjust quantities, scan continuously, submit the session.",
        do: [
          "1. Scan 2–3 product barcodes.",
          "2. Adjust qty on one line.",
          "3. Submit.",
          "4. Cut to desktop Stock — prove the update.",
        ],
      },
    ],
    reportScenes: [],
    journeys: [
      { name: "Stock count via phone", steps: ["Open scanner → count aisle → submit → desktop variance/inventory check."] },
    ],
    integrations: ["Inventory/Stock", "Assets", "Optional delivery/library flows"],
    demoChecklist: ["Phone with camera", "Printed barcodes for products in system", "Desktop login to verify"],
    related: ["inventory-stock", "assets"],
    troubleshooting: [
      { snag: "Camera denied", say: "Re-allow camera for the site.", fix: "Browser site settings" },
      { snag: "Code not read", say: "Hold steady; check lighting.", fix: "Retry; confirm barcode on product" },
    ],
  },
  {
    slug: "analyst",
    title: "Analyst",
    guide: "analyst.md",
    length: "10–15 minutes",
    audience: "Managers, insurance/finance analysts, ops leads",
    coldOpen:
      "Analyst is natural-language help on your live business data — ask from the header on any screen, get module-aware insights and suggested actions.",
    menuItems: [
      { name: "Analyst panel", path: "Header → Analyst", url: "side panel" },
    ],
    setupScenes: [
      {
        name: "Permissions matter",
        path: "Organisation Roles",
        say: "Analyst only sees what your role can see. Empty answers often mean missing permissions or empty modules.",
        do: ["1. Confirm presenter role covers the modules you will ask about."],
      },
    ],
    dailyScenes: [
      {
        name: "Ask useful questions",
        path: "Header → Analyst",
        say: "Be specific about module and timeframe. Follow suggested links to act.",
        do: [
          "1. Open Analyst.",
          "2. Ask e.g. sales this month / renewals next 30 days / stock below reorder.",
          "3. Click through a suggestion.",
          "4. Remind: confirm critical decisions on official reports.",
        ],
      },
    ],
    reportScenes: [],
    journeys: [
      {
        name: "Question to action",
        steps: ["Ask → review summary → open suggested screen → complete the task → re-ask to confirm."],
      },
    ],
    integrations: ["Insurance, Sales, Inventory, HR, CRM — permission-scoped"],
    demoChecklist: ["Analyst enabled", "Live data in target modules", "Specific sample questions prepared"],
    related: ["insurance", "accounting", "inventory-stock", "core-platform"],
  },
  {
    slug: "guides-help",
    title: "Guides & Help",
    guide: "guides-help.md",
    length: "5–10 minutes",
    audience: "New users, trainers",
    coldOpen:
      "Guides and Help put product documentation inside Pindah Basa — a side panel from any screen, plus a full Guides page in the sidebar.",
    menuItems: [
      { name: "Help panel", path: "Header → Help", url: "side panel" },
      { name: "Guides", path: "Sidebar → Guides", url: "/guides/…" },
    ],
    setupScenes: [],
    dailyScenes: [
      {
        name: "Contextual help",
        path: "Any screen → Help",
        say: "Stay on the task. Open Help, browse by module, or search keywords like invoice, stock take, renewal.",
        do: [
          "1. Open Help from header.",
          "2. Search a keyword matching the current screen.",
          "3. Open Sidebar → Guides for the full page experience.",
          "4. Mention footer support email if a topic is missing.",
        ],
      },
    ],
    reportScenes: [],
    journeys: [
      {
        name: "Learn without leaving the task",
        steps: ["Stuck on a screen → Help panel → open guide section → continue the task."],
      },
    ],
    integrations: ["Mirrors product-guides content", "Core Platform Help entry"],
    demoChecklist: ["Help content deployed for demo modules"],
    related: ["core-platform", "accounting", "inventory-stock"],
  },
];

for (const m of modules) {
  const body = scriptDoc(m);
  const out = join(__dirname, `${m.slug}.script.md`);
  writeFileSync(out, body, "utf8");
  console.log("wrote", m.slug + ".script.md");
}

const readme = `# Pindah Basa — Walkthrough Scripts

Narration and click-path scripts for recording thorough product walkthroughs.
Pair each script with its product guide under [\`../product-guides/\`](../product-guides/).

## Flagship

| Script | Module |
|--------|--------|
| [\`accounting.script.md\`](./accounting.script.md) | Accounting & Sales (hand-authored, full episode cuts) |

## Core business

| Script | Module |
|--------|--------|
| [\`inventory-stock.script.md\`](./inventory-stock.script.md) | Inventory & Stock |
| [\`procurement.script.md\`](./procurement.script.md) | Procurement |
| [\`crm.script.md\`](./crm.script.md) | CRM |
| [\`hr-payroll.script.md\`](./hr-payroll.script.md) | HR & Payroll |

## Industry

| Script | Module |
|--------|--------|
| [\`pharmacy.script.md\`](./pharmacy.script.md) | Pharmacy |
| [\`pharmacy-delivery.script.md\`](./pharmacy-delivery.script.md) | Pharmacy Home Delivery |
| [\`clinic-healthcare.script.md\`](./clinic-healthcare.script.md) | Healthcare (Clinic) |
| [\`hms.script.md\`](./hms.script.md) | Hospital (HMS) |
| [\`school.script.md\`](./school.script.md) | School (Frame) |
| [\`insurance.script.md\`](./insurance.script.md) | Insurance |
| [\`logistics.script.md\`](./logistics.script.md) | Logistics |
| [\`agriculture.script.md\`](./agriculture.script.md) | Agriculture & Feed |
| [\`projects.script.md\`](./projects.script.md) | Projects |
| [\`assets.script.md\`](./assets.script.md) | Asset Management |

## Platform & tools

| Script | Module |
|--------|--------|
| [\`core-platform.script.md\`](./core-platform.script.md) | Core Platform |
| [\`authentication.script.md\`](./authentication.script.md) | Authentication & Security |
| [\`organisation.script.md\`](./organisation.script.md) | Organisation |
| [\`dashboard.script.md\`](./dashboard.script.md) | Dashboard |
| [\`account-settings.script.md\`](./account-settings.script.md) | Account Settings |
| [\`documents.script.md\`](./documents.script.md) | Documents |
| [\`forms.script.md\`](./forms.script.md) | Forms & Surveys |
| [\`chat.script.md\`](./chat.script.md) | Chat |
| [\`mobile-scanner.script.md\`](./mobile-scanner.script.md) | Mobile Scanner |
| [\`analyst.script.md\`](./analyst.script.md) | Analyst |
| [\`guides-help.script.md\`](./guides-help.script.md) | Guides & Help |

## Script conventions

- **SAY** — voiceover (paraphrase freely)
- **DO** — click path and demo data entry
- **PATH / URL** — navigation target
- End-to-end **journeys** are the spine of each recording
- Prefer demo/test data; avoid filing VAT, mass emails, or irreversible closes on production

## Regenerating generated scripts

\`accounting.script.md\` and this README are maintained by hand.
Other \`*.script.md\` files can be regenerated:

\`\`\`bash
node _generate-scripts.mjs
\`\`\`

---

*Pindah Private Limited · [pindah.org](https://pindah.org) · [basa.pindah.org](https://basa.pindah.org)*
`;

writeFileSync(join(__dirname, "README.md"), readme, "utf8");
console.log("wrote README.md");
