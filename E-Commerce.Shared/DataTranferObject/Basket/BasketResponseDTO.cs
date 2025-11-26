namespace E_Commerce.Shared.DataTranferObject.Basket;
public class BasketResponseDTO
{

    public string Id { get; set; }
    public ICollection<BasketProducts> basketproducts { get; set; }
}
