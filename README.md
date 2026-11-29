# 🎓 Educational & Learning Management System (LMS) — Backend Web API

[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-9.0-blue?style=for-the-badge)](https://docs.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC292B?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![Paymob](https://img.shields.io/badge/Payment-Paymob-00A699?style=for-the-badge)](https://paymob.com/)
[![JWT](https://img.shields.io/badge/JWT-Tokens-black?style=for-the-badge&logo=json-web-tokens)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI%203.0-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://swagger.io/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

An enterprise-grade, production-ready **Learning Management System (LMS) & Educational Center Operations Web API** built with **ASP.NET Core (.NET 9)**, **Entity Framework Core**, and **SQL Server**. Engineered to power both offline educational centers and online e-learning platforms within the Egyptian secondary & preparatory education ecosystem.

Developed for **Mr. Hosny Ibrahim** (Senior Educator of Social Studies, History & Geography).

---

## 📌 Table of Contents
- [Architectural Highlights](#-architectural-highlights)
- [Core Features & Modules](#-core-features--modules)
  - [1. Electronic Payments & FinTech (Paymob)](#1-electronic-payments--fintech-paymob-integration)
  - [2. Offline Center Operations & Barcode Attendance](#2-offline-center-operations--barcode-attendance)
  - [3. Online Content & Video Piracy Protection](#3-online-content--video-piracy-protection)
  - [4. Automated MCQ Exam Engine & 60% Gating](#4-automated-mcq-exam-engine--prerequisite-gating)
  - [5. Hybrid Student Classification](#5-hybrid-student-classification)
  - [6. Security & Identity Management](#6-security--identity-management)
- [System Architecture & Folder Structure](#-system-architecture--folder-structure)
- [Database Design & Key Entities](#-database-design--key-entities)
- [API Documentation & Endpoints](#-api-documentation--endpoints)
- [Getting Started & Local Setup](#-getting-started--local-setup)
- [Default Seed Data](#-default-seed-data)
- [Author & Contact](#-author--contact)

---

## 🏗️ Architectural Highlights

- **Clean Architecture & Domain-Driven Modularization**: Decoupled 3-layer architecture (`Core`, `Repository`, `Web API`) organized symmetrically into **8 core feature domains**: `Auth`, `Students`, `Payments`, `Content`, `Exams`, `PaymentGateway`, `Attendance`, and `Common`.
- **Lightweight `Program.cs` (< 40 lines)**: Orchestrated via custom **Service Extension Methods** (`AddApplicationServices`, `AddIdentityServices`, `AddSwaggerDocumentation`) ensuring clean separation of concerns and high maintainability.
- **Stateless Smart Reference Pattern**: Transaction references (`REF_{ItemType}_{ItemId}_{StudentId}_{Timestamp}`) allow self-contained metadata decoding during asynchronous webhook fulfillment.
- **Defensive Error Handling & Standardized Response Contract**: Uniform `ApiResponse<T>` wrapper across all endpoints guaranteeing consistent client-side consumption for mobile and web frontends.
- **Concurrency & Cascading Safety**: Explicit `DeleteBehavior.Restrict` configurations preventing multiple cascade paths and protecting financial and audit trails in SQL Server.

---

## 🚀 Core Features & Modules

### 1. Electronic Payments & FinTech (Paymob Integration)
- **Multi-Channel Checkout**: Students can purchase semester courses, individual lessons, or settle offline center monthly fees via Credit/Debit Cards (Visa, Mastercard, Meeza), Mobile Wallets (Vodafone Cash, Orange, Etisalat, WE Pay), or Fawry reference codes.
- **Asynchronous Webhook Processing (`POST /api/payments/paymob-webhook`)**: Real-time server-to-server webhook callback receiving transaction outcomes directly from Paymob.
- **HMAC-SHA512 Cryptographic Signature Verification**: Protects against tampering and replay attacks by validating incoming payloads against secret merchant HMAC keys.
- **Instant Automated Fulfillment**: When a transaction succeeds, the system automatically activates the student's `CourseEnrollment`, unlocks lesson access with `MaxViews`, and flags center students as `Hybrid`—with **zero human intervention**.
- **Offline / Center Monthly Subscriptions**: Tracks monthly student center dues (Prep 1 to Sec 3 pricing brackets). Supports cash recording by secretaries, Vodafone Cash / InstaPay receipt uploads with absolute media URLs, secretary review/approval pipelines, and automated `wa.me` WhatsApp payment reminder generation for overdue students after the 10th of each month.

### 2. Offline Center Operations & Barcode Attendance
- **Unique Student Barcode (`StudentCode`)**: Automatically generated identifiers (e.g. `STU0001`) encoded onto physical student ID cards and digital student profiles.
- **Sub-Second Door Scanning (`POST /api/attendance/scan`)**: Designed for high-throughput entry scanning using physical barcode readers or mobile cameras.
- **Real-Time Financial Verification Alert ⚠️**: During check-in, the scanner instantly verifies whether the student paid the current month's center tuition. If unpaid, a prominent warning alert is displayed immediately to the secretary.
- **Anti-Double Entry**: Blocks duplicate scans in the same session, returning the exact original check-in timestamp.
- **Absence Reporting with Direct WhatsApp Links**: One-click WhatsApp reminder links (`https://wa.me/20...?text=...`) pre-populated with formal Arabic messages sent directly to parents notifying them of student absence.
- **Group Attendance Sheet**: Full manual roster control with bulk status toggles (`Present`, `Absent`, `Late`, `Excused`).

### 3. Online Content & Video Piracy Protection
- **Hierarchical Curriculum Tree**: Courses (Semesters) ➡️ Chapters (Units) ➡️ Lessons (Topics) ➡️ Videos & PDF Attachments.
- **Anti-Account Sharing Ceiling (`MaxViews`)**: Each lesson enforces a configurable view counter. Access is automatically revoked (`MAX_VIEWS_REACHED`) once the quota is exhausted.
- **Video Link Stripping**: Video URLs (YouTube Unlisted, Bunny.net Stream, Custom Embeds) are dynamically stripped from API payloads whenever a lesson is locked, preventing URL sniffing and network inspection.

### 4. Automated MCQ Exam Engine & Prerequisite Gating
- **60% Prerequisite Gating (شرط اجتياز امتحان الحصة السابقة بنسبة 60%)**: A student cannot access the next lesson until they achieve at least **60%** on the prerequisite lesson's exam.
- **Automated Grading & Instant Feedback**: Evaluates student submissions, calculates percentage scores, enforces time limits and max attempt counts, and logs serialized answer history.
- **Automated Unlocking**: Achieving $\ge 60\%$ immediately creates unlock records for succeeding lessons in the curriculum.

### 5. Hybrid Student Classification
- Distinguishes between pure center students, purely online students, and **Hybrid Students (`طالب مدمج`)**.
- When an enrolled center student purchases an online course or lesson, their classification automatically elevates to `StudentType.Hybrid` across all profile endpoints and administration dashboards.

### 6. Security & Identity Management
- **ASP.NET Core Identity**: Password complexity policies, account lockout thresholds (5 failed attempts, 15-minute lockout).
- **JWT Authentication with Refresh Tokens**: Short-lived access tokens with secure refresh token rotation and client IP/Device tracking.
- **Role-Based Access Control (RBAC)**: Distinct authorization policies for `Admin`, `Secretary`, and `Student`.
- **System Audit Logging**: Comprehensive audit trail recording user identity, action type, IP address, and timestamps for critical operations.

---

## 📁 System Architecture & Folder Structure
