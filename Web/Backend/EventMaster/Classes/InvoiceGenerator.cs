using EventMaster.Models;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace EventMaster.Classes
{
    public class InvoiceGenerator
    {
        public byte[] GenerateInvoice(Event @event)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Initialize PDF document
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                pdf.SetDefaultPageSize(PageSize.A4);
                pdf.GetDocumentInfo().SetAuthor("EventMaster GmbH.");
                pdf.GetDocumentInfo().SetTitle("E-SZÁMLA");
                pdf.GetDocumentInfo().SetCreator("EventMaster GmbH.");
                pdf.GetDocumentInfo().SetProducer("EventMaster GmbH.");
                Document document = new Document(pdf, PageSize.A4);
                document.SetMargins(50, 50, 50, 50);

                // Fonts
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD, PdfEncodings.UTF8);
                PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA, PdfEncodings.UTF8);
                PdfFont mediumFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA, PdfEncodings.UTF8);
                PdfFont lightFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA, PdfEncodings.UTF8);

                // Logo
                string logoPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Images", "only_logo.png");
                ImageData imageData = ImageDataFactory.Create(logoPath);
                Image logo = new Image(imageData);
                logo.SetWidth(242.8f);
                logo.SetHeight(242.8f);
                logo.SetRelativePosition(25.2f, 19.5f, 0, 0);
                document.Add(logo);

                document.Close();
                return ms.ToArray();
            }
        }
    }

    public class InvoiceModel
    {
        public string InvoiceNumber { get; set; } = "E-DVSC-2025-2958";
        public string BuyerName { get; set; } = "Géczi Kornél";
        public string BuyerAddress1 { get; set; } = "4031 Debrecen";
        public string BuyerAddress2 { get; set; } = "Derék utca 100. X/83.";
        public string PaymentMethod { get; set; } = "Otp Simplepay";
        public DateTime IssueDate { get; set; } = new DateTime(2025, 3, 1);
        public DateTime DueDate { get; set; } = new DateTime(2025, 3, 1);
        public DateTime FulfillmentDate { get; set; } = new DateTime(2025, 3, 1);
        public decimal NetAmount { get; set; } = 1969;
        public decimal VatRate { get; set; } = 27;
        public decimal VatAmount { get; set; } = 531;
        public decimal GrossAmount { get; set; } = 2500;
        public string ItemDescription { get; set; } = "DVSC - FTC";
        public int Quantity { get; set; } = 1;
    }
}
