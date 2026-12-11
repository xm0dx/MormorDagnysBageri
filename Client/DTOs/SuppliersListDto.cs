namespace Client.DTOs;

// bara det som listan visar, vyn ska inte se entiteten
public class SuppliersListDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string ContactPerson { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public required string Address { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
}
