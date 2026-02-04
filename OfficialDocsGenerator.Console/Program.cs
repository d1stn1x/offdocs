using System;
using System.Text;
using OfficialDocsGenerator.Core.Data;
using OfficialDocsGenerator.Core.Models;
using OfficialDocsGenerator.Core.Services;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("ГЕНЕРАЦИЯ ДОГОВОРА\n");

Console.Write("Заказчик: ");
string customer = Console.ReadLine();

Console.Write("Исполнитель: ");
string executor = Console.ReadLine();

Console.Write("Сумма: ");
decimal amount = decimal.Parse(Console.ReadLine().Replace(",", "."));

Contract contract = new Contract();
contract.Customer = customer;
contract.Executor = executor;
contract.Amount = amount;
contract.ContractDate = DateTime.Today;
contract.ValidUntil = DateTime.Today.AddMonths(12);

ContractRepository repo = new ContractRepository();

internal class ContractRepository
{
    public ContractRepository()
    {
    }

    internal object Add(Contract contract)
    {
        throw new NotImplementedException();
    }
}

contract.Id = repo.Add(contract);

DocumentService.GenerateAll(contract);

Console.WriteLine("\nДокументы успешно созданы.");
Console.ReadLine();
