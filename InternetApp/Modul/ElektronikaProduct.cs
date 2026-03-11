using System;

namespace OnlineStore
{
    class Program
    {
        static void Main(string[] args)
        {
            ElektronikaProduct phone = new ElektronikaProduct(); 
            phone.Name = "iPhone";
            phone.Category = "Elektronika";
            phone.SetPrice(999);
            phone.WarrantyPeriod = 12;

            phone.ShowProductInfo();
            phone.ShowWarranty();

            Console.WriteLine();

            FoodProduct bread = new FoodProduct();
            bread.Name = "Non";
            bread.Category = "Oziq-ovqat";
            bread.SetPrice(1.5m);
            bread.ExpireDate = new DateTime(2026, 1, 1);

            bread.ShowProductInfo();
            bread.CheckExpireDate();
        }
    }
}
