using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class IngredientRepository(BakeryDbContext context) : GenericRepository<Ingredient>(context), IIngredientRepository
{
    // include = hämta leverantören i samma fråga, den kan vara null
    public async Task<IReadOnlyList<Ingredient>> ListAllWithSupplierAsync()
    {
        return await context.Ingredients
            .Include(i => i.Supplier)
            .OrderBy(i => i.ItemNumber)
            .ToListAsync();
    }
}
