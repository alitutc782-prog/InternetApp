
using System;

namespace OnlineStore
{
    public class FoodProduct : Product
    {
        public DateTime ExpireDate { get; set; }

        public void CheckExpireDate()
        {
            if (ExpireDate < DateTime.Now)
            {
                Console.WriteLine("Mahsulotning yaroqlilik muddati tugagan!");
            }
            else
            {
                Console.WriteLine("Mahsulot hali yaroqli.");
            }
        }
    }
}
