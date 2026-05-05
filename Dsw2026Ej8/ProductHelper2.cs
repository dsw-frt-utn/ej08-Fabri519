using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
      public partial class ProductHelper
        {
            private string FormatearMoneda(decimal amount)
            {
                return amount.ToString("C");
            }
        }
    
}
