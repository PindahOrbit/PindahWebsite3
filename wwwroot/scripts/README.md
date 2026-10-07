# Pindah Basa — Walkthrough Scripts

Narration and click-path scripts for recording thorough product walkthroughs.
Pair each script with its product guide under [`../product-guides/`](../product-guides/).

## Flagship

| Script | Module |
|--------|--------|
| [`accounting.script.md`](./accounting.script.md) | Accounting & Sales (hand-authored, full episode cuts) |

## Core business

| Script | Module |
|--------|--------|
| [`inventory-stock.script.md`](./inventory-stock.script.md) | Inventory & Stock |
| [`procurement.script.md`](./procurement.script.md) | Procurement |
| [`crm.script.md`](./crm.script.md) | CRM |
| [`hr-payroll.script.md`](./hr-payroll.script.md) | HR & Payroll |

## Industry

| Script | Module |
|--------|--------|
| [`pharmacy.script.md`](./pharmacy.script.md) | Pharmacy |
| [`pharmacy-delivery.script.md`](./pharmacy-delivery.script.md) | Pharmacy Home Delivery |
| [`clinic-healthcare.script.md`](./clinic-healthcare.script.md) | Healthcare (Clinic) |
| [`hms.script.md`](./hms.script.md) | Hospital (HMS) |
| [`school.script.md`](./school.script.md) | School (Frame) |
| [`insurance.script.md`](./insurance.script.md) | Insurance |
| [`logistics.script.md`](./logistics.script.md) | Logistics |
| [`agriculture.script.md`](./agriculture.script.md) | Agriculture & Feed |
| [`projects.script.md`](./projects.script.md) | Projects |
| [`assets.script.md`](./assets.script.md) | Asset Management |

## Platform & tools

| Script | Module |
|--------|--------|
| [`core-platform.script.md`](./core-platform.script.md) | Core Platform |
| [`authentication.script.md`](./authentication.script.md) | Authentication & Security |
| [`organisation.script.md`](./organisation.script.md) | Organisation |
| [`dashboard.script.md`](./dashboard.script.md) | Dashboard |
| [`account-settings.script.md`](./account-settings.script.md) | Account Settings |
| [`documents.script.md`](./documents.script.md) | Documents |
| [`forms.script.md`](./forms.script.md) | Forms & Surveys |
| [`chat.script.md`](./chat.script.md) | Chat |
| [`mobile-scanner.script.md`](./mobile-scanner.script.md) | Mobile Scanner |
| [`analyst.script.md`](./analyst.script.md) | Analyst |
| [`guides-help.script.md`](./guides-help.script.md) | Guides & Help |

## Script conventions

- **SAY** — voiceover (paraphrase freely)
- **DO** — click path and demo data entry
- **PATH / URL** — navigation target
- End-to-end **journeys** are the spine of each recording
- Prefer demo/test data; avoid filing VAT, mass emails, or irreversible closes on production

## Regenerating generated scripts

`accounting.script.md` and this README are maintained by hand.
Other `*.script.md` files can be regenerated:

```bash
node _generate-scripts.mjs
```

---

*Pindah Private Limited · [pindah.org](https://pindah.org) · [basa.pindah.org](https://basa.pindah.org)*
