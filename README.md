# 🎓 Educational & Learning Management System (LMS) — Backend Web API

[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-9.0-blue?style=for-the-badge)](https://docs.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC292B?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![Paymob](https://img.shields.io/badge/Payment-Paymob-00A699?style=for-the-badge)](https://paymob.com/)
[![JWT](https://img.shields.io/badge/JWT-Tokens-black?style=for-the-badge&logo=json-web-tokens)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI%203.0-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://swagger.io/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

A modular, full-featured **Learning Management System (LMS) & Educational Center Operations Web API** built with **ASP.NET Core (.NET 9)**, **Entity Framework Core**, and **SQL Server**. Engineered to power both offline educational centers and online e-learning platforms within the Egyptian secondary & preparatory education ecosystem.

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

```
Educational Platform/
│
├── Educational Platform.Core/                     # Domain Entities, Interfaces & DTOs
│   ├── Entities/
│   │   ├── Attendance/       # AttendanceSession, AttendanceRecord
│   │   ├── Auth/             # ApplicationUser, RefreshToken, Roles, JwtSettings
│   │   ├── Common/           # BaseEntity, SiteSetting, AuditLog
│   │   ├── Content/          # Course, Chapter, Lesson, LessonVideo, LessonAttachment
│   │   ├── Exams/            # LessonExam, ExamQuestion, StudentExamSubmission
│   │   ├── PaymentGateway/   # CourseEnrollment, StudentLessonAccess
│   │   ├── Payments/         # CenterPayment
│   │   └── Students/         # StudentProfile, Group
│   ├── Interface/            # Domain Service Contracts (by Feature)
│   ├── Dtos/                 # Request/Response Data Transfer Objects (by Feature)
│   └── EnumGrade/            # Grade, StudentType, PaymentMethod, AttendanceStatus, etc.
│
├── Educational Platform.Repository/               # Persistence, EF Core & Implementations
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── Configurations/   # Fluent API Entity Configurations (by Feature)
│   ├── Immplementations/     # Concrete Business Services (by Feature)
│   └── Persistence/          # DbInitializer (Seed Data)
│
└── Educational-Platform/                          # Presentation / ASP.NET Core Web API
    ├── Controllers/          # API Endpoints (by Feature Domain)
    │   ├── Attendance/       # AttendanceController
    │   ├── Auth/             # AuthController
    │   ├── Common/           # SiteSettingsController, PublicController, AuditLogsController
    │   ├── Content/          # CoursesController, AdminCoursesController
    │   ├── Exams/            # ExamsController, AdminExamsController
    │   ├── PaymentGateway/   # PaymentsController
    │   ├── Payments/         # CenterPaymentsController
    │   └── Students/         # RegistrationsController, GroupsController, SecretariesController, MeController
    ├── Extensions/           # Service Collection Extensions (Application, Identity, Swagger)
    ├── wwwroot/uploads/      # Static Assets, Receipts, Teacher Photos, Attachments
    └── Program.cs            # Clean 38-line startup pipeline
```

---

## 🗄️ Database Design & Key Entities

```mermaid
erDiagram
    STUDENT_PROFILE ||--o{ CENTER_PAYMENT : pays
    STUDENT_PROFILE ||--o{ ATTENDANCE_RECORD : attends
    STUDENT_PROFILE ||--o{ STUDENT_EXAM_SUBMISSION : submits
    STUDENT_PROFILE ||--o{ COURSE_ENROLLMENT : enrolls
    STUDENT_PROFILE ||--o{ STUDENT_LESSON_ACCESS : accesses
    GROUP ||--o{ STUDENT_PROFILE : contains
    GROUP ||--o{ ATTENDANCE_SESSION : schedules
    ATTENDANCE_SESSION ||--o{ ATTENDANCE_RECORD : logs
    COURSE ||--o{ CHAPTER : contains
    CHAPTER ||--o{ LESSON : contains
    LESSON ||--o{ LESSON_VIDEO : includes
    LESSON ||--o{ LESSON_ATTACHMENT : includes
    LESSON ||--o| LESSON_EXAM : evaluates
    LESSON_EXAM ||--o{ EXAM_QUESTION : comprises
    LESSON_EXAM ||--o{ STUDENT_EXAM_SUBMISSION : records
```

---

## 🔌 API Documentation & Endpoints

Interactive documentation is powered by **Swagger UI** (`https://localhost:7114/swagger`):

| Module | Route Prefix | Key Endpoints | Roles |
| :--- | :--- | :--- | :--- |
| **Auth** | `/api/auth` | `register`, `login`, `refresh-token`, `forgot-password`, `reset-password` | Public |
| **Profile** | `/api/me` | `profile`, `group`, `payments`, `payments/upload-receipt` | Student |
| **Attendance** | `/api/attendance` | `sessions`, `scan`, `groups/{id}/sessions`, `sessions/{id}/sheet`, `sessions/{id}/absentees` | Secretary, Admin |
| **Payments** | `/api/payments` | `checkout`, `paymob-webhook`, `simulate-webhook` | Student, Public |
| **Center Payments** | `/api/secretary/center-payments` | `record-cash`, `pending-receipts`, `{id}/approve`, `{id}/reject`, `unpaid` | Secretary, Admin |
| **Courses** | `/api/courses` | `GET /api/courses`, `GET /api/courses/{id}/syllabus`, `POST lessons/{id}/watch` | Student, Public |
| **Admin Courses**| `/api/admin/courses` | CRUD for Courses, Chapters, Lessons, Videos, Attachments | Admin |
| **Exams** | `/api/exams` | `GET {id}/take`, `POST submit` | Student |
| **Registrations** | `/api/registrations` | `pending`, `{id}`, `{id}/approve`, `{id}/reject`, `summary` | Secretary, Admin |
| **Groups** | `/api/groups` | CRUD operations for center educational groups | Secretary, Admin |
| **Settings** | `/api/admin/site-settings` | `GET/PUT`, `upload-photo`, `DELETE photo` | Admin |
| **Public** | `/api/public` | `site-info`, `grades` | Public |

---

## 💻 Getting Started & Local Setup

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express, or Developer Edition)
- [Visual Studio 2022 (v17.12+)](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation Steps

1. **Clone the repository**:
   ```bash
   git clone https://github.com/marwanhosni/Educational-Platform.git
   cd Educational-Platform
   ```

2. **Configure Database Connection**:
   Update `Educational-Platform/appsettings.json` with your SQL Server connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=EducationPlatformDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Apply Database Migrations**:
   Using Package Manager Console in Visual Studio:
   ```powershell
   Update-Database
   ```
   *Or using .NET CLI:*
   ```bash
   dotnet ef database update --project "Educational Platform.Repository" --startup-project "Educational-Platform"
   ```

4. **Run the Application**:
   ```bash
   dotnet run --project "Educational-Platform"
   ```
   The API will launch and Swagger UI will be available at:
   `https://localhost:7114/swagger`

---

## 🔑 Default Seed Data

On the first application run, `DbInitializer.SeedAsync` automatically provisions the system administrator account, system settings, and default roles:

- **Admin Email**: `admin@hosny-ibrahim.com`
- **Password**: `Admin@Password123!`
- **Roles Seeded**: `Admin`, `Secretary`, `Student`

---

## 👨‍💻 Author & Contact

**Marwan Hosni Ibrahim**
- **Role**: .NET Backend Developer | Computer & Systems Engineer (2025)
- **Location**: Zagazig, Sharqia, Egypt
- **LinkedIn**: [linkedin.com/in/marwan-hosni-2a01072b7](https://www.linkedin.com/in/marwan-hosni-2a01072b7)
- **GitHub**: [github.com/marwanhosni](https://github.com/marwanhosni)
- **Email**: [marwanhosni785@gmail.com](mailto:marwanhosni785@gmail.com)
- **Phone**: +20 121 288 2622

---

<p align="center">
  <b>Built with passion and clean code for Mr. Hosny Ibrahim's Educational Platform ❤️</b><br>
  <sub>Copyright © 2026 Marwan Hosni Ibrahim. All rights reserved.</sub>
</p>
