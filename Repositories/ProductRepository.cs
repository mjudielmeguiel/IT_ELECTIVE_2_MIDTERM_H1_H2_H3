using IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Models;

namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Repositories
{
    public static class ProductRepository
    {
        public static List<Product> Products { get; set; } = new()
        {
            new Product { Id = 1, Name = "Super Mario Bros (NES)", Price = 450.00m, StockQuantity = 10 },
            new Product { Id = 2, Name = "Zelda Ocarina of Time (N64)", Price = 1200.00m, StockQuantity = 5 },
            new Product { Id = 3, Name = "Sonic Adventure (Dreamcast)", Price = 650.00m, StockQuantity = 8 },
            new Product { Id = 4, Name = "Final Fantasy VII (PS1)", Price = 900.00m, StockQuantity = 3 },
            new Product { Id = 5, Name = "Street Fighter II (SNES)", Price = 550.00m, StockQuantity = 12 },
            new Product { Id = 6, Name = "Metal Gear Solid (PS1)", Price = 800.00m, StockQuantity = 0 },
            new Product { Id = 7, Name = "Pokemon Red (Gameboy)", Price = 700.00m, StockQuantity = 7 },
            new Product { Id = 8, Name = "Crash Bandicoot (PS1)", Price = 600.00m, StockQuantity = 6 }
        };
    }
}