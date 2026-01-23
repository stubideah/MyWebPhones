namespace MyWebPhonesApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedAt {  get; set; } = DateTime.Now;
        public string CustomerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";

        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalPrice { get; set; }


    }
}
