using System;

namespace OnlineStore
{
    public class Product
    {
        private decimal price;

        public string Name { get; set; }
        public string Category { get; set; }

        public void SetPrice(decimal price)
        {
            if (price > 0)
            {
                this.price = price;
            }
        }

        public decimal GetPrice()
        {
            return price;
        }

        public void ShowProductInfo()
        {
            Console.WriteLine($"Nomi: {Name}");
            Console.WriteLine($"Kategoriya: {Category}");
            Console.WriteLine($"Narxi: {price}");
        }
    }
}
