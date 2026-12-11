using Core.Entities;

namespace Core.Interfaces;

// som det generiska, plus en lista där leverantören följer med
public interface IIngredientRepository : IGenericRepository<Ingredient>
{
    Task<IReadOnlyList<Ingredient>> ListAllWithSupplierAsync();
}
