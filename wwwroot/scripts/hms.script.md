# Hospital Management System (HMS) — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Hospital Management System (HMS)** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/hms.md`](../product-guides/hms.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 45–60 minutes  
> **Audience:** Hospital admins, reception, clinicians, ward/theatre, lab, billing, pharmacy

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
Welcome to Hospital Management on Pindah Basa — from front desk through OPD, IPD, lab, theatre-ready workflows, medical-aid claims, and the embedded Pharmacy module — one patient, one bill path.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Hospital Dashboard | Hospital → Dashboard | /clinic/dashboard |
| Patients / Appointments / Waitlist | Front Desk | /clinic/patients |
| My Queue / EMR / Teleconsult / Consents | OPD | /clinic/outpatient/my-queue |
| Admissions / Wards & Beds | IPD | /clinic/… |
| Operating Rooms | Surgery | /clinic/surgery/operating-rooms |
| Lab Orders / Samples | Lab | /clinic/… |
| Invoices / Insurance Claims | Billing | /clinic/billing/insurance-claims |
| Pharmacy (full) | Pharmacy menu | /pharmacy/… |
| Master Data / Schedules | Admin | /clinic/admin/* |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — Activate vertical stack

**PATH:** Organisation → Modules

**SAY:**  
Turn on Hospital, Pharmacy, Accounting, Inventory. Set facility type. Seed ICD-10/CPT, lab defs, medical aid societies, meds, cyphers, roles.

**DO:**
1. Modules list — Hospital + Pharmacy + Accounting + Stock.
2. Mention clinic_is_doctor on clinician users.
3. Glance Master Data admin screens.


---

## Part C — Daily operations

### SCENE D1 — Front desk to OPD

**PATH:** Patients → Appointments → My Queue

**SAY:**  
Register, book, check-in, start encounter with SOAP, coding, labs, and Rx.

**DO:**
1. Add Patient / Book Appointment from context menu if available.
2. Check-in → My Queue → Start encounter.
3. ICD-10 + lab order + prescription.

---

### SCENE D2 — IPD path

**PATH:** Admissions → Wards & Beds

**SAY:**  
Admit, assign bed, care through stay, discharge into billing/claims.

**DO:**
1. Create admission.
2. Show ward board / bed occupy.
3. Narrate discharge → invoice/claim.

---

### SCENE D3 — Pharmacy inside the hospital

**PATH:** Pharmacy → Quick Dispense

**SAY:**  
Same Pharmacy module — search hospital patient, FEFO dispense, verify, collect, pay. Prescriptions do not always auto-push; search the patient.

**DO:**
1. Dispense for the encounter patient.
2. Verify → pay.


---

## Part D — Reports & review

### SCENE R1 — Command Center & pharmacy reports

**PATH:** Hospital Dashboard + Pharmacy Reports

**SAY:**  
Operational KPIs for the facility; pharmacy expiry and dispensing summaries for the dispensary.

**DO:**
1. Hospital Dashboard tiles.
2. Pharmacy Expiry Tracking.


---

## Part E — End-to-end journeys (demo spine)

### Full OPD

1. Register → appointment → arrived.
2. Encounter → lab → results on chart.
3. Rx → Pharmacy dispense → payment.
4. Optional medical-aid claim.

### IPD + claim

1. Admit → bed → (surgery narrate if UI limited) → discharge → invoice/claim.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Patient = customer; Rx/dispense = invoice modes
- Inventory batches; Accounting journals
- HR departments and doctor schedules
- Distinct from Insurance brokerage module

---

## Part G — Close

**SAY:**  
That is **Hospital Management System (HMS)** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] Hospital + Pharmacy + Stock + Accounting on
- [ ] Facility type hospital/multi-specialty
- [ ] Doctor user + ward/bed
- [ ] Meds in stock
- [ ] Medical aid society (for claims demo)

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| Menus missing | Facility type, module flag, or role permission. | Organisation Modules + Roles + facility type |
| Surgery UI limited | Some theatre screens may still be API-first — narrate the workflow. | Use OPD/IPD/Pharmacy for live clicks |

---

## Related scripts

- [`clinic-healthcare.script.md`](./clinic-healthcare.script.md)
- [`pharmacy.script.md`](./pharmacy.script.md)
- [`inventory-stock.script.md`](./inventory-stock.script.md)
- [`accounting.script.md`](./accounting.script.md)
- [`hr-payroll.script.md`](./hr-payroll.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Hospital Management System (HMS) walkthrough script · Pindah Private Limited*
