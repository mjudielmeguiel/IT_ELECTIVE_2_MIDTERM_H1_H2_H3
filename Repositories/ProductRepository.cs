using IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Models;

namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Repositories;

public static class ProductRepository
{
    public static List<Product> Products { get; set; } = new()
    {
        new Product { Id = 1, Name = "Super Mario World", Price = 1299.99m, StockQuantity = 5 },
        new Product { Id = 2, Name = "The Legend of Zelda", Price = 1499.99m, StockQuantity = 3 },
        new Product { Id = 3, Name = "Sonic the Hedgehog", Price = 999.99m, StockQuantity = 8 },
        new Product { Id = 4, Name = "Street Fighter II", Price = 1199.99m, StockQuantity = 4 },
        new Product { Id = 5, Name = "Final Fantasy VI", Price = 1599.99m, StockQuantity = 2 },
        new Product { Id = 6, Name = "Metal Gear Solid", Price = 1399.99m, StockQuantity = 6 },
        new Product { Id = 7, Name = "Castlevania Symphony", Price = 1249.99m, StockQuantity = 7 },
        new Product { Id = 8, Name = "Pokemon Red", Price = 1699.99m, StockQuantity = 1 },
        new Product { Id = 9, Name = "Megaman X", Price = 1099.99m, StockQuantity = 0 }
    };
}