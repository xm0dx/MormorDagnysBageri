using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PostalCodeRepository(BakeryDbContext context) : GenericRepository<PostalCode>(context), IPostalCodeRepository
{
    // null om postnumret inte finns
    public async Task<PostalCode?> FindByCodeAsync(string code)
    {
        return await context.PostalCodes.FirstOrDefaultAsync(p => p.Code == code);
    }
}
