using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Decidir.Model
{
    public class CheckoutGenerateHashResponse
    {
        public string operation_id { get; set; }
        public string payment_link { get; set; }
    }
}
