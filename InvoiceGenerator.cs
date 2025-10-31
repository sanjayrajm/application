using System;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using QRCoder;
using System.IO;
using System.Collections.Generic;

namespace EnterprisePOS
{
    public static class InvoiceGenerator
    {
        public static void Generate(string billNo, string customerName, string customerPhone, List<dynamic> items, double subtotal, double gst, double total, string branchName)
        {
            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
            var font = new XFont("Arial", 12, XFontStyle.Regular);
            var y = 40;
            gfx.DrawString("P. MUTHUGANESAN NADAR TEXTILES AND READYMADES", new XFont("Arial", 14, XFontStyle.Bold), XBrushes.Black, new XRect(40, y, page.Width.Point, 20), XStringFormats.TopLeft); y += 30;
            gfx.DrawString($"Bill No: {billNo}", font, XBrushes.Black, new XRect(40, y, page.Width.Point, 20), XStringFormats.TopLeft); y += 20;
            // Minimal invoice generation for demo
            doc.Save($"{billNo}.pdf");
            doc.Close();
        }
    }
}