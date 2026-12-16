# RalseiFlow

RalseiFlow brings customer records, product catalogues, inventory, order fulfillment, and sales summaries into one workspace. The interface is built with React and TypeScript; an ASP.NET Core API handles business operations and stores data in PostgreSQL.

## What is included

- Sign in and employee registration, with Admin and Employee roles.
- Searchable customer and product lists with paging.
- Orders priced from saved product data, with stock reservation and a recorded status history.
- Inventory receipts and a ledger of reservations, releases, and shipment adjustments.
- Date-based sales summaries for administrators.
- A responsive dashboard, Swagger documentation, health endpoint, structured logs, and ProblemDetails errors.

## How the code is organized

`src/OrderFlow.Domain` contains business entities and order/stock rules. `src/OrderFlow.Application` defines API-facing records, service contracts, and FluentValidation validators. `src/OrderFlow.Infrastructure` implements the services with EF Core, PostgreSQL, and ASP.NET Identity. `src/OrderFlow.API` configures authentication and dependency injection and exposes the HTTP controllers. The React app is in `frontend/src`.

Order creation checks all requested products before reserving stock, snapshots each product's current price, and writes the order plus inventory ledger entries in one database transaction. Shipping consumes the reserved units; cancellation releases them. Status changes are checked against the lifecycle and appended to the order history.

## Start the application

You need Docker Desktop on Windows, or Docker Engine and Compose v2 on Linux. Run `RUNLOCALLY.bat` on Windows. On Linux, run `chmod +x RUNLOCALLY.sh` once and then `./RUNLOCALLY.sh`. The scripts create local credentials when needed, start PostgreSQL and the API, wait for health, and run API smoke checks.

Open the workspace at [http://localhost:8080](http://localhost:8080) and Swagger at [http://localhost:8080/swagger](http://localhost:8080/swagger). Local administrator credentials are written to `.local-credentials.txt`; keep that file private. `STOPLOCALLY.bat` stops the services while retaining the database volume.

For manual Compose startup, copy `.env.example` to `.env`, fill in the required secrets, and run `docker compose up --build`. The API applies EF Core migrations on startup. This automatic setup is intended for local demos; production releases should use controlled migrations and managed secrets.

## Access and API

The home page is a public, read-only demo with synthetic customers, products, orders, inventory history, and analytics. Open `/login` to sign in. Demo records are static examples and do not come from the database. Any operation that changes business data asks the visitor to sign in, and the API independently requires authorization for writes. The demo uses reserved `.example.test` addresses and exposes no live customer data.

Registration and login are public. Registration assigns the Employee role. Authenticated users can read products and manage customers; only Admins can create, edit, or delete products and delete customers. Admins and Employees can record stock receipts and view inventory history. Order operations require authentication. Analytics is Admin-only. On first local startup, the generated administrator email and password are saved in the ignored `.local-credentials.txt` file; do not commit that file.

| Method | Route | Access |
| --- | --- | --- |
| POST | `/api/auth/register`, `/api/auth/login` | Public |
| GET | `/api/demo/dashboard` | Public synthetic demo |
| GET, POST, PUT | `/api/customers` | Authenticated |
| DELETE | `/api/customers/{id}` | Admin |
| GET | `/api/products` | Authenticated |
| POST, PUT, DELETE | `/api/products` | Admin |
| GET `/api/inventory/products/{productId}/transactions`; POST `/api/inventory/transactions` | Admin or Employee |
| GET, POST | `/api/orders` | Authenticated |
| GET `/api/orders/{id}`, `/api/orders/{id}/history`; PATCH `/api/orders/{id}/status` | Authenticated |
| GET | `/api/analytics/overview` | Admin |

Order requests contain a customer ID and product IDs with quantities. The server loads prices from the catalogue; clients do not submit order prices.

## Screenshots

The [screenshot gallery](OrderFlow-Screenshots/index.html) contains 15 captures covering the sign-in screen, dashboard, customers, products, inventory, order creation and history, analytics, Swagger, Docker containers, and PostgreSQL schema. The guest order reference images below were supplied during UI review; the live guest view now blurs order items and totals until sign-in.

![Guest orders list reference](OrderFlow-Screenshots/14-guest-orders-reference.png)

![Guest order details reference](OrderFlow-Screenshots/15-guest-order-detail-reference.png)

![RalseiFlow API documentation](OrderFlow-Screenshots/01-swagger-overview.png)

![Operations dashboard](OrderFlow-Screenshots/03-dashboard.png)

![Order status history](OrderFlow-Screenshots/09-order-lifecycle.png)

![Date-filtered analytics](OrderFlow-Screenshots/10-analytics.png)

## Checks

Run `TESTLOCALLY.bat` on Windows or `./RUNLOCALLY.sh Test` on Linux. The automated xUnit project covers domain rules and request validators. The startup scripts additionally exercise registration and login, customer and product creation, receipts, order pricing and reservations, status transitions, cancellation, inventory history, and analytics.

This is a portfolio project. API integration and concurrency stress coverage are limited, and the application is not presented as a production deployment.
