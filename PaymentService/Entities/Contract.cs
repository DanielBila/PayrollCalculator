using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PaymentService.Entities
{
    internal class Contract
    {     
        public int Number { get; set; }
        public DateTime Date { get; set; }
        public double TotalValue { get; set; }
        public List<Installment> Installments = new List<Installment>();
        public Contract(int number, DateTime date, double totalValue)
        {
            Number = number;
            Number = number;
            Date = date;
            TotalValue = totalValue;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in Installments) 
            {
                sb.AppendLine($"{item.DueDate.ToShortDateString()} - {item.Amount.ToString("C2", new CultureInfo("en-us"))}");                
            }
            return sb.ToString();
        }         
    }
}
