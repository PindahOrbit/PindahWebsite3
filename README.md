# Pindah Private Limited

Pindah Private Limited is a premier enterprise software engineering and technology consulting firm based in Harare, Zimbabwe. We design, build, and deploy robust, scalable digital ecosystems and software-as-a-service (SaaS) platforms that empower institutions and commercial enterprises across the region to operate with world-class efficiency.

---

## 🚀 Our Core Product Ecosystem

Our corporate website serves as the central hub and portal for our proprietary enterprise solutions:

### 1. Frame — School Management Platform
Frame is a comprehensive, cloud-native administration and learning management solution designed specifically for primary and secondary (K12) schools in Zimbabwe. 
*   **Localized Architecture:** Engineered to align perfectly with regional grading structures, curriculum standards, and school fee tracking models.
*   **Seamless Communication:** Features automated billing, SMS/mobile alerts, and parent portals to bridge the gap between institutions and families.
*   **Scalable & Affordable:** Designed to reduce administrative overhead while ensuring high security for student and financial data.

### 2. Pindah ERP
A robust, all-in-one Enterprise Resource Planning application engineered to streamline commercial operations for mid-to-large-scale organizations.
*   **Supply Chain & Stock Control:** Real-time multi-branch inventory tracking, automated reorder thresholds, and point-of-sale (POS) integration.
*   **Financial Integrity:** Secure transaction logging, product lifecycle auditing, and comprehensive customer relationship management (CRM) workflows.

### 3. Custom Enterprise Implementations
Beyond our flagship platforms, Pindah engineers custom, high-performance software infrastructure for specialized operations, including:
*   **Pharmaceutical Logistics:** Specialized multi-branch dispensing and inventory architectures for large-scale pharmaceutical retail and distribution.
*   **Corporate Analytics:** Implementation of advanced organizational tools, including Balanced Scorecard tracking, psychometric data pipelines, and performance analytics.

---

## 🎯 Our Strategic Focus & Vision

At Pindah, we believe that modern enterprise software should be fast, intuitive, and deeply localized to the operational realities of the African market. We combine minimalist, professional user-experience design principles with hardened backend architectures to create systems that users trust.

From digitizing traditional school classrooms with **Frame** to securing complex commercial pipelines with **Pindah ERP**, our mission is to eliminate operational friction and drive sustainable digital transformation.

---

## 🏢 Corporate Overview & Contact

*   **Headquarters:** Harare, Zimbabwe
*   **Primary Industries:** Educational Technology (EdTech), Enterprise Resource Planning (ERP), Custom B2B Software Engineering.
*   **Official Website:** [https://pindah.org](https://pindah.org) 
*   **Inquiries & Investment:** info@pindah.org

---

© 2026 Pindah Private Limited. All rights reserved.
---

## Running and hosting

### Database (survives hosting changes)

The site's content, CMS and users live in `ConnectionStrings:PindahWebsite3ContextConnection`.

- **Postgres only (Supabase).** There is no SQLite fallback: the app refuses to start without a Postgres connection string.
  Put it in `appsettings.Secrets.json` (gitignored) or the `ConnectionStrings__PindahWebsite3ContextConnection` environment variable:

  ```json
  { "ConnectionStrings": { "PindahWebsite3ContextConnection": "postgresql://user:password@host/dbname?sslmode=require" } }
  ```

  Local development uses the same Supabase project. Tables live in the `pindah` schema (site, CMS, users, customer stories)
  and `zimsec` schema (ZIMSEC library), outside Supabase's exposed `public` schema. Tables are created on first start;
  later additions are created idempotently in `DbSeeder` (`CustomerStorySchema`).
- **Customer stories** (`pindah."CustomerStories"`) are shared with basarx.com. The table and a read-only login
  (`basarx_reader`) are created automatically on app start. Set `CustomerStories:ReaderPassword` in
  `appsettings.Secrets.json`; basarx.com uses the same password in its own secrets file. No SQL needs to be run by hand.

Large files (`wwwroot/installers`, `wwwroot/zimsec`) are not in the database; keep them on persistent storage.

### Secrets

Never commit secrets. Copy `appsettings.Secrets.example.json` to `appsettings.Secrets.json` on each machine, or use environment
variables (`Ollama__ApiKey`, `Admin__Password`, `ConnectionStrings__PindahWebsite3ContextConnection`).
