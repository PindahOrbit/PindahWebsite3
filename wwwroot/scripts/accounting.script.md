# Accounting & Sales — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of the Accounting & Sales module in **Pindah Basa**.  
> **Product guide:** [`../product-guides/accounting.md`](../product-guides/accounting.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 45–60 minutes (full), or cut into Parts A–E for shorter episodes  
> **Demo org tip:** Use an org with CoA loaded, open fiscal year, stock + till, a few customers/suppliers, and sample products with cost.

---

## How to use this script

| Column / cue | Meaning |
|--------------|---------|
| **SCENE** | One continuous camera segment |
| **URL / PATH** | Where to navigate |
| **ON SCREEN** | What the viewer should see; pause for UI to load |
| **SAY** | Voiceover / presenter lines (paraphrase freely) |
| **DO** | Exact clicks and data entry for the demo |
| **CUT** | Optional shorter-video skip point |

Record in **Parts** if needed. Always confirm **location / till** in the top bar before POS or invoice demos.

---

## Part A — Orientation (≈ 5 min)

### SCENE A1 — Cold open

**SAY:**  
Welcome to Pindah Basa Accounting and Sales — the financial engine of the platform. Every sale, invoice payment, cash expense, bank line, and supplier bill posts as balanced double-entry into one general ledger. Today we walk the full module: setup, cash and bank, POS and invoices, purchase-to-pay, and month-end reports.

**DO:** Browser on [basa.pindah.org](https://basa.pindah.org) login screen → sign in → land on home dashboard.

---

### SCENE A2 — Open Accounting

**PATH:** Sidebar → **Accounting**  
**URL:** `/accounting/dashboard`

**SAY:**  
Open Accounting from the left sidebar. We land on the Financial Dashboard. Tip: Ctrl+K jumps to any screen by name.

**DO:** Click Accounting → wait for dashboard KPIs. Point at top-bar till/location.

**ON SCREEN:** Total Revenue, Expenses, Net Profit, Gross Margin; charts; aging; quick actions.

---

### SCENE A3 — Menu map fly-through

**SAY:**  
The sidebar groups everything finance needs: Sales and Receivables, Purchases and Payables, Cash and Bank, General Ledger, Reports, and Settings. Supplier bills and payments open Procurement screens from this same menu for convenience.

**DO:** Slowly expand/hover each Accounting menu group. Do not open every screen yet — just orient.

| Section | Items to name aloud |
|---------|---------------------|
| Top | Dashboard, Point of Sale, Invoices |
| Sales and Receivables | Customers, Quotations, Sales Orders, Sales Register |
| Purchases and Payables | Purchase Orders, Supplier Bills, Pay Suppliers, Supplier Statement |
| Cash and Bank | Record Income, Record Expense, Import Bank Statement, Banks, Payment Methods |
| General Ledger | Chart of Accounts, Journals, New Journal, General Ledger, Account Activity, Fiscal Periods |
| Reports | Trial Balance, Financial Statements, VAT Return, Ledger Health |
| Settings | Currencies, Tax Codes, System Accounts, Account Types, CoA Templates, Report Layouts |

**CUT:** Skip menu fly-through in “day-in-the-life” cuts; keep for trainer videos.

---

## Part B — Initial setup (≈ 12 min)

> Run this part for new-org / implementation videos. Skip if demo org is already live.

### SCENE B1 — Chart of Accounts

**PATH:** Accounting → General Ledger → Chart of Accounts  
**URL:** `/accounting/charts-of-accounts/chart-of-accounts`

**SAY:**  
Everything hangs off the chart of accounts — Assets, Liabilities, Equity, Income, and Expense. You can view as Tree or Flat, filter by type, and add, import, or initialise defaults.

**DO:**
1. Toggle Tree / Flat.
2. Filter Assets, then Income.
3. Click **+ Add account** (or open an existing Cash account).
4. Show fields: Code, Name, Type, Parent, Cash-flow class, Control type, Postable / Active flags.
5. Cancel or Save a harmless edit.
6. Mention **More → Import / Export / Initialise defaults / Templates**.

**SAY:**  
Suggested ranges: Assets 1000s, Liabilities 2000s, Equity 3000s, Income 4000s, Expenses 5000s. Never post to non-postable parents.

---

### SCENE B2 — System Accounts

**PATH:** Accounting → Settings → System Accounts  
**URL:** `/accounting/charts-of-accounts/system-accounts`

**SAY:**  
System accounts map named keys the posting engine uses — Cash, AR, AP, Inventory, Sales Revenue, COGS, VAT, FX gain and loss. If Cash is not mapped, Record Income, Record Expense, and bank import cannot post.

**DO:** Scroll keys. Point at `CASH`, `AR_CONTROL`, `AP_CONTROL`, `INVENTORY`, `SALES_REVENUE`, `COGS`, `VAT_OUTPUT` / `VAT_INPUT`, `FX_GAIN` / `FX_LOSS`, `GRNI` if present. Configure one “Not configured” row if safe, or show Edit → Save → Cancel.

---

### SCENE B3 — Fiscal Periods

**PATH:** Accounting → General Ledger → Fiscal Periods  
**URL:** `/accounting/charts-of-accounts/fiscal-periods`

**SAY:**  
Fiscal years and periods control whether posting is allowed. Status flows Open, Soft closed, Closed, then Locked after year close.

**DO:**
1. Show current year and period rows.
2. Open **New fiscal year** dialog (name, start, period count, Month/Quarter, retained earnings) — Cancel if already created.
3. Open a period **Checklist**.
4. Name actions: Soft close, Close, Reopen (with reason), Run FX, Close year.

---

### SCENE B4 — Supporting masters

**SAY:**  
Before go-live we also need currencies, payment methods, tax codes, banks, and customers. Stock needs locations and tills for POS.

#### Currencies  
**PATH:** `/accounting/currencies`  
**DO:** Tabs Currencies | Exchange Rates | Rate Trends. Show default currency. Optionally **Retrieve rates from Reserve Bank of Zimbabwe**.

#### Payment Methods  
**PATH:** `/accounting/payment-methods`  
**DO:** Show Cash / Ecocash / Bank. Emphasise **Settles Into** GL account — every POS tender needs this.

#### Tax Codes  
**PATH:** `/accounting/charts-of-accounts/tax-codes`  
**DO:** Point at VAT15, EXEMPT, WHT, IMTT. Mention rate, type, reporting box.

#### Banks  
**PATH:** `/accounting/banks`  
**DO:** Show bank master (name, account number, branch, currency).

#### Customers  
**PATH:** `/accounting/customers`  
**DO:** Screen title **Clients**. Search one customer; mention Import.

**SAY:**  
Smoke test later: small Record Expense, one POS sale, Consolidate if needed, Trial Balance, Ledger Health.

---

## Part C — Cash and Bank (≈ 8 min)

### SCENE C1 — Record Income

**PATH:** Accounting → Cash and Bank → Record Income  
**URL:** `/accounting/cash/receive-money`

**SAY:**  
Cash and Bank is the day-to-day cash book for money not tied to a customer invoice. Record Income debits Cash and credits a revenue account.

**DO:**
1. Date = today; Currency = base.
2. Revenue account = consulting / other income.
3. Amount = small demo figure (e.g. 50).
4. Reference + Description.
5. **Record Income**.
6. Optionally open Journals and find the new cash journal.

---

### SCENE C2 — Record Expense

**PATH:** `/accounting/cash/spend-money`

**SAY:**  
Record Expense is for rent, utilities, petty cash, fuel — not for paying approved supplier bills. That would leave AP open. Use Pay Suppliers for AP.

**DO:**
1. Expense account = Utilities or similar.
2. Amount; optional Job Card link if Projects is on.
3. **Record Expense**.
4. Say aloud: Dr Expense / Cr Cash.

---

### SCENE C3 — Import Bank Statement

**PATH:** `/accounting/cash/import-statement`

**SAY:**  
Import bank statements from Excel or CSV — Standard or AI Import. Map each line to expense or income accounts, then commit. Requires the Cash system account.

**DO:**
1. Show file picker and Standard vs AI.
2. If demo file available: preview lines → assign accounts → **Import Statement Lines**.
3. If no file: walk UI and explain mapping, then skip commit.

---

### SCENE C4 — Cash book review

**PATH:** Account Activity `/accounting/charts-of-accounts/account-activity`  
or Cash Book `/accounting/cash/cash-book` if shown in menu

**SAY:**  
To review cash like a cash book, open Account Activity for Cash or the bank account — opening balance, movements, closing balance.

**DO:** Select Cash account → date range → **Generate**.

---

## Part D — Sell and collect (≈ 15 min)

### SCENE D1 — Point of Sale

**PATH:** Accounting → Point of Sale  
**URL:** `/accounting/sales/create`

**SAY:**  
Point of Sale is for over-the-counter sales. Stock reduces, receipt prints, and journals post sale plus cost of goods sold immediately.

**DO:**
1. Confirm **Till** (required).
2. Customer = walk-in or named client.
3. Date, Currency, Tax code.
4. Search product (F3) or scan barcode; add package (F4) if useful.
5. Adjust qty → review totals → complete in **SALE MODE**.
6. Show receipt / success.

**SAY:**  
On completion you get stock out, Sales Register entry, and journals `SALE_CASH` and `SALE_COST_RECOGNISED`.

**CUT:** Mention Issue/Transfer mode (`/accounting/sales/create/transfer`) as internal stock movement — no customer sale.

---

### SCENE D2 — Sales Register

**PATH:** `/accounting/sales/list`

**SAY:**  
Sales Register lists POS sales and Issues/Transfers. Open the sale we just made for line detail and receipt download.

**DO:** Open latest `S-` sale → show tendered, change, till, cashier.

---

### SCENE D3 — Customers

**PATH:** `/accounting/customers`

**SAY:**  
Customers — labelled Clients — drive invoices and quotations. Add or search before credit sales.

**DO:** Search demo customer → open row menu (Edit, Vehicles where used).

---

### SCENE D4 — Quotations (customer)

**PATH:** `/accounting/quotations`

**SAY:**  
Customer quotations are price offers. They do not post to the ledger until you invoice. Do not confuse these with Procurement RFQs — those are vendor quotes.

**DO:**
1. Filters: Draft / Sent / Accepted / Rejected / Expired.
2. **+ Add Quotation** → customer + lines → Save Draft.
3. Optionally mark Sent / Accepted.
4. Explain convert-to-invoice path.

---

### SCENE D5 — Create Invoice

**PATH:** `/accounting/invoices` → New Invoice `/accounting/invoices/create`

**SAY:**  
Invoice numbers like INV-0000008 are assigned at create time and never reminted. Status is separate — Draft holds without GL; leaving Draft posts revenue and COGS.

**DO:**
1. Confirm Till.
2. Point at Inv #.
3. Select Customer.
4. Add product lines (qty, price, tax).
5. Leave non-Draft (Pending) to post, or show Draft then change status.
6. Preview → **Create**.
7. **Make Payment** against balance (settlement method).
8. Mention Email, PDF, Credit Note, Reverse, Duplicate.

**SAY:**  
GL: non-Draft → `SALE_INVOICED` (+ COGS). Payment → `SALE_PAYMENT_RECEIVED`.

---

### SCENE D6 — Invoice list filters

**PATH:** `/accounting/invoices`

**DO:** Tabs All | Pending | Paid | Overdue | Draft. Open Actions for import/extract tools if present.

---

### SCENE D7 — Sales Orders

**PATH:** `/accounting/orders`

**SAY:**  
Sales orders are commitments to fulfil — numbers like ORD-. Fulfil to move stock and raise the invoice path; pharmacy may use Dispense script for script orders.

**DO:** Open a pending order if available → show Fulfill / Reject / View Invoice. Otherwise show list filters only.

---

## Part E — Purchase-to-pay (≈ 12 min)

### SCENE E1 — Decision frame

**SAY:**  
Buying stock is one connected cycle across Procurement, Stock, and Accounting. Quotes are RFQs with no GL. Purchase orders are commitments with no stock or AP. Goods receipt posts Inventory versus GRNI. Approving the supplier bill clears GRNI into AP. Paying suppliers clears AP.

---

### SCENE E2 — RFQ (Procurement)

**PATH:** Procurement → RFQs `/procurement/rfqs`

**SAY:**  
Vendor quotations live under Procurement RFQs — not Accounting Quotations.

**DO:** Open RFQ list. If demo RFQ exists: show invite → responses → Compare → Award. Optional Create PO. Emphasise: **no journal**.

**CUT:** Skip live RFQ creation; narrate only.

---

### SCENE E3 — Purchase Order

**PATH:** Accounting → Purchase Orders `/accounting/purchase-orders`

**SAY:**  
Create or open a PO — supplier, lines, currency. Draft → Send (Pending) → Accepted. Download PDF for the supplier. Still no inventory and no AP.

**DO:** **+ Add Purchase Order** or open existing → Send if Draft → show PDF.

---

### SCENE E4 — Goods Receipt (Stock)

**PATH:** Stock → Orders / Receive Stock `/stock/orders` or `/stock/orders/receive`

**SAY:**  
Receive goods against the PO. On-hand quantity rises. With cost present the books post Debit Inventory, Credit GRNI — Goods Received Not Invoiced. AP appears only when the supplier invoice is approved. That is three-way match: PO, GRN, and bill.

**DO:** Receive against demo PO (or narrate with existing GRN). Show stock increase if possible.

---

### SCENE E5 — Supplier Bill

**PATH:** Purchases → Supplier Bills `/procurement/supplier-invoices`

**SAY:**  
Capture the supplier invoice, link PO and GRN, review match status, then Approve. Journals: Debit GRNI plus input VAT, Credit Accounts Payable.

**DO:** Open invoice → show match banner (matched / variance / unmatched) → Approve if safe in demo.

---

### SCENE E6 — Pay Suppliers

**PATH:** `/procurement/payments`

**SAY:**  
Pay Suppliers clears AP through the payment method’s Settles Into account. Never use Record Expense to pay an approved bill.

**DO:** Create payment → select open bills → payment method → **Process**.

---

### SCENE E7 — Supplier Statement

**PATH:** `/stock/suppliers/statement` (or menu Purchases → Supplier Statement)

**SAY:**  
Supplier Statement is the payables subledger — opening balance, invoices, payments, closing balance per supplier. This answers “how much do we owe?”

**DO:** Open list → one supplier detail → mention PDF/Excel export.

---

## Part F — General Ledger deep dive (≈ 8 min)

### SCENE F1 — Journals list

**PATH:** `/accounting/charts-of-accounts/journals`

**SAY:**  
Journals are the atomic financial records. Status Draft, Posted, or Reversed. Numbers look like JE-YYYY-######.

**DO:** Filter by date and status. Open a POS or invoice-sourced journal. Show View / Reverse / Duplicate on Posted; Post / Delete on Draft.

---

### SCENE F2 — New Journal

**PATH:** `/accounting/charts-of-accounts/journals/new`

**SAY:**  
Manual journals need balanced debits and credits, active postable accounts, and an open fiscal period.

**DO:**
1. Date, Type GENERAL, Reference, Narration.
2. Two lines — Dr and Cr same amount.
3. Show Difference = 0.00.
4. **Save draft** then **Post** (or Cancel if you prefer not to post).

---

### SCENE F3 — General Ledger

**PATH:** `/accounting/charts-of-accounts/general-ledger`

**SAY:**  
General Ledger is every posted line — Date, Account, Source like POS_SALE or INVOICE, Debit, Credit. Download PDF or Excel for audit packs.

**DO:** Filter account + date → Download menu.

---

### SCENE F4 — Account Activity

**PATH:** `/accounting/charts-of-accounts/account-activity`

**DO:** Pick Inventory or AR → Generate → show opening → movements → closing.

---

## Part G — Reports and month-end (≈ 10 min)

### SCENE G1 — Financial Dashboard actions

**PATH:** `/accounting/dashboard`

**SAY:**  
Back on the dashboard — date range and currency drive KPIs. Consolidate backfills missing journals from sales. Ledger Health is your triage board before close.

**DO:** Change date range → show Consolidate (run if needed) → open Actions shortcuts.

---

### SCENE G2 — Trial Balance

**PATH:** `/accounting/charts-of-accounts/trial-balance`

**DO:** As-of date → Refresh. Confirm debits equal credits. If not, teaser Ledger Health.

---

### SCENE G3 — Financial Statements

**PATH:** `/accounting/charts-of-accounts/financial-statements`

**SAY:**  
Layouts are data-driven: IFRS balance sheet, income statement, cash flow, equity. Run for a period, expand or collapse, compare ranges.

**DO:** Choose Income Statement → date range → currency → **Run**. Switch to Balance Sheet briefly. Mention Settings → Report Layouts.

---

### SCENE G4 — VAT Return

**PATH:** `/accounting/charts-of-accounts/tax-return`

**DO:** Date range → **Run** → show Output, Input, Net. Mention **File return** posts `TAX_RETURN_FILED` — do not double-file in demo unless intentional.

---

### SCENE G5 — Ledger Health

**PATH:** `/accounting/charts-of-accounts/ledger-health`

**SAY:**  
Refresh Ledger Health. Fail rows are month-end homework — unbalanced entries, missing system keys, unposted invoices or GRNs, AR/AP/inventory recon. Use Fix where offered.

**DO:** Refresh → open one Fail detail → show Fix if available (avoid destructive fixes on live demos).

---

### SCENE G6 — Month-end checklist (narration over Fiscal Periods)

**PATH:** `/accounting/charts-of-accounts/fiscal-periods`

**SAY (checklist on screen):**
1. Post or delete Draft journals.  
2. Consolidate + clear Ledger Health.  
3. Finish bank imports.  
4. FX revaluation if multi-currency.  
5. Trial Balance balances.  
6. Run Financial Statements.  
7. Soft close → Close.  
8. File VAT when due.  
9. Year end: close all periods → Close year (P&L to retained earnings).

---

## Part H — Connections and close (≈ 3 min)

### SCENE H1 — Module connections

**SAY:**  
Accounting shares one data layer with Stock, Procurement, Pharmacy, HR payroll, Projects job expenses, and Organisation permissions. Sell or dispense and stock and money move together. Receive goods and inventory and GRNI move together. Approve bills and AP appears.

---

### SCENE H2 — Daily routine (rapid montage optional)

**SAY:**  
Daily: open tills, POS, invoices and quotes, Record Income and Expense, customer payments, GRNs and supplier bills, Pay Suppliers, glance Dashboard and Ledger Health. Weekly: bank import, fulfil orders, chase overdue invoices, clear GRNI. Month-end: the checklist we just walked.

---

### SCENE H3 — Close

**SAY:**  
That is Accounting and Sales in Pindah Basa — from chart of accounts to POS, invoices, purchase-to-pay, and IFRS-ready statements, all on one ledger. Full written guide is in product Guides under Accounting. Visit pindah.org or basa.pindah.org to try it.

**DO:** End on Financial Dashboard or logo screen.

---

## Episode cut plans

| Episode | Scenes | ~Length |
|---------|--------|---------|
| **1 — Setup** | A1–A3, B1–B4 | 15 min |
| **2 — Cash & sell** | C1–C4, D1–D2 | 15 min |
| **3 — Credit sales** | D3–D7 | 12 min |
| **4 — Buy & pay** | E1–E7 | 15 min |
| **5 — Close the books** | F1–F4, G1–G6, H1–H3 | 15 min |
| **Full tour** | All | 45–60 min |

---

## Demo data checklist

- [ ] Chart of accounts + System Accounts mapped (esp. CASH, AR, AP, INVENTORY, COGS, SALES, GRNI)
- [ ] Open fiscal period covering today
- [ ] Base currency + at least one FX rate if showing multi-currency
- [ ] Payment methods with Settles Into
- [ ] Tax code VAT15 (or local)
- [ ] Bank master row
- [ ] Customer (client) + Supplier
- [ ] Location + Till + products with stock and cost
- [ ] Optional: bank CSV for import; open PO/GRN for AP path
- [ ] Presenter login with Accounting + Stock + Procurement permissions

---

## B-roll / screenshot cues

Match product-guide screenshots where helpful:

| Cue | Guide screenshot |
|-----|------------------|
| Dashboard | `01-accounting-dashboard.png` |
| POS | `02-point-of-sale.png` |
| Invoices | `03-invoices.png` |
| Customers | `04-customers.png` |
| Quotations | `05-quotations.png` |
| Orders | `06-sales-orders.png` |
| Sales register | `07-sales-register.png` |
| POs | `08-purchase-orders.png` |
| Record Income / Expense | `09` / `10` |
| Bank import | `11-import-bank-statement.png` |
| CoA / Journals / GL | `14`–`17` |
| Fiscal / TB / Statements / Health | `18`–`21` |
| System accounts / Tax / VAT / Currencies | `22`–`25` |
| New invoice | `26-new-invoice.png` |

---

## Troubleshooting lines (if demo hits a snag)

| Snag | Line to say | Fix |
|------|-------------|-----|
| Cannot Record Income/Expense | “Cash system account isn’t mapped.” | System Accounts → CASH |
| POS empty | “Till or location has no stock.” | Select till; Stock → Inventory |
| Invoice no journal | “Draft doesn’t hit the ledger.” | Leave Draft or Consolidate / Ledger Health Fix |
| Trial balance off | “We triage in Ledger Health.” | Repair balance / Fix ENTRY_BALANCE |
| Expected AP on GRN | “Correct — we use GRNI until the bill is approved.” | Explain 3-way match |
| Paid with Record Expense; AP open | “Wrong tool — use Pay Suppliers.” | Correct and re-demo |

---

## Related scripts

- [`inventory-stock.script.md`](./inventory-stock.script.md) — receive, transfer, stock take
- [`procurement.script.md`](./procurement.script.md) — PR → RFQ → match → pay
- [`pharmacy.script.md`](./pharmacy.script.md) — dispense into sales/GL
- [`organisation.script.md`](./organisation.script.md) — modules, roles, periods

---

*Pindah Basa · Accounting walkthrough script · Pindah Private Limited*
