# Product Management App

A full-stack application for managing products with ASP.NET Core Web API and Angular Material UI.  
Features include product listing, filtering, pagination, category management, and CRUD operations.

---

## 🚀 Technologies
- **Backend:** ASP.NET Core Web API
- **Frontend:** Angular + Angular Material
- **Database:** SQL Server (or your configured provider)
- **Caching:** In-memory cache for product queries

---

## 📂 Project Structure
- **Web Project (Angular)**: UI for product management
- **API Project (ASP.NET Core)**: RESTful endpoints for products and categories
- **Shared DTOs**: Strongly typed data transfer objects between frontend and backend

---

## ⚙️ Setup Instructions

### 1. Clone the repository

git clone https://github.com/your-username/product-management-app.git
cd product-management-app
2. Open Solution
Open the solution in Visual Studio (or Rider).

Set API and Web projects as startup projects.

Install developer certificates:

bash
dotnet dev-certs https --trust
Run the solution. Both the API and Web projects will start automatically.

📖 Features
Product listing with Angular Material table

Server-side pagination and filtering

Category dropdown with distinct names

Add, edit, and delete products

Error page with Material design

Integrated caching on the backend

🛠 API Endpoints
GET /api/products – Fetch products with pagination and filters

POST /api/products – Add a new product

PUT /api/products/{id} – Update an existing product

DELETE /api/products/{id} – Delete a product

GET /api/categories – Fetch categories

📌 Notes
Ensure both API and Web projects are set as startup projects.

Certificates are required for HTTPS communication between Angular and ASP.NET Core.

Adjust 
