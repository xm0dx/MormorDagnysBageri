namespace Core.Entities;

// postnummer och ort för sig så att orten bara skrivs en gång
public class PostalCode : BaseEntity
{
    public required string Code { get; set; }
    public required string City { get; set; }
    public List<Supplier> Suppliers { get; set; } = [];
}
