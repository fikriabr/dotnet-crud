using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Domain;

namespace MyApi.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products");

        group.MapGet("/", async (AppDbContext db) =>
        {
            var products = await db.Products.ToListAsync();
            var message = products.Any() ? "Data retrieved successfully." : "No products available at this time.";
            return Results.Ok(ApiResponse<List<Product>>.Ok(products, message));
        });

        group.MapGet("/{id}", async (int id, AppDbContext db) =>
        {
            var product = await db.Products.FindAsync(id);

            if (product is null)
            {
                return Results.Json(ApiResponse<object>.Fail($"Product with ID {id} not found."), statusCode: 404);
            }

            return Results.Ok(ApiResponse<Product>.Ok(product, "Data retrieved successfully."));
        });

        group.MapPut("/{id}", async (int id, Product p, AppDbContext db) =>
        {
            var product = await db.Products.FindAsync(id);

            if (product is null)
            {
                return Results.Json(ApiResponse<object>.Fail($"Product with ID {id} not found."), statusCode: 404);
            }

            if (p.Price < 0)
                return Results.BadRequest(ApiResponse<object>.Fail("Price must be greater than or equal to 0."));

            if (string.IsNullOrWhiteSpace(p.Name))
                return Results.BadRequest(ApiResponse<object>.Fail("Product name is required."));

            product.Name = p.Name;
            product.Price = p.Price;
            await db.SaveChangesAsync();

            return Results.Ok(ApiResponse<Product>.Ok(product, "Successfully saved data."));
        });

        group.MapPost("/", async (Product p, AppDbContext db) =>
        {
            if (string.IsNullOrEmpty(p.Name))
                return Results.BadRequest(ApiResponse<object>.Fail("Product name is required."));

            db.Products.Add(p);
            await db.SaveChangesAsync();

            // Mengembalikan 201 Created
            return Results.Created($"/products/{p.Id}", ApiResponse<Product>.Ok(p, "Product successfully added."));
        });

        group.MapDelete("/{id}", async Task<Results<NoContent, NotFound<ApiResponse<object>>>> (int id, AppDbContext db) =>
        {
            var p = await db.Products.FindAsync(id);

            if (p is null)
                return TypedResults.NotFound(ApiResponse<object>.Fail("Product not found"));

            db.Products.Remove(p);
            await db.SaveChangesAsync();

            return TypedResults.NoContent();
        });
    }
}