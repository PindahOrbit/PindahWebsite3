# Procurement — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Procurement** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/procurement.md`](../product-guides/procurement.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 35–45 minutes  
> **Audience:** Requesters, approvers, procurement officers, warehouse, AP clerks, finance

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
Welcome to Procurement in Pindah Basa — source to pay. From internal requisition through approval, RFQ, purchase order, goods receipt, three-way match, and supplier payment — woven into Stock and Accounting.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Command Center | Procurement → Dashboard | /procurement/dashboard |
| Requisitions | Procurement → Requisitions | /procurement/requisitions |
| Approvals | Procurement → Approvals | /procurement/approvals |
| RFQs | Procurement → RFQs | /procurement/rfqs |
| Purchase Orders | Accounting → Purchase Orders | /accounting/purchase-orders |
| Receive Stock | Stock → Receive | /stock/orders/receive |
| Supplier Invoices | Procurement → Supplier Invoices | /procurement/supplier-invoices |
| Payments | Procurement → Payments | /procurement/payments |
| Settings | Procurement → Settings | /procurement/settings |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — Prerequisites & settings

**PATH:** Procurement → Settings (+ Stock/Accounting masters)
**URL:** `/procurement/settings`

**SAY:**  
Suppliers, products, locations, currencies, and payment methods must exist. Settings control auto-approve limits, RFQ rules, variance tolerance, and fiscal verification.

**DO:**
1. Show Settings: auto-approve below, variance %, fiscal gate, prefixes.
2. Confirm Stock suppliers/products/locations exist.


---

## Part C — Daily operations

### SCENE D1 — Command Center

**PATH:** Procurement → Dashboard
**URL:** `/procurement/dashboard`

**SAY:**  
Six lifecycle cards — Request, Approve, Quote, Order, Receive, Match and Pay — plus KPIs for work waiting.

**DO:**
1. Click through lifecycle cards.
2. Point at PRs awaiting approval, overdue POs, AP aging, spend by supplier.
3. Quick actions: New Requisition, New PO, Receive Stock.

---

### SCENE D2 — Purchase requisition

**PATH:** Procurement → Requisitions → Create
**URL:** `/procurement/requisitions/create`

**SAY:**  
Departments request before money is committed. Draft or Submit for Approval.

**DO:**
1. Supplier, priority, required-by, justification.
2. Add line items with estimated cost.
3. Submit for Approval (or Save Draft).

---

### SCENE D3 — Approvals

**PATH:** Procurement → Approvals
**URL:** `/procurement/approvals`

**SAY:**  
Managers approve or reject with reason. Below-threshold PRs may auto-approve.

**DO:**
1. Open pending PR.
2. Approve (demo) or show Reject with reason.

---

### SCENE D4 — RFQ competitive path

**PATH:** Procurement → RFQs
**URL:** `/procurement/rfqs`

**SAY:**  
Invite multiple suppliers, record responses, compare side by side, Award — optionally create PO. No GL on RFQs.

**DO:**
1. Open an RFQ or create quickly.
2. Show invites/responses/compare.
3. Award → Create PO if available.


---

## Part D — Reports & review

### SCENE R1 — Pipeline & AP views

**PATH:** Procurement → Dashboard
**URL:** `/procurement/dashboard`

**SAY:**  
Date presets drive spend, pipeline donut, and aging — the operational report for buyers and finance.

**DO:**
1. Switch 7 days / 30 days / This month.
2. Open overdue PO or unmatched invoice from KPI.


---

## Part E — End-to-end journeys (demo spine)

### Standard source-to-pay

1. Create PR → Submit → Approve.
2. Convert to PO (or RFQ → Award → PO).
3. Send / Accept PO.
4. Stock → Receive Stock (link PO).
5. Supplier Invoice → link PO + GRN → matched → Approve.
6. Payments → Process against Approved invoice.
7. Optional: Accounting → Supplier Statement.

### Express path

1. Direct PO from Command Center → Receive → Invoice → Pay.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Inventory — GRN, costing, suppliers
- Accounting — POs, journals, banks, payment methods
- Organisation — requester/approver roles

---

## Part G — Close

**SAY:**  
That is **Procurement** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] Procurement settings saved
- [ ] Supplier + products + location
- [ ] Payment method with Settles Into
- [ ] Two users or dual role: requester + approver (or auto-approve)
- [ ] Open fiscal period

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| Cannot convert PR | Supplier is required before conversion. | Edit PR → set Supplier |
| Unmatched invoice | PO and GRN must link — same supplier. | Link documents; check tolerance % |
| Payment blocked | Invoice must be Approved first. | Complete match → Approve |

---

## Related scripts

- [`inventory-stock.script.md`](./inventory-stock.script.md)
- [`accounting.script.md`](./accounting.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Procurement walkthrough script · Pindah Private Limited*
