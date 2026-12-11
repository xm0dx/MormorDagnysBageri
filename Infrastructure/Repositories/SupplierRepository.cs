using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SupplierRepository(BakeryDbContext context) : GenericRepository<Supplier>(context), ISupplierRepository
{
    // include = hämta postnumret i samma fråga så vi kan visa orten
    public async Task<IReadOnlyList<Supplier>> ListAllWithPostalCodeAsync()
    {
        return await context.Suppliers
            .Include(s => s.PostalCode)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
}
