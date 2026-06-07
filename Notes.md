# Notes

## Summary

The repository implements a Simple Inventory Management System with:
- RESTful API built using ASP.NET Core
- EF Core and SQLite persistence
- CQRS via MediatR
- CRUD for customer, product and order
- stock and order management with discount rules
- validation handling 
- error handling with appropriate HTTP status codes
- unit and integration tests for crucial parts of application

## What is implemented

- **Customers API:**
  - `GET /customers` - returns all customers.
  - `GET /customers/{id}` - returns a single customer based on id.
  - `POST /customers` - creates a customer.
  - `PUT /customers/{id}` - updates a customer based on id.
  - `DELETE /customers/{id}` - deletes a customer based on id (blocked when orders exist).
- **Products API:**
  - `GET /products` - returns all products.
  - `GET /products/{id}` - returns a single product.
  - `POST /products` - creates a product.
  - `PUT /products/{id}` - updates a product based on id.
  - `DELETE /products/{id}` - deletes a product based on id.
- **Orders API:**
  - `GET /orders` - returns all orders.
  - `GET /orders/{id}` - returns a single order with items based on id.
  - `POST /orders` - creates an order and deducts stock.
  - `PUT /orders/{id}` - updates an order based on id, restores previous stock, then deducts the updated quantities.
  - `DELETE /orders/{id}` - deletes an order based on id and restores its stock.
- **Product validation:**
  - `name`, `description`, `price`, and `stock` are required.
  - `name` and `description` are limited to 50 characters.
  - `price` must be greater than zero.
  - `stock` cannot be negative.
- **Customer validation:**
  - `name` is required (max 100 characters).
  - `location` must be one of `US`, `Europe`, or `Asia`.
- **Order validation:**
  - `customerId` is required.
  - orders must contain at least one product.
  - each product item must include `productId` and a quantity greater than zero.
- **Stock behavior:**
  - orders cannot be placed or updated if requested quantities exceed available stock.
  - duplicate product lines in an order request are grouped before stock validation.
- **Order pricing and discounts:**
  - 5+ units: 10% discount.
  - 10+ units: 20% discount.
  - 50+ units: 30% discount.
  - Black Friday: 25% discount on the last Friday of November.
  - Polish public holiday sale: 15% discount on the most expensive product unit.
  - US pricing is standard, Europe adds 15%, Asia adds 5%.
  - discounts are not combined. The highest discount is selected.
- **Architecture:**
  - CQRS style with MediatR commands and queries.
  - EF Core repositories with a shared DbContext per request.
  - SQLite configured through `appsettings.json` and `appsettings.Development.json`.
  - `IDateProvider` is intentionally injectable so discount dates are controllable in tests.
- **Error handling:**
  - validation errors return `400 Bad Request`.
  - missing resources return `404 Not Found`.
  - insufficient stock returns `422 Unprocessable Entity`.
  - customer delete with existing orders returns `409 Conflict`.
  - unexpected errors return `500 Internal Server Error`.

## Assumptions and simplifications

- Entity identifiers (`Product`, `Customer`, `Order`, `OrderItem`) use auto-incrementing integer primary keys.
- Sample customer and product records are seeded on startup for local development convenience, but customers can also be managed through the API.
- Customer location is stored on the `Customer` entity and is not fetched dynamically from external services.
- Holiday calculation is implemented for Polish public holidays using fixed dates and movable dates.
- Updating an order may change the customer and product list. Pricing and discounts are recalculated from the updated request.
- Deleting an order restores the stock level, treating the deletion as a cancellation of the order.

## Trade-offs

- Integer IDs are easier to read and validate, but they expose record counts and require database generated values on create.
- Order update restores the previous stock in memory before validating the new item list. If validation fails, EF changes are not saved, so the persisted state remains unchanged.
- The holiday sale is represented on the order result as an effective discount percentage.
- SQLite is used for simple local persistence.

## Verification

- `dotnet test InventoryManagement.slnx`
- Current result: 57 passing tests total (34 unit + 23 integration).
