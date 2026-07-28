# 🏗️ Solution Architecture

This document provides an overview of the architecture for the **Product Management App**, covering backend, frontend, and integration layers.

---

## 📐 High-Level Architecture


---

## 🔹 Components

### 1. **Web Project (Angular)**
- Provides the **UI layer** using Angular and Angular Material.
- Features:
  - Product listing with Material table
  - Filtering, searching, and pagination
  - Error page and navigation
  - Add/Edit/Delete product forms

### 2. **API Project (ASP.NET Core)**
- Provides the **backend services**.
- Features:
  - RESTful endpoints for products and categories
  - DTOs for structured data transfer
  - In-memory caching for product queries
  - Pagination and filtering support

### 3. **Database Layer**
- SQL Server (or configured provider).
- Managed via **Entity Framework Core**.
- Handles persistence of products, categories, and metadata.

---

## 🔄 Data Flow

1. **User Interaction**  
   User interacts with Angular UI (e.g., search, filter, paginate).

2. **Frontend Request**  
   Angular service calls the API with query parameters (`pageNumber`, `pageSize`, `name`, `categoryId`).

3. **Backend Processing**  
   - API queries the database via EF Core.
   - Results are mapped into `ProductDto`.
   - Response includes `Items` and `TotalCount`.

4. **Frontend Rendering**  
   - Angular receives the paged result.
   - `MatTableDataSource` binds to `Items`.
   - `MatPaginator` uses `TotalCount` for pagination.

---

## ⚙️ Setup & Execution

1. Open the solution in **Visual Studio**.
2. Set **API** and **Web** projects as startup projects.
3. Install developer certificates:
   ```bash
   dotnet dev-certs https --trust
