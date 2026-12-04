using PaymentService.Entities;
using PaymentService.Service;
using System.Globalization;
namespace PaymentService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter contract data");
                Console.Write("Number: ");
                int number = int.Parse(Console.ReadLine());
                Console.Write("Date (dd/MM/yyyy): ");
                DateTime date = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Console.Write("Contract value: ");
                double contractValue = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("Enter number of installments: ");
                int installments = int.Parse(Console.ReadLine());
                Contract contract = new Contract(number, date, contractValue);
                ContractService contractService = new ContractService(new PaypalService());
                contractService.ProcessContract(contract, installments);
                Console.WriteLine(contract);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Erro de formato: " + ex.Message);
            }
            catch (OverflowException ex)
            {
                Console.WriteLine("Valor fora do intervalo permitido: " + ex.Message);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine("Entrada nula: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Argumento inválido: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Operação inválida: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro inesperado: " + ex.Message);
            }
        }
    }
}
