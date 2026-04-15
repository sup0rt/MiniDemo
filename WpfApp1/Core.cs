using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    
    internal class Core
    {
        public static Entities context = new Entities();
    }

    public partial class Product
    {
        public bool isGreat => discountProcent > 10;
    }
}
