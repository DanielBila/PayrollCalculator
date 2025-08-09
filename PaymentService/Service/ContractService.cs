using PaymentService.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PaymentService.Service
{
    internal class ContractService
    {
        private IOnlinePaymentService _onlinePaymentService;
        public ContractService(IOnlinePaymentService onlinePaymentService)
        {
            _onlinePaymentService = onlinePaymentService;
        }
        public void ProcessContract(Contract contract,int months)
        {
            for (int i = 0; i < months; i++) 
            {
                double value = contract.TotalValue / months;
                double valueWithFee = _onlinePaymentService.PaymentFee(value);
                double valueWithFeeAndInterest = _onlinePaymentService.Interest(valueWithFee, i + 1);
                contract.Installments.Add(new Installment(contract.Date.AddMonths(i+1),valueWithFeeAndInterest));                            
            }
        }
    }
}




