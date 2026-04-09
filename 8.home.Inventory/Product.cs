using System;
using System.Collections.Generic;
using System.Text;

namespace _8.home.Inventory
{
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public override string ToString() => $"Məhsul: {Name}, Qiymət: {Price} AZN";
    }

    public class User
    {
        public string Username { get; set; }
        public int Age { get; set; }

        public override string ToString() => $"İstifadəçi: {Username}, Yaş: {Age}";
    }
}