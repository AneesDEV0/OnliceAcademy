# 🏫 OneLine Academy – ASP.NET Core MVC Project

Welcome to **OneLine Academy**, a web-based learning management platform built with **ASP.NET Core MVC**.  
The system manages courses, instructors, students, financial wallets, and administrative operations in a structured and scalable way.

---

## 📁 Project Structure

The solution `Academy.sln` consists of three main layers:

### 1. 🗂️ Data Layer
Handles everything related to the database.

**Includes:**
- **Models/** → Entity classes representing database tables.  
- **ApplicationDbContext/** → Database context and relationships configuration.  
- **Migrations/** → EF Core migrations for schema updates.  
- **SeedHelpers/** → Default/initial data seeding.  
- **Constants / Enums/** → Global constants such as permission names and enumerations.

📍 Folder: `Data`

---

### 2. ⚙️ Infrastructure Layer
Contains the business logic and data access operations.

**Includes:**
- **Dtos/** → Data Transfer Objects for sending and receiving structured data.  
- **Services/** → Application services for CRUD, filtering, sorting, and pagination.  
- **AutoMapper/** → Mapping profiles between Entities and DTOs.  
- **Helpers & Extensions/** → Common utilities and reusable methods.  
- **Settings/** → Configuration classes used with Dependency Injection.  
- **HangfireJobs/** → (If applicable) background or scheduled jobs.

📍 Folder: `Infrastructure`

---

### 3. 💻 WebApp Layer
Contains the presentation layer (UI) and all user interactions.

**Includes:**
- **Controllers/** → Handle incoming requests and connect to services.  
- **Views/** → Razor views and modal partials for displaying data.  
- **wwwroot/js/** → JavaScript files for handling AJAX and UI actions.  
- **Filters / Middleware/** → Common logic such as error handling or authorization.  
- **Resources/** → `.resx` localization files (Arabic / English).  
- **Program.cs** → Application startup configuration, dependency injection, authentication, and localization setup.

📍 Folder: `WebApp`

---

## 🔄 Request Flow Overview

1. The user sends a request (page load or AJAX call).  
2. The **Controller** receives the request and calls a specific **Service** method.  
3. The **Service** performs business logic and interacts with the database through **DbContext**.  
4. The result is mapped to a **DTO** using AutoMapper and wrapped inside an **OperationResult** object.  
5. The **Controller** returns the result (View or JSON) to the front-end.  
6. The **View/JavaScript** layer displays success or error messages using localized text from `.resx` files.

---

## ⚙️ CRUD Feature Development Lifecycle

When creating a new feature, follow this sequence:

1. **Entity** → Create a model in `Data/Models` and add it to `ApplicationDbContext`.  
2. **Migration** → Generate and apply an EF Core migration.  
3. **DTOs** → Create data transfer objects for listing, creating, and editing data.  
4. **AutoMapper** → Define mappings between the Entity and DTOs.  
5. **Service** → Implement all CRUD operations, returning `OperationResult` objects.  
6. **Controller** → Create endpoints (Index, Create, Edit, Delete, etc.) and call the service.  
7. **Views & JS** → Build the Razor pages, partial modals, and JavaScript logic for AJAX actions.  
8. **Localization** → Add all labels and messages to the resource files.  
9. **Authorization** → Add `[Authorize(Policy="...")]` attributes where necessary.  

---

## 🌱 Branching Strategy

### Main Branches
| Branch | Purpose |
|--------|----------|
| **main** | The stable production-ready branch. |
| **development** | The main branch for active feature development. |

### Workflow for New Tasks
- For every new task, create a **new branch** from the `development` branch.  
- **Branch names** should be simple and descriptive — no symbols or slashes.

## 🔧 Working on Tasks (End-to-End Workflow)

This section explains exactly **how trainees should create, develop, test, and submit** their work safely.

### 1) Create a task branch from `development`
- **Branch name rule:** simple, descriptive, **no symbols** (no `/`, `\`, `<`, `>`, `-`, `_` if you prefer), e.g.:
  - `taskAddBannerCrud`
  - `taskUpdateInstructorLogic`
  - `fixLocalizationIssue`

> Always branch **from `development`** (never from `main`).

### 2) Keep your branch up to date
Before you start coding each day:
- Pull the latest changes from `development`.
- Update your task branch so you don’t get big conflicts later.

### 3) Do the work in small, logical commits
- Use clear commit messages (Conventional-ish is fine):
  - `add: banner crud service and controller`
  - `fix: instructor dto validation`
  - `refactor: extract pagination helper`

### 4) Test locally (build + run + CRUD happy path)
- Verify pages load, AJAX calls work, localization keys appear, and permissions are enforced.

### 5) Open a Pull Request (PR) → `development`
- Title: short and clear (matches the branch scope).
- Description: what changed, how to test, screenshots (if UI), list of `resx` keys added, and any DB migrations.

### 6) Address review comments
- Push updates to the same task branch.
- Keep commits small and focused.

### 7) Merge to `development`
- After approvals and a green build, merge into `development`.
- Later, `development` will be merged into `main` for release.

---

## 🛡️ Safe Workflow Rules (Must-Follow)

1. **Never push directly to `main` or `development`.**
   - Always use a **task branch** and a **PR**.
2. **Always pull before you push.**
   - Update your local `development` before creating/updating your task branch.
3. **One task = one branch.**
   - Don’t mix features or fixes in the same branch.
4. **Resolve conflicts locally.**
   - Update your task branch with the latest `development` *before* opening/refreshing a PR.
5. **No secrets in commits.**
   - Don’t commit production settings, access keys, or user secrets.
6. **Compile and run tests locally** before pushing.
   - The CI must pass before merge.
7. **Localization & messages:**
   - No hard-coded strings—use `.resx` keys.
8. **DTO vs Entity boundary:**
   - Controllers never expose Entities; use DTOs and services.

---

## 🔁 Keeping Your Branch Updated Safely

### Option A — Merge (simple)
1. Checkout your task branch.
2. Pull latest `development`.
3. Merge it into your branch.

### Option B — Rebase (clean history; requires care)
1. Rebase your branch on top of the latest `development`.
2. Resolve conflicts.
3. Force-push **only your task branch**.

> If you’re not comfortable with rebase, use **merge**.

---

## 🧭 Visual Studio – Practical Examples

### A) Create a new task branch from `development`
1. Open **Git Repository** window.
2. Switch to branch **`development`**.
3. Click **Fetch** then **Pull** to update.
4. Click **New Branch…**
   - Branch name: `taskAddBannerCrud`
   - Based on: `development`
   - Check **“Checkout branch”**
5. Click **Create**.

### B) Keep your task branch updated with `development`
1. Switch to **`development`** → **Pull**.
2. Switch back to **`taskAddBannerCrud`**.
3. In **Branches** pane, right-click **`development`** → **Merge into Current Branch** (or **Rebase Onto** if you prefer).
4. Resolve conflicts (VS shows the merge editor) → Save → **Commit**.

### C) Commit and Push from VS
1. **Git Changes** window → stage files (or “+” to stage all).
2. Write a message, e.g. `add: banner crud service and controller`.
3. Click **Commit** (or **Commit All**).
4. Click **Push**.

### D) Open a Pull Request from VS
1. In **Git Changes**, click **Create Pull Request** (or open it on GitHub).
2. Target branch: **`development`**.
3. Fill Title + Description + attach screenshots.
4. Create PR.

---

## 💻 Command Line – Practical Examples

> Make sure your local `development` is up to date before branching.

### A) Create and push a new task branch
```bash
git checkout development
git pull
git checkout -b taskAddBannerCrud
# ... do work, add files ...
git add .
git commit -m "add: banner crud service and controller"
git push origin taskAddBannerCrud
