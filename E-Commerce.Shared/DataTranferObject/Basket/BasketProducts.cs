namespace E_Commerce.Shared.DataTranferObject.Basket;

public class BasketProducts
{
#nullable disable
    public string Id { get; init; }
    public string Name { get; init; }
    public decimal Price { get; init; }
    public string PictureUrl { get; init; }
    public int Quantity {  get; init; }
}
