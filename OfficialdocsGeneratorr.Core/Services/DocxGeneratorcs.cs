using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OfficialDocsGenerator.Core.Models;

namespace OfficialDocsGenerator.Core.Services
{
    public static class DocxGenerator
    {
        public static void Generate(string templatePath, string outputPath, Contract contract)
        {
            File.Copy(templatePath, outputPath, true);

            using (WordprocessingDocument doc =
                WordprocessingDocument.Open(outputPath, true))
            {
                Body body = doc.MainDocumentPart.Document.Body;

                foreach (Text text in body.Descendants<Text>())
                {
                    text.Text = text.Text
                        .Replace("{Customer}", contract.Customer)
                        .Replace("{Executor}", contract.Executor)
                        .Replace("{Amount}", contract.Amount.ToString("F2"))
                        .Replace("{ContractDate}", contract.ContractDate.ToShortDateString())
                        .Replace("{ValidUntil}", contract.ValidUntil.ToShortDateString());
                }
            }
        }
    }
}
