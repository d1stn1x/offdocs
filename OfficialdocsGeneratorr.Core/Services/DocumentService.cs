using System.IO;
using OfficialDocsGenerator.Core.Models;

namespace OfficialDocsGenerator.Core.Services
{
    public static class DocumentService
    {
        public static void GenerateAll(Contract contract)
        {
            if (!Directory.Exists("Output"))
            {
                Directory.CreateDirectory("Output");
            }

            DocxGenerator.Generate(
                "Templates/ContractTemplate.docx",
                "Output/Contract_" + contract.Id + ".docx",
                contract);

            PdfGenerator.Generate(
                "Output/Contract_" + contract.Id + ".pdf",
                contract);
        }
    }
}
