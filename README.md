# 🕹️ Retro Video Game Shop - Point of Sale System
## Course: IT ELECTIVE 2 | Midterm Project

---

## 🎯 Project Theme
**Retro Video Game Store** — A specialized POS system for classic video game merchandise, following all MVC architecture and requirements specifications.

---

## ✅ Requirements Compliance
| Requirement | Status |
|---|---|
| **ASP.NET Core MVC Architecture** | ✅ Fully Implemented |
| **Domain Models vs DTOs** | ✅ Strict Separation; Models never used for form binding |
| **Server-Side Validation** | ✅ Data Annotations + Controller Logic; no client-side JS for validation |
| **In-Memory Storage** | ✅ Static Repositories only; No Database / No Entity Framework |
| **Theme Customization** | ✅ Retro Gaming aesthetic; 9 pre-seeded products; distinct from default template |
| **Git Workflow** | ✅ 3 Required Branches: `main`, `feature/shopping-cart`, `feature/checkout` |

---

## 📦 Implemented User Stories
| User Story | Description |
|---|---|
| **US-01: Product Browsing** | View all products; shows name, price, stock; out-of-stock items are visually greyed out |
| **US-02: Add to Cart** | Use `AddToCartDTO`; validates quantity vs stock; updates quantity if item already exists in cart |
| **US-03: Update Quantity** | Modify quantities in cart; re-validates against available stock |
| **US-04: Remove Item** | Delete items from cart; recalculates total automatically |
| **US-05: Checkout & Payment** | Use `CheckoutFormDTO`; requires customer name; deducts stock; saves transaction; clears cart |
| **US-06: Transaction History** | View all sales records; view full details of each transaction |

---

## 📁 Project Structure

IT_ELECTIVE_2_MIDTERM_H1_H2_H3/
├── Controllers/
│ └── ProductController.cs
├── Models/
│ ├── Product.cs
│ ├── CartItem.cs
│ ├── ShoppingCart.cs
│ └── Transaction.cs
├── Dtos/
│ ├── AddToCartDTO.cs
│ ├── UpdateCartDTO.cs
│ └── CheckoutFormDTO.cs
├── Repositories/
│ ├── ProductRepository.cs
│ └── TransactionRepository.cs
├── Views/
│ ├── Product/
│ │ ├── Catalog.cshtml
│ │ ├── Cart.cshtml
│ │ ├── Checkout.cshtml
│ │ ├── Receipt.cshtml
│ │ ├── History.cshtml
│ │ └── TransactionDetail.cshtml
│ └── Shared/
│ ├── _Layout.cshtml
│ └── Error.cshtml
├── Program.cs
└── README.md

---

## 🚀 How to Run the Application
1. Open the solution file (`IT_ELECTIVE_2_MIDTERM_H1_H2_H3.sln`) in **Visual Studio**
2. Ensure **`Program.cs`** and **`Properties/launchSettings.json`** are configured correctly
3. Click **Build → Rebuild Solution** — confirm "Build succeeded"
4. Press **F5** or click the **Run (▶️)** button
5. The application will open automatically at:

http://localhost:5123/Product/Catalog


---

## 📋 Git Branches
| Branch Name | Purpose |
|---|---|
| **`main`** | Stable, production-ready final code |
| **`feature/shopping-cart`** | Development for US-01 to US-04 (Catalog, Add/Update/Remove Cart) |
| **`feature/checkout`** | Development for US-05 to US-06 (Checkout, Receipt, Transaction History) |

---

## 📝 Notes
- All data is stored **in-memory only** — all transactions and stock will reset when the application restarts
- No database or external services are used
- All business logic and validation runs **server-side only** — no JavaScript used for calculations or validation
- Seed data includes **9 classic retro video game products**
