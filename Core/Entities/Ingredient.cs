namespace Core.Entities;

// råvara, t.ex. mjöl eller smör
public class Ingredient : BaseEntity
{
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public double PricePerKg { get; set; }
    // stock är hur många kg som finns kvar, minstock är när det är dags att beställa
    public double Stock { get; set; }
    public double MinStock { get; set; }

    // leverantören får vara null, om vi tar bort leverantören ska råvaran finnas kvar
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}
