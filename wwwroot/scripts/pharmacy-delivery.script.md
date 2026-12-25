# Pharmacy Home Delivery — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Pharmacy Home Delivery** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/pharmacy-delivery.md`](../product-guides/pharmacy-delivery.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 20–30 minutes  
> **Audience:** Dispensary, dispatch, riders, pharmacy managers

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
Welcome to Pharmacy Home Delivery — from verified dispense to multi-stop trip, proof of delivery, and collection status, using Logistics under the hood.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Quick Dispense / Queue | Pharmacy | /pharmacy/dispense |
| Trips | Logistics → Trips | /logistics/… |
| Command Center | Logistics → Command Center | /logistics/… |
| Drivers / Vehicles | Logistics → Drivers | /logistics/… |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — Patient address, drivers, POD policy

**PATH:** Pharmacy Patients + Logistics masters

**SAY:**  
Patients need phone and delivery address. Drivers and vehicles must exist. Agree OTP, signature, or photo POD.

**DO:**
1. Open patient with address.
2. Show a Driver and Vehicle.
3. State POD method for the demo.


---

## Part C — Daily operations

### SCENE D1 — Dispense & verify for dispatch

**PATH:** Pharmacy → Quick Dispense → Queue

**SAY:**  
Never load a trip before the dispense is verified and set aside.

**DO:**
1. Complete dispense.
2. Verify in queue.
3. Note special handling (Fridge/Urgent).

---

### SCENE D2 — Plan & dispatch trip

**PATH:** Logistics → Trips

**SAY:**  
Create trip: origin pharmacy, driver, stops, tags. Smart allocate if available, then dispatch.

**DO:**
1. New trip with two stops if possible.
2. Assign driver/vehicle.
3. Dispatch.

---

### SCENE D3 — POD & Command Center

**PATH:** Logistics → Command Center / rider flow

**SAY:**  
Rider marks Arrived → captures POD → Delivered or Failed. Monitor live on Command Center; mark Collected after success.

**DO:**
1. Show Command Center map.
2. Simulate or show stop completion + POD fields.
3. Failed path: reason → return stock → reschedule.


---

## Part D — Reports & review

### SCENE R1 — Delivery KPIs

**PATH:** Logistics / Pharmacy dashboards

**SAY:**  
On-time rate, completion, proof capture, time per stop, driver scorecards.

**DO:**
1. Point at delivery KPIs available in the demo org.


---

## Part E — End-to-end journeys (demo spine)

### Order to doorstep

1. Dispense & Verify.
2. Create multi-stop trip with handling tags.
3. Dispatch → POD → Delivered.
4. Mark Collected; reconcile payment path.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Pharmacy — dispense/verify/stock
- Logistics — trips and map
- Clinic — shared patients
- Accounting — pay at dispense or delivery

---

## Part G — Close

**SAY:**  
That is **Pharmacy Home Delivery** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] Verified dispense ready
- [ ] Driver + vehicle
- [ ] Patient phone + address
- [ ] POD method decided

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| OTP fails | Regenerate OTP or fall back to signature/photo. | POD policy fallback |
| Fridge too long | Fail the stop, return, assess viability. | Failed delivery workflow |

---

## Related scripts

- [`pharmacy.script.md`](./pharmacy.script.md)
- [`logistics.script.md`](./logistics.script.md)
- [`inventory-stock.script.md`](./inventory-stock.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Pharmacy Home Delivery walkthrough script · Pindah Private Limited*
