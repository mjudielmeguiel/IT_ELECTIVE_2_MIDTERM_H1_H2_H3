using IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Models;
using IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Dtos;
using IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Controllers;

public class ProductController : Controller
{
    private static readonly ShoppingCart _cart = new();

    public IActionResult Catalog() => View(ProductRepository.Products);

    [HttpPost]
    public IActionResult AddToCart(AddToCartDTO dto)
    {
        var product = ProductRepository.Products.FirstOrDefault(p => p.Id == dto.ProductId);
        if (product == null) return NotFound();

        if (dto.Quantity > product.StockQuantity)
        {
            ModelState.AddModelError(nameof(dto.Quantity), $"Only {product.StockQuantity} available!");
            return View(nameof(Catalog), ProductRepository.Products);
        }

        var existing = _cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existing != null)
        {
            var newQty = existing.Quantity + dto.Quantity;
            if (newQty > product.StockQuantity)
            {
                ModelState.AddModelError(nameof(dto.Quantity), $"Max {product.StockQuantity} only!");
                return View(nameof(Catalog), ProductRepository.Products);
            }
            existing.Quantity = newQty;
        }
        else
        {
            _cart.Items.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = dto.Quantity
            });
        }
        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Cart() => View(_cart);

    [HttpPost]
    public IActionResult UpdateCart(UpdateCartDTO dto)
    {
        var product = ProductRepository.Products.FirstOrDefault(p => p.Id == dto.ProductId);
        var item = _cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (product == null || item == null) return RedirectToAction(nameof(Cart));

        if (dto.NewQuantity > product.StockQuantity)
        {
            ModelState.AddModelError(nameof(dto.NewQuantity), $"Only {product.StockQuantity} available!");
            return View(nameof(Cart), _cart);
        }

        if (dto.NewQuantity < 1)
            _cart.Items.Remove(item);
        else
            item.Quantity = dto.NewQuantity;

        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Remove(int productId)
    {
        _cart.Items.RemoveAll(i => i.ProductId == productId);
        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Checkout()
    {
        if (!_cart.Items.Any())
        {
            TempData["Error"] = "Cart is empty!";
            return RedirectToAction(nameof(Cart));
        }
        return View(new CheckoutFormDTO());
    }

    [HttpPost]
    public IActionResult ProcessCheckout(CheckoutFormDTO dto)
    {
        if (!_cart.Items.Any())
        {
            TempData["Error"] = "Cart is empty!";
            return RedirectToAction(nameof(Cart));
        }
        if (!ModelState.IsValid) return View(nameof(Checkout), dto);

        foreach (var item in _cart.Items)
        {
            var prod = ProductRepository.Products.First(p => p.Id == item.ProductId);
            if (item.Quantity > prod.StockQuantity)
            {
                ModelState.AddModelError("", $"Insufficient stock for {prod.Name}!");
                return View(nameof(Checkout), dto);
            }
        }

        foreach (var item in _cart.Items)
        {
            var prod = ProductRepository.Products.First(p => p.Id == item.ProductId);
            prod.StockQuantity -= item.Quantity;
        }

        var transaction = new Transaction
        {
            TransactionId = TransactionRepository.GetNextId(),
            CustomerName = dto.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            TotalAmount = _cart.GrandTotal,
            PurchasedItems = new List<CartItem>(_cart.Items)
        };
        TransactionRepository.Transactions.Add(transaction);
        _cart.Items.Clear();

        return RedirectToAction(nameof(Receipt), new { id = transaction.TransactionId });
    }

    public IActionResult Receipt(int id)
    {
        var transaction = TransactionRepository.Transactions.FirstOrDefault(t => t.TransactionId == id);
        if (transaction == null) return NotFound();
        return View(transaction);
    }

    public IActionResult History() => View(TransactionRepository.Transactions);

    public IActionResult TransactionDetail(int id) => Receipt(id);

    public IActionResult Error() => View();
}