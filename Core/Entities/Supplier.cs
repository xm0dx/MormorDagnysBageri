namespace Core.Entities;

// leverantör som vi köper råvaror av
public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string ContactPerson { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required string AddressLine { get; set; }
    public int PostalCodeId { get; set; }
    public PostalCode PostalCode { get; set; } = null!;

    // en leverantör kan ha många råvaror
    public List<Ingredient> Ingredients { get; set; } = [];
}
