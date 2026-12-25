# Healthcare (Clinic) — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Healthcare (Clinic)** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/clinic-healthcare.md`](../product-guides/clinic-healthcare.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 25–35 minutes  
> **Audience:** Doctors, nurses, reception, lab, billing coordinators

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
Welcome to Healthcare Clinic on Pindah Basa — appointments, patients, EMR encounters, lab, teleconsult, and claims for outpatient-focused facilities.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Dashboard | Clinic → Dashboard | /clinic/dashboard |
| Patients | Clinic → Patients | /clinic/patients |
| Appointments / Waitlist | Clinic → Appointments | /clinic/appointments/waitlist |
| My Queue / Encounters | Clinic → OPD | /clinic/outpatient/my-queue |
| Lab Orders / Samples | Clinic → Lab | /clinic/… |
| Insurance Claims | Clinic → Billing | /clinic/billing/insurance-claims |
| Teleconsult / Schedules / Consents | Clinic → … | /clinic/… |
| Admissions / Wards / OR (facility-dependent) | Clinic → IPD/Surgery | /clinic/… |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — Facility type & clinical masters

**PATH:** Organisation + Clinic Admin

**SAY:**  
Facility type drives which menus appear. Set doctor schedules, consent templates, and lab catalogue before go-live.

**DO:**
1. Mention healthcare_facility_type.
2. Open Doctor Schedules.
3. Glance lab test catalog / ICD-CPT if available.


---

## Part C — Daily operations

### SCENE D1 — Register & book

**PATH:** Clinic → Patients / Appointments

**SAY:**  
Register the patient, book or waitlist, check in on arrival.

**DO:**
1. Add/find patient.
2. Book appointment → mark Arrived.

---

### SCENE D2 — Encounter

**PATH:** Clinic → My Queue → Encounter

**SAY:**  
Start encounter — SOAP notes, ICD-10, orders, prescriptions.

**DO:**
1. My Queue → Start.
2. Document SOAP briefly.
3. Add diagnosis; create lab order; write Rx.

---

### SCENE D3 — Lab & claims

**PATH:** Clinic → Lab / Insurance Claims

**SAY:**  
Collect samples, track, post results to chart. Draft medical-aid claims separately from the Insurance broker module.

**DO:**
1. Open lab order / sample tracking.
2. Open Insurance Claims list.


---

## Part D — Reports & review

### SCENE R1 — Clinic dashboard & reports

**PATH:** Clinic → Dashboard / Reports

**SAY:**  
Utilisation, volumes, and financial snapshots for the facility.

**DO:**
1. Return to Dashboard KPIs.
2. Open Reports if enabled.


---

## Part E — End-to-end journeys (demo spine)

### OPD visit

1. Register → appointment → check-in.
2. Encounter → lab → Rx.
3. Pharmacy dispense (separate module).
4. Invoice / medical-aid claim as applicable.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Pharmacy — shared patients, Rx fulfilment
- Accounting — invoices and payments
- Inventory — meds and supplies
- HR — doctors and departments
- HMS guide — fuller hospital story

---

## Part G — Close

**SAY:**  
That is **Healthcare (Clinic)** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] Facility type set
- [ ] Doctor user flagged
- [ ] Patient demographics ready
- [ ] Lab test defined (optional)
- [ ] Pharmacy module if showing Rx fulfilment

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| Missing IPD/OR menus | Facility type is clinic-only. | Use hospital/surgery type or switch to HMS script |

---

## Related scripts

- [`hms.script.md`](./hms.script.md)
- [`pharmacy.script.md`](./pharmacy.script.md)
- [`accounting.script.md`](./accounting.script.md)
- [`hr-payroll.script.md`](./hr-payroll.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Healthcare (Clinic) walkthrough script · Pindah Private Limited*
