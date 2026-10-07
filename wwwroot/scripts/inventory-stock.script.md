# Inventory & Stock Management — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Inventory & Stock Management** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/inventory-stock.md`](../product-guides/inventory-stock.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 30–40 minutes  
> **Audience:** Warehouse staff, store managers, inventory controllers, procurement, finance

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
Welcome to Inventory and Stock in Pindah Basa — the answer to what we have, where it is, and how it moved. Catalogue, receipts, transfers, stock takes, pricing, and reports — all feeding sales and the general ledger.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Dashboard | Stock → Dashboard | /stock/dashboard |
| Inventory | Stock → Inventory | /stock/inventory/list |
| Packages | Stock → Packages | /stock/inventory/packages |
| Stock Takes | Stock → Stock Takes | /stock/stocktakes |
| Categories / Suppliers / Locations / Units / Pack Sizes / Tills | Stock → masters | /stock/… |
| Orders / Receive | Stock → Orders | /stock/orders |
| Transfers | Stock → Transfers | /stock/transfers |
| Issue/Transfer | Stock → Issue/Transfer | /accounting/sales/create/transfer |
| Markup Rules / Price Approvals | Stock → Pricing | /stock/inventory/markups |
| Reports | Stock → Reports | /stock/reports |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — Locations, tills, units

**PATH:** Stock → Locations → Tills → Units / Pack Sizes

**SAY:**  
Quantities live per location. POS needs a till tied to a location. Units and pack sizes keep the catalogue consistent.

**DO:**
1. Open Locations — show Default warehouse.
2. Open Tills — show till code linked to location.
3. Glance Units and Pack Sizes.

---

### SCENE S2 — Categories, suppliers, products

**PATH:** Stock → Categories → Suppliers → Inventory
**URL:** `/stock/inventory/list`

**SAY:**  
Build the catalogue: categories, suppliers, then products with cost, sell price, barcode, and reorder level.

**DO:**
1. Show Categories hierarchy.
2. Open Suppliers — one vendor row.
3. Inventory list: code, cost, LPC, sell, stock (green/red), min.
4. Add or edit one product; mention bulk add and barcodes.

---

### SCENE S3 — Markup rules

**PATH:** Stock → Markup Rules
**URL:** `/stock/inventory/markups`

**SAY:**  
Markup priority is Product, then Supplier, Category, Global. Applying rules can queue price approvals.

**DO:**
1. Show a Global or Category rule.
2. Mention Apply → Price Approvals queue.


---

## Part C — Daily operations

### SCENE D1 — Stock Dashboard

**PATH:** Stock → Dashboard
**URL:** `/stock/dashboard`

**SAY:**  
Carrying value (IAS 2), stock health, receipts versus issues, reorder proposals, and NRV or dead-stock candidates — filter by location.

**DO:**
1. Filter location.
2. Point at KPIs and Top reorder / NRV tables.
3. Open Actions: Add Product, Receive Stock, Transfer, Reports.

---

### SCENE D2 — Receive Stock (GRN)

**PATH:** Stock → Orders / Receive
**URL:** `/stock/orders/receive`

**SAY:**  
Receiving raises on-hand quantity and can post Inventory versus GRNI into Accounting when cost is present.

**DO:**
1. Receive against supplier / PO if linked.
2. Enter qty and cost; batch/expiry if used.
3. Complete receipt → show stock increase on product.

---

### SCENE D3 — Transfers

**PATH:** Stock → Transfers
**URL:** `/stock/transfers`

**SAY:**  
Controlled moves: Request → Approve → In transit → Received → Completed.

**DO:**
1. Create or open a transfer between two locations.
2. Walk status actions available on the demo transfer.

---

### SCENE D4 — Stock take

**PATH:** Stock → Stock Takes
**URL:** `/stock/stocktakes`

**SAY:**  
Physical count versus system quantity. Completing a take posts variances.

**DO:**
1. Open or start a stock take.
2. Enter counts on a few lines.
3. Show variance; Complete if safe for demo.


---

## Part D — Reports & review

### SCENE R1 — Stock reports

**PATH:** Stock → Reports
**URL:** `/stock/reports`

**SAY:**  
Item movements, purchases, sales, issues, and summaries by item or customer prove the trail from receipt to sale.

**DO:**
1. Run Item Movements for today.
2. Optionally Sales / Purchases reports.


---

## Part E — End-to-end journeys (demo spine)

### Smoke test journey

1. Receive opening stock for one product.
2. Sell one unit on Accounting POS (till selected).
3. Transfer a quantity between locations.
4. Run a mini stock take on that product.
5. Open Item Movements and Account Activity on Inventory if Accounting is in scope.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Accounting POS / invoices reduce stock and post COGS
- Procurement / Accounting POs and supplier bills
- Pharmacy FEFO batches
- Organisation roles and permissions

---

## Part G — Close

**SAY:**  
That is **Inventory & Stock Management** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] At least two locations and one till
- [ ] Products with cost, sell price, and stock
- [ ] One supplier
- [ ] Markup rule or approved prices
- [ ] Presenter can access Stock + Accounting POS

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| POS shows no products | Till or location has no stock. | Select till; confirm quantities at that location |
| Transfer stuck | Someone still needs to approve, dispatch, or receive. | Advance the transfer lifecycle at each site |

---

## Related scripts

- [`procurement.script.md`](./procurement.script.md)
- [`accounting.script.md`](./accounting.script.md)
- [`pharmacy.script.md`](./pharmacy.script.md)
- [`mobile-scanner.script.md`](./mobile-scanner.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Inventory & Stock Management walkthrough script · Pindah Private Limited*
