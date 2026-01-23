namespace MyWebPhonesApp.Cart
{
    public class CartItem
    {
        public int PhoneId {  get; set; }
        public string Name { get; set; } = "";
        public decimal Price{ get; set; }
        public int Quantity{ get; set; }
    }
}
