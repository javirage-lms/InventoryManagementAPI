# Inventory Management API (.NET + PostgreSQL)

A RESTful API built with **.NET**, **Entity Framework Core**, and **PostgreSQL** to manage product catalogs, record stock inflows and outflows, track movement history, and alert on low stock levels.

This project is part of my **.NET** backend development portfolio, focused on layered architecture, business rule encapsulation, efficient SQL/LINQ queries, and unit testing.

---

## Key Features

* **Product Management:** Create products with normalized and unique `SKU` validation, list and filter products by text (`SKU` or name) and active status, and update product details and minimum stock thresholds.
* **Stock Inflows & Outflows:** Record inventory movements with available stock validation on outflows (preventing negative stock), updating current stock and storing `StockResultante` (resulting stock) for auditability.
* **Low Stock Alerts:** Dedicated endpoint to retrieve active products whose current stock is at or below the minimum threshold (`StockActual <= StockMinimo`), plus an `AlertaStockBajo` flag returned when recording movements.
* **Movement History:** Chronological tracking of inflows and outflows per product.
* **Centralized Error Handling:** Global exception middleware that translates domain exceptions (`DomainException`) into standardized `ProblemDetails` responses (`400 Bad Request`) and handles unexpected errors (`500 Internal Server Error`).
* **Unit Testing:** **xUnit** test suite covering core business rules such as creation, duplicate SKUs, inflows, outflows, insufficient stock, and low stock alerts.

---

## Architecture

The solution follows a layered architecture to keep the domain model isolated from infrastructure and presentation concerns:

```text
├── src/
│   ├── InventoryManagement.Domain/         # Entities, enums, domain exceptions, and business rules
│   ├── InventoryManagement.Application/    # DTOs, repository/service interfaces, and use cases
│   ├── InventoryManagement.Infrastructure/ # DbContext, Fluent API configurations, migrations, and repositories
│   └── InventoryManagement.API/            # REST controllers, exception middleware, and Swagger
└── tests/
    └── InventoryManagement.UnitTests/      # Unit tests with xUnit and in-memory test doubles
