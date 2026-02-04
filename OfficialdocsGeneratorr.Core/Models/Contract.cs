using System;

namespace OfficialDocsGenerator.Core.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public string Customer { get; set; }
        public string Executor { get; set; }
        public decimal Amount { get; set; }
        public DateTime ContractDate { get; set; }
        public DateTime ValidUntil { get; set; }

        public Contract()
        {
            Customer = "";
            Executor = "";
        }
    }
}
