namespace Client.DTOs;

// en rad i råvarulistan
public class IngredientsListDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public double PricePerKg { get; set; }
    public double Stock { get; set; }
    public double MinStock { get; set; }
    public int? SupplierId { get; set; }
    public required string SupplierName { get; set; }
}
