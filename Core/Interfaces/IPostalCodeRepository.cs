using Core.Entities;

namespace Core.Interfaces;

// behövs för att hitta ett postnummer som redan finns när vi sparar en leverantör
public interface IPostalCodeRepository : IGenericRepository<PostalCode>
{
    Task<PostalCode?> FindByCodeAsync(string code);
}
