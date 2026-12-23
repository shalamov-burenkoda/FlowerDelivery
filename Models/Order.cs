namespace FlowerDelivery.Models
{
    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; }
        public Bouquet Bouquet { get; set; }
        public DateTime OrderDate { get; set; }
        public string DeliveryAddress { get; set; }
    }
}