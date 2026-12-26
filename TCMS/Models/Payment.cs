using System;
using System.Collections.Generic;
using System.Text;

namespace TCMS.Models{
    public class Payment { 
        public int PaymentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public int RegistrationId { get; set; }
        public Registration Registration { get; set; }

    }
}
