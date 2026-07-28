using LexisNexis.ProductCatalogManagementSystem.API.Middlewares;
using LexisNexis.ProductCatalogManagementSystem.API.Models;
using LexisNexis.ProductCatalogManagementSystem.API.Repository;
using LexisNexis.ProductCatalogManagementSystem.API.Repository.Implementations;
using LexisNexis.ProductCatalogManagementSystem.API.Repository.Interfaces;
using LexisNexis.ProductCatalogManagementSystem.API.Services;
using LexisNexis.ProductCatalogManagementSystem.API.Utilities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("ProductCatalogDb"));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductSearchEngine, ProductSearchEngine>();
builder.Services.AddSingleton<SearchCacheService>();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:4200", 
                "http://localhost:57522", 
                "http://localhost:5008",
                "https://localhost:7044",
                "http://localhost:5008") // Angular dev server
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowAnyOrigin();
        });
});

var app = builder.Build();

app.UseMiddleware<RequestValidationMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAngularDev");

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Catalog API v1");
    c.RoutePrefix = string.Empty; // Swagger at root (http://localhost:<port>/)
});

app.MapControllers();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { Id = 1, Name = "Electronics", Description = "Devices and gadgets" },
            new Category { Id = 2, Name = "Books", Description = "Printed and digital reading material" },
            new Category { Id = 3, Name = "Computers", Description = "Desktops, laptops, and accessories", ParentCategoryId = 1 },
            new Category { Id = 4, Name = "Smartphones", Description = "Mobile phones and accessories", ParentCategoryId = 1 },
            new Category { Id = 5, Name = "Cameras", Description = "Digital cameras and photography gear", ParentCategoryId = 1 },
            new Category { Id = 6, Name = "Fiction", Description = "Novels and stories", ParentCategoryId = 2 },
            new Category { Id = 7, Name = "Non-Fiction", Description = "Biographies, history, and factual books", ParentCategoryId = 2 },
            new Category { Id = 8, Name = "Children's Books", Description = "Books for kids and young readers", ParentCategoryId = 2 },
            new Category { Id = 9, Name = "Clothing", Description = "Apparel for men, women, and children" },
            new Category { Id = 10, Name = "Men's Clothing", Description = "Apparel for men", ParentCategoryId = 9 },
            new Category { Id = 11, Name = "Women's Clothing", Description = "Apparel for women", ParentCategoryId = 9 },
            new Category { Id = 12, Name = "Home & Kitchen", Description = "Furniture, appliances, and kitchenware" },
            new Category { Id = 13, Name = "Furniture", Description = "Indoor and outdoor furniture", ParentCategoryId = 12 },
            new Category { Id = 14, Name = "Appliances", Description = "Home and kitchen appliances", ParentCategoryId = 12 },
            new Category { Id = 15, Name = "Sports & Outdoors", Description = "Sporting goods and outdoor equipment" },
            new Category { Id = 16, Name = "Fitness Equipment", Description = "Exercise machines and gear", ParentCategoryId = 15 },
            new Category { Id = 17, Name = "Camping & Hiking", Description = "Outdoor adventure gear", ParentCategoryId = 15 },
            new Category { Id = 18, Name = "Toys & Games", Description = "Children's toys and board games" },
            new Category { Id = 19, Name = "Beauty & Personal Care", Description = "Cosmetics, skincare, and grooming products" },
            new Category { Id = 20, Name = "Automotive", Description = "Car parts, accessories, and tools" }
        );

    }

    if (!context.Products.Any())
    {
        context.Products.AddRange(
            // Electronics
            new Product { Id = 1, Name = "Laptop Pro 15", Description = "High-performance laptop", SKU = "ELEC-LAP-001", Price = 1299.99m, Quantity = 10, CategoryId = 3 },
            new Product { Id = 2, Name = "Gaming Desktop X", Description = "Powerful gaming desktop", SKU = "ELEC-DESK-002", Price = 1599.99m, Quantity = 5, CategoryId = 3 },
            new Product { Id = 3, Name = "Smartphone Ultra", Description = "Flagship smartphone", SKU = "ELEC-PHONE-003", Price = 999.99m, Quantity = 20, CategoryId = 4 },
            new Product { Id = 4, Name = "Budget Smartphone", Description = "Affordable smartphone", SKU = "ELEC-PHONE-004", Price = 299.99m, Quantity = 30, CategoryId = 4 },
            new Product { Id = 5, Name = "DSLR Camera Pro", Description = "Professional DSLR camera", SKU = "ELEC-CAM-005", Price = 1199.99m, Quantity = 8, CategoryId = 5 },
            new Product { Id = 6, Name = "Mirrorless Camera Lite", Description = "Compact mirrorless camera", SKU = "ELEC-CAM-006", Price = 799.99m, Quantity = 12, CategoryId = 5 },

            // Books
            new Product { Id = 7, Name = "Epic Fantasy Novel", Description = "Best-selling fantasy book", SKU = "BOOK-FIC-007", Price = 19.99m, Quantity = 50, CategoryId = 6 },
            new Product { Id = 8, Name = "Historical Biography", Description = "Biography of a famous figure", SKU = "BOOK-NF-008", Price = 24.99m, Quantity = 40, CategoryId = 7 },
            new Product { Id = 9, Name = "Children’s Adventure", Description = "Fun book for kids", SKU = "BOOK-CH-009", Price = 12.99m, Quantity = 60, CategoryId = 8 },
            new Product { Id = 10, Name = "Science Textbook", Description = "Educational science book", SKU = "BOOK-NF-010", Price = 49.99m, Quantity = 25, CategoryId = 7 },

            // Clothing
            new Product { Id = 11, Name = "Men’s T-Shirt", Description = "Cotton crew neck", SKU = "CLO-MEN-011", Price = 14.99m, Quantity = 100, CategoryId = 10 },
            new Product { Id = 12, Name = "Men’s Jeans", Description = "Slim fit denim", SKU = "CLO-MEN-012", Price = 39.99m, Quantity = 60, CategoryId = 10 },
            new Product { Id = 13, Name = "Women’s Dress", Description = "Casual summer dress", SKU = "CLO-WOM-013", Price = 49.99m, Quantity = 40, CategoryId = 11 },
            new Product { Id = 14, Name = "Women’s Jacket", Description = "Stylish leather jacket", SKU = "CLO-WOM-014", Price = 89.99m, Quantity = 20, CategoryId = 11 },

            // Home & Kitchen
            new Product { Id = 15, Name = "Sofa Set", Description = "Comfortable 3-piece sofa", SKU = "HOME-FUR-015", Price = 799.99m, Quantity = 5, CategoryId = 13 },
            new Product { Id = 16, Name = "Dining Table", Description = "Wooden dining table", SKU = "HOME-FUR-016", Price = 499.99m, Quantity = 7, CategoryId = 13 },
            new Product { Id = 17, Name = "Microwave Oven", Description = "Compact microwave", SKU = "HOME-APP-017", Price = 149.99m, Quantity = 15, CategoryId = 14 },
            new Product { Id = 18, Name = "Blender", Description = "High-speed blender", SKU = "HOME-APP-018", Price = 89.99m, Quantity = 25, CategoryId = 14 },

            // Sports & Outdoors
            new Product { Id = 19, Name = "Treadmill", Description = "Foldable treadmill", SKU = "SPORT-FIT-019", Price = 699.99m, Quantity = 6, CategoryId = 16 },
            new Product { Id = 20, Name = "Dumbbell Set", Description = "Adjustable dumbbells", SKU = "SPORT-FIT-020", Price = 129.99m, Quantity = 20, CategoryId = 16 },
            new Product { Id = 21, Name = "Camping Tent", Description = "4-person waterproof tent", SKU = "SPORT-CAMP-021", Price = 199.99m, Quantity = 10, CategoryId = 17 },
            new Product { Id = 22, Name = "Hiking Backpack", Description = "Durable hiking backpack", SKU = "SPORT-CAMP-022", Price = 79.99m, Quantity = 15, CategoryId = 17 },

            // Toys & Games
            new Product { Id = 23, Name = "Board Game Classic", Description = "Family board game", SKU = "TOY-GAME-023", Price = 29.99m, Quantity = 50, CategoryId = 18 },
            new Product { Id = 24, Name = "Action Figure", Description = "Collectible toy", SKU = "TOY-FIG-024", Price = 19.99m, Quantity = 70, CategoryId = 18 },
            new Product { Id = 25, Name = "Puzzle Set", Description = "1000-piece puzzle", SKU = "TOY-PUZ-025", Price = 14.99m, Quantity = 80, CategoryId = 18 },

            // Beauty & Personal Care
            new Product { Id = 26, Name = "Face Cream", Description = "Moisturizing cream", SKU = "BEAUTY-SKIN-026", Price = 24.99m, Quantity = 40, CategoryId = 19 },
            new Product { Id = 27, Name = "Shampoo", Description = "Herbal shampoo", SKU = "BEAUTY-HAIR-027", Price = 12.99m, Quantity = 60, CategoryId = 19 },
            new Product { Id = 28, Name = "Perfume", Description = "Luxury fragrance", SKU = "BEAUTY-PERF-028", Price = 59.99m, Quantity = 30, CategoryId = 19 },

            // Automotive
            new Product { Id = 29, Name = "Car Tire", Description = "All-season tire", SKU = "AUTO-TIRE-029", Price = 99.99m, Quantity = 40, CategoryId = 20 },
            new Product { Id = 30, Name = "Car Battery", Description = "12V car battery", SKU = "AUTO-BATT-030", Price = 129.99m, Quantity = 25, CategoryId = 20 },
            new Product { Id = 31, Name = "Engine Oil", Description = "Synthetic motor oil", SKU = "AUTO-OIL-031", Price = 39.99m, Quantity = 50, CategoryId = 20 },

            // More Electronics
            new Product { Id = 32, Name = "Wireless Headphones", Description = "Noise-cancelling headphones", SKU = "ELEC-AUD-032", Price = 199.99m, Quantity = 30, CategoryId = 1 },
            new Product { Id = 33, Name = "Smartwatch", Description = "Fitness tracking smartwatch", SKU = "ELEC-WEAR-033", Price = 249.99m, Quantity = 25, CategoryId = 1 },
            new Product { Id = 34, Name = "Tablet 10\"", Description = "10-inch tablet device", SKU = "ELEC-TAB-034", Price = 349.99m, Quantity = 20, CategoryId = 1 },
            new Product { Id = 35, Name = "Bluetooth Speaker", Description = "Portable speaker", SKU = "ELEC-AUD-035", Price = 99.99m, Quantity = 40, CategoryId = 1 },

            // Extra Books
            new Product { Id = 36, Name = "Cookbook Deluxe", Description = "Recipes and cooking tips", SKU = "BOOK-NF-036", Price = 29.99m, Quantity = 35, CategoryId = 7 },
            new Product { Id = 37, Name = "Mystery Thriller", Description = "Suspense novel", SKU = "BOOK-FIC-037", Price = 17.99m, Quantity = 45, CategoryId = 6 },
            new Product { Id = 38, Name = "Children’s Coloring Book", Description = "Fun coloring activities for kids", SKU = "BOOK-CH-038", Price = 9.99m, Quantity = 70, CategoryId = 8 },
            new Product { Id = 39, Name = "Tech Reference Guide", Description = "Comprehensive IT reference manual", SKU = "BOOK-NF-039", Price = 59.99m, Quantity = 20, CategoryId = 7 },

            // Clothing extras
            new Product { Id = 40, Name = "Men’s Hoodie", Description = "Warm fleece hoodie", SKU = "CLO-MEN-040", Price = 34.99m, Quantity = 50, CategoryId = 10 },
            new Product { Id = 41, Name = "Women’s Sneakers", Description = "Comfortable running shoes", SKU = "CLO-WOM-041", Price = 69.99m, Quantity = 35, CategoryId = 11 },

            // Home & Kitchen extras
            new Product { Id = 42, Name = "Coffee Maker", Description = "Automatic drip coffee machine", SKU = "HOME-APP-042", Price = 129.99m, Quantity = 15, CategoryId = 14 },
            new Product { Id = 43, Name = "Air Fryer", Description = "Healthy cooking appliance", SKU = "HOME-APP-043", Price = 149.99m, Quantity = 18, CategoryId = 14 },
            new Product { Id = 44, Name = "Bookshelf", Description = "Wooden 5-tier bookshelf", SKU = "HOME-FUR-044", Price = 199.99m, Quantity = 10, CategoryId = 13 },

            // Sports & Outdoors extras
            new Product { Id = 45, Name = "Yoga Mat", Description = "Non-slip exercise mat", SKU = "SPORT-FIT-045", Price = 29.99m, Quantity = 40, CategoryId = 16 },
            new Product { Id = 46, Name = "Mountain Bike", Description = "21-speed mountain bike", SKU = "SPORT-CAMP-046", Price = 499.99m, Quantity = 8, CategoryId = 17 },

            // Toys & Games extras
            new Product { Id = 47, Name = "Remote Control Car", Description = "High-speed RC car", SKU = "TOY-RC-047", Price = 59.99m, Quantity = 25, CategoryId = 18 },
            new Product { Id = 48, Name = "Stuffed Animal", Description = "Soft plush toy", SKU = "TOY-PLUSH-048", Price = 19.99m, Quantity = 60, CategoryId = 18 },

            // Beauty & Personal Care extras
            new Product { Id = 49, Name = "Hair Dryer", Description = "Professional ionic hair dryer", SKU = "BEAUTY-HAIR-049", Price = 79.99m, Quantity = 20, CategoryId = 19 },
            new Product { Id = 50, Name = "Lipstick Set", Description = "Matte lipstick collection", SKU = "BEAUTY-MAKE-050", Price = 39.99m, Quantity = 30, CategoryId = 19 },

            // Automotive extras
            new Product { Id = 51, Name = "Car Floor Mats", Description = "All-weather floor mats", SKU = "AUTO-MAT-051", Price = 49.99m, Quantity = 25, CategoryId = 20 }
        );
    }
    context.SaveChanges();
}

app.Run();
