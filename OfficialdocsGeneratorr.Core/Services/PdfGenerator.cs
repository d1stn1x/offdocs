using PdfSharp.Drawing;
using PdfSharp.Pdf;
using OfficialDocsGenerator.Core.Models;

namespace OfficialDocsGenerator.Core.Services
{
    public static class PdfGenerator
    {
        public static void Generate(string path, Contract contract)
        {
            PdfDocument document = new PdfDocument();
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont font = new XFont("Arial", 12);

            int y = 40;

            gfx.DrawString("ДОГОВОР", font, XBrushes.Black, 40, y);
            y += 25;
            gfx.DrawString("Заказчик: " + contract.Customer, font, XBrushes.Black, 40, y);
            y += 25;
            gfx.DrawString("Исполнитель: " + contract.Executor, font, XBrushes.Black, 40, y);
            y += 25;
            gfx.DrawString("Сумма: " + contract.Amount.ToString("F2"), font, XBrushes.Black, 40, y);
            y += 25;
            gfx.DrawString("Дата: " + contract.ContractDate.ToShortDateString(), font, XBrushes.Black, 40, y);
            y += 25;
            gfx.DrawString("Действует до: " + contract.ValidUntil.ToShortDateString(), font, XBrushes.Black, 40, y);

            document.Save(path);
        }
    }
}
