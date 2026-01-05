namespace MyWebPhonesApp.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Phone> Phones { get; set; } = new();
    }
}
