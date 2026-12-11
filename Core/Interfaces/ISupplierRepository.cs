using Core.Entities;

namespace Core.Interfaces;

// allt som det generiska har, plus en lista där postnumret följer med
public interface ISupplierRepository : IGenericRepository<Supplier>
{
    Task<IReadOnlyList<Supplier>> ListAllWithPostalCodeAsync();
}
