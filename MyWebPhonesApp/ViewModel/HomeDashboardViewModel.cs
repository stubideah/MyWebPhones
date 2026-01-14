using MyWebPhonesApp.Models;

namespace MyWebPhonesApp.ViewModel
{
    public class HomeDashboardViewModel
    {
        public List<Phone> LastPhones { get; set; } = new();
        public int TotalPhones {  get; set; }
        public int TotalBrands {  get; set; }
        public int TotalCategories {  get; set; }
    }
}
