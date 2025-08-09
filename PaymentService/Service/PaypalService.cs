using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PaymentService.Service
{
    internal class PaypalService : IOnlinePaymentService
    {
        public double PaymentFee(double amount)
        {
            return amount * 1.02;
        }
        public double Interest(double amount, int months)
        {
            return  amount * 0.01 * months + amount ;   
        }
    }
}
