# Authentication & Security — Walkthrough Script

> **Purpose:** Narration and click-path script for recording a thorough product walkthrough of **Authentication & Security** in **Pindah Basa**.  
> **Product guide:** [`../product-guides/authentication.md`](../product-guides/authentication.md)  
> **Platform:** [basa.pindah.org](https://basa.pindah.org)  
> **Suggested length:** 10–15 minutes  
> **Audience:** All users; admins configuring security; new staff on invites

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
Welcome to Authentication and Security — sign-in, registration, password reset, invites, two-factor authentication, and role-based access after login.

**DO:** Sign in at [basa.pindah.org](https://basa.pindah.org) → confirm organisation and top-bar context (location/till/period if relevant).

---

### SCENE A2 — Open the module & menu map

**SAY:**  
Open the module from the left sidebar. Here is the menu we will cover today.

| Menu item | Path | URL |
|-----------|------|-----|
| Login | Org URL → Login | /login |
| Register / Reset / Invite | Auth flows | /… |
| 2FA Setup / Verify | Two-factor screens | /… |
| Preview as Role | Profile → Preview as Role | /… |

**DO:** Expand the sidebar group and name each item aloud without deep-diving yet. Tip: **Ctrl+K** jumps by screen name.

---

## Part B — Setup

### SCENE S1 — Org security policy

**PATH:** Organisation → Security

**SAY:**  
Admins decide password rules and whether 2FA is required.

**DO:**
1. Show require-2FA / password policy toggles.


---

## Part C — Daily operations

### SCENE D1 — Login & 2FA

**PATH:** Login

**SAY:**  
Sign in with email and password; enter authenticator code when prompted.

**DO:**
1. Login.
2. 2FA verify if enabled.
3. Land on Dashboard.

---

### SCENE D2 — Invite & reset

**PATH:** Invite link / Password Reset

**SAY:**  
Invited users set a password from the email link. Forgot password uses the reset email flow.

**DO:**
1. Narrate or complete invite acceptance on a test user.
2. Show Forgot password screen (do not abuse real inboxes).

---

### SCENE D3 — Preview as Role

**PATH:** Profile → Preview as Role

**SAY:**  
Admins can preview menus as another role before go-live — invaluable for UAT.

**DO:**
1. Preview as a restricted role.
2. Exit preview.


---

## Part D — Reports & review

_Use the module dashboard / list filters as the review surface._

---

## Part E — End-to-end journeys (demo spine)

### New user onboarding

1. Admin invites → user sets password → optional 2FA enroll → role-gated menus.


---

## Part F — Connections

**SAY:**  
This module shares data with the rest of Pindah Basa:

- Organisation Security
- HR Invite Users
- Account Settings personal 2FA

---

## Part G — Close

**SAY:**  
That is **Authentication & Security** in Pindah Basa. For the full written guide, open in-app Guides or the product guide linked at the top of this script. Visit [pindah.org](https://pindah.org) or [basa.pindah.org](https://basa.pindah.org) to try it.

**DO:** End on the module dashboard or a clean success screen from the main journey.

---

## Demo data checklist

- [ ] Test user inbox or disposable
- [ ] Authenticator app for 2FA demo
- [ ] Admin with Preview as Role

---

## Troubleshooting lines

| Snag | Line to say | Fix |
|------|-------------|-----|
| Not authorized | Role or modules — not a bad password. | Organisation Roles/Modules |
| Email missing | Check spam; resend invite/reset. | Resend from HR/Organisation |

---

## Related scripts

- [`organisation.script.md`](./organisation.script.md)
- [`account-settings.script.md`](./account-settings.script.md)
- [`hr-payroll.script.md`](./hr-payroll.script.md)
- [`accounting.script.md`](./accounting.script.md) (financial follow-through where relevant)

---

*Pindah Basa · Authentication & Security walkthrough script · Pindah Private Limited*
