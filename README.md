<div align="center">

  <img src="https://fmlx.b-cdn.net/wp-content/uploads/2017/11/formulatrix-logo-grey-orange-upper-6.png" width="300" alt="Formulatrix Logo" />
  
  <br/><br/>

  <h1>Object-Oriented Repository Manager</h1>
  <h3>Backend Engineering Assessment</h3>

  <p>
    <b>Role:</b> Software Engineer - Backend<br>
    <b>Candidate:</b> [NAMA LENGKAP ANDA]
  </p>

  <p>
    <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
    <img src="https://img.shields.io/badge/Architecture-SOLID-green?style=for-the-badge" alt="SOLID" />
    <img src="https://img.shields.io/badge/Concurrency-Thread%20Safe-orange?style=for-the-badge" alt="Thread Safe" />
    <img src="https://img.shields.io/badge/Testing-xUnit-B1361E?style=for-the-badge&logo=xunit&logoColor=white" alt="xUnit" />
  </p>

</div>

<hr />

## 📋 Project Overview

This project implements a **Thread-Safe In-Memory Repository Manager** designed to store and retrieve JSON/XML content. It demonstrates advanced C# concepts including Concurrency control, Strategy Pattern validation, and Dependency Injection readiness.

### Key Features
* **Thread Safety:** Utilizes `ConcurrentDictionary` and atomic operations (`TryAdd`) to handle high-concurrency environments without race conditions.
* **SOLID Principles:** 
    * **Open/Closed:** New content types (e.g., YAML) can be added via `IContentValidator` without modifying the core logic.
    * **Interface Segregation:** Separated `IRepositoryStore` (Storage Logic) from `RepositoryManager` (Business Logic).
* **Robust Validation:** Implements strict content validation using native parsers (`JsonDocument`, `XDocument`).

---

## 🏗️ Architecture Design

### 1. Concurrency Strategy
Since the requirement specifies a **multi-threaded environment**, I avoided standard `Dictionary` + `lock`.
* **Storage:** `ConcurrentDictionary<string, StoredItem>` is used for fine-grained locking performance.
* **Initialization:** Implemented the **Double-Check Locking** pattern in the `Initialize()` method to ensure singleton-like initialization safety.

### 2. Extensibility (Strategy Pattern)
Validation logic is decoupled using the Strategy Pattern:
```csharp
// Map Enum to Validator Implementation
_validatorMap = new Dictionary<ItemType, IContentValidator>
{
    { ItemType.JSON, new JsonValidator() },
    { ItemType.XML, new XmlValidator() }
};
```

### 3. Null Safety

The project adheres to **.NET Modern Null-Safety** standards (0 Warnings), ensuring strict handling of nullable reference types.

---

🧪 Testing Strategy
-------------------

The solution includes a comprehensive Unit Test suite (`CoreRepository.Tests`) using **xUnit**.

| **Test Category** | **Description** |
| --- | --- |
| **Functional** | Verifies `Register`, `Retrieve`, `GetType`, and `Deregister` contracts. |
| **Validation** | Ensures invalid JSON/XML strings are rejected with appropriate Exceptions. |
| **Concurrency** | **Stress Test:** Simulates 1,000 threads registering items simultaneously to prove thread safety. |
| **Initialization** | Verifies the repository cannot be used before `Initialize()` is called. |

### How to Run Tests

```bash
dotnet test
```

---

🚀 Technology Stack
-------------------

-   **.NET 10** (Preview)

-   **C# 14**

-   **xUnit** (Testing Framework)

---

<div align="center"><sub>Submitted for Formulatrix Engineering Talent Day - January 2026</sub></div>