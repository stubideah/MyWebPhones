namespace MyWebPhonesApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int PhoneId { get; set; }
        public string PhoneName { get; set; } = "";

        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
