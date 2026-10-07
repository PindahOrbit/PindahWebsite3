# Pharmacy — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Pharmacy** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/pharmacy.md`](../product-guides/pharmacy.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 30–40 minutes  
> **Audience:** Pharmacists, dispensary assistants, pharmacy managers, finance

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
Welcome to Pharmacy — dispensary operations on Pindah Basa. Quick Dispense, verification queue, refills, FEFO stock, labels, and payments — sharing patients with Clinic and products with Stock.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Dashboard | Pharmacy → Dashboard | /pharmacy/… |
| Quick Dispense | Pharmacy → Quick Dispense | /pharmacy/dispense |
| Dispense Queue | Pharmacy → Dispense Queue | /pharmacy/… |
| Dispensing Records | Pharmacy → Records | /pharmacy/… |
| Pending Refills | Pharmacy → Pending Refills | /pharmacy/… |
| Patients / Products / Mixtures | Pharmacy → masters | /pharmacy/… |
| Dosage Cyphers | Pharmacy → Settings | /pharmacy/… |
| Reports | Pharmacy → Reports | /pharmacy/… |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — First-time checklist

**PATH:** Stock + Pharmacy Settings

**SAY:**  
Locations and tills, medicine stock with batches, dosage cyphers, payment methods, and patient records.

**DO:**
1. Confirm location/till.
2. Pharmacy → Dosage Cyphers — OD, BD, TDS…
3. Show a medicine product with stock/expiry.


---

## Part C — Daily operations

### SCENE D1 — Command Center

**PATH:** Pharmacy → Dashboard

**SAY:**  
Today’s dispenses, overdue refills, awaiting verification, low stock, near-expiry batches.

**DO:**
1. Point at each KPI.
2. Click New Dispense.

---

### SCENE D2 — Quick Dispense

**PATH:** Pharmacy → Quick Dispense
**URL:** `/pharmacy/dispense`

**SAY:**  
Three-column workstation: patient, medicines, payment and labels. Stock deducts FEFO on save.

**DO:**
1. Select location.
2. Search patient (P) — show allergy alert if present.
3. Add medicine (M) — dosing with cypher e.g. BD.
4. Attach script if required.
5. Save (Ctrl+S) → Process Sale → Print Labels.

---

### SCENE D3 — Queue & refills

**PATH:** Pharmacy → Dispense Queue / Pending Refills

**SAY:**  
Statuses Dispensed → Verified → Collected → Paid. Refills appear on the pending worklist.

**DO:**
1. Verify the dispense; show kanban if available.
2. Open Pending Refills — Process / Reschedule / Cancel.


---

## Part D — Reports & review

### SCENE R1 — Five pharmacy reports

**PATH:** Pharmacy → Reports

**SAY:**  
Dispensing Summary, Product Movement, Refill Compliance, Expiry Tracking, Patient History.

**DO:**
1. Run Expiry Tracking (90 days).
2. Open Dispensing Summary for today.


---

## Part E — End-to-end journeys (demo spine)

### Walk-in dispense

1. Patient search → allergy check → lines → save.
2. Verify → Collect → Process Sale → labels.
3. Confirm stock drop and sale in Accounting if in scope.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Inventory — FEFO batches and locations
- Clinic — shared patients and allergies
- Accounting — dispense sales / POS
- Pharmacy Delivery + Logistics — home delivery

---

## Part G — Close

**SAY:**  
That is **Pharmacy** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] Medicine with batch/expiry at location
- [ ] Patient with optional allergy
- [ ] Dosage cyphers seeded
- [ ] Payment method ready
- [ ] Pharmacist permission set

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| Product not found | No stock at the selected location. | Change location or receive stock |
| Script warning | Policy wants a prescription attachment. | Attach script or adjust policy |

---

## Related scripts

- [`inventory-stock.script.md`](./inventory-stock.script.md)
- [`clinic-healthcare.script.md`](./clinic-healthcare.script.md)
- [`pharmacy-delivery.script.md`](./pharmacy-delivery.script.md)
- [`accounting.script.md`](./accounting.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Pharmacy walkthrough script · Pindah Private Limited*
