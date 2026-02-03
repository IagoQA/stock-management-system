# Inventory Control API

REST API for inventory control focused on real business rules, clean architecture, and automated tests.

This project was created to demonstrate skills in C# / .NET, clean architecture, Entity Framework, and test engineering.

---

## Objective

Manage products and their stock movements (entries and exits), ensuring:

* Consistent stock calculation
* Complete movement history
* Well-defined business rules

Important:
The stock quantity is NOT stored in the database. It is calculated dynamically based on stock movements.

---

## Business Rules

* Do not allow stock خروج when there is insufficient stock
* Do not allow negative quantities
* Inactive products cannot receive stock movements
* Stock = sum of entries minus sum of exits

---

## Technology Stack

* Backend: C# .NET Web API
* ORM: Entity Framework Core
* Database: MySQL
* API Documentation: Swagger
* Tests: xUnit and FluentAssertions

---

## Project Structure

inventory-control-api/
|
|-- src/
|   |-- Inventory.Api
|   |-- Inventory.Application
|   |-- Inventory.Domain
|   |-- Inventory.Infrastructure
|
|-- tests/
|   |-- Inventory.Tests
|
|-- README.txt

---

## Main Endpoints

Products

* POST /api/products
* GET /api/products
* GET /api/products/{id}

Stock Movements

* POST /api/movements
* GET /api/products/{id}/stock
* GET /api/products/{id}/movements

---

## Tests

The project includes automated tests focused on business rules, such as:

* Stock entry increases available stock
* Stock exit decreases available stock
* Exit is blocked when there is insufficient stock
* Inactive products cannot receive movements

---

## Running the Project

Commands:

dotnet restore
dotnet run --project src/Inventory.Api

Swagger UI:
[http://localhost:5000/swagger](http://localhost:5000/swagger)

---

## Project Status

Work in progress. MVP focused on backend architecture and business rules.

---

## Author

Iago QA
Full Stack Developer and QA Tester
C# | .NET | Vue | TypeScript | Cypress | Playwright | Python
