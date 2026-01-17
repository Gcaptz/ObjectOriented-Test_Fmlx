<div align="center">

  <img src="https://fmlx.b-cdn.net/wp-content/uploads/2017/11/formulatrix-logo-grey-orange-upper-6.png" width="250" alt="Formulatrix Logo" />

  <h1>Formulatrix Engineering Talent Day</h1>
  <h3>Homework Test 2 - Object-Oriented Test</h3>

  <p>
    <b>Role:</b> Software Engineer - Backend<br>
    <b>Candidate:</b> Azka Rabbani Minanda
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

## 📂 Project Structure

Below is the directory layout of the solution, explaining the purpose of each root component:

```text
ObjectOriented_Test/
├── CoreRepository/                  # [MAIN] The Class Library project (.dll)
│   ├── Enums/                       # ItemType definitions
│   ├── Implementation/              # Concrete classes (Validator, Store)
│   ├── Interfaces/                  # Abstractions (IContentValidator, IRepositoryStore)
│   └── RepositoryManager.cs         # Main Public API implementation
│
├── CoreRepository.Tests/            # [TEST] The xUnit Test project
│   └── RepositoryManagerTests.cs    # Unit & Concurrency tests
│
├── FormulatrixRepository.sln        # The Solution file (Entry point for Visual Studio)
├── .gitignore                       # Git configuration to exclude build artifacts
└── README.md                        # Project documentation
```
---

### 📄 Root Files Description

-   **`FormulatrixRepository.sln`**: The master solution file. Open this file in Visual Studio or VS Code to load both the source code and the test project simultaneously.

-   **`CoreRepository/`**: Contains the production-ready source code. This is compiled into a Class Library (`.dll`) as required by the assessment.

-   **`CoreRepository.Tests/`**: Contains the verification logic. It references `CoreRepository` to run functional and concurrency stress tests.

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

---

## 🛠️ Installation & Execution

Since this project uses **.NET 10**, please ensure you have the appropriate SDK installed.

1.  **Clone the Repository**
    ```bash
    git clone https://github.com/Gcaptz/ObjectOriented-Test_Fmlx.git
    cd ObjectOriented-Test_Fmlx
    ```

2.  **Restore Dependencies**
    ```bash
    dotnet restore
    ```

3.  **Test the API**
    ```bash
    dotnet test
    ```

---

<div align="center"><sub>Submitted for Formulatrix Engineering Talent Day - January 2026</sub></div>