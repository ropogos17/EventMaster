using iText.IO.Font;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace EventMaster.Classes
{
    public class InvoiceGenerator
    {
        public static byte[] GenerateInvoice()
        {
            using (MemoryStream ms = new())
            {
                PdfWriter writer = new(ms);
                PdfDocument pdf = new(writer);
                Document document = new(pdf);
                document.SetMargins(40, 40, 40, 40);

                PdfFont regular = PdfFontFactory.CreateFont(FontProgramFactory.CreateFont(), "Cp1250");
                PdfFont bold = PdfFontFactory.CreateFont(FontProgramFactory.CreateFont(), "Cp1250");

                // Colors
                Color redColor = new DeviceRgb(217, 33, 32);  // DVSC red
                Color goldColor = new DeviceRgb(200, 150, 0);  // For highlighted text

                // --- Header section ---
                Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 20, 55, 25 }))
                    .UseAllAvailableWidth();

                // Logo
                if (File.Exists("dvsc_logo.png"))
                {
                    Image logo = new Image(ImageDataFactory.Create("dvsc_logo.png"));
                    logo.SetHeight(70);
                    headerTable.AddCell(new Cell().Add(logo).SetBorder(Border.NO_BORDER));
                }
                else
                {
                    // Fallback if no logo file
                    Paragraph logoText = new Paragraph("DVSC")
                        .SetFontColor(redColor)
                        .SetFontSize(20)
                        .SetFont(bold);
                    headerTable.AddCell(new Cell().Add(logoText).SetBorder(Border.NO_BORDER));
                }

                // Seller details
                Cell sellerCell = new Cell().SetBorder(Border.NO_BORDER);
                sellerCell.Add(new Paragraph("DVSC FUTBALL Zrt.").SetFont(bold).SetFontSize(11));
                sellerCell.Add(new Paragraph("4032 Debrecen").SetFont(regular).SetFontSize(10));
                sellerCell.Add(new Paragraph("Nagyerdei park 12. 1. em.").SetFont(regular).SetFontSize(10));
                sellerCell.Add(new Paragraph("Adószám: 11887982-2-09, HU11887982").SetFont(regular).SetFontSize(10));
                headerTable.AddCell(sellerCell);

                // Bank details
                Cell bankCell = new Cell().SetBorder(Border.NO_BORDER);
                bankCell.Add(new Paragraph("Bank neve: -").SetFont(regular).SetFontSize(10).SetTextAlignment(TextAlignment.RIGHT));
                bankCell.Add(new Paragraph("Bankszámlaszám: -").SetFont(regular).SetFontSize(10).SetTextAlignment(TextAlignment.RIGHT));
                headerTable.AddCell(bankCell);

                document.Add(headerTable);

                // Invoice title
                Paragraph invoiceTitle = new Paragraph("ELEKTRONIKUS SZÁMLA")
                    .SetFont(bold)
                    .SetFontSize(18)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginTop(20)
                    .SetMarginBottom(10);
                document.Add(invoiceTitle);

                // Invoice number and info
                Table invoiceInfoTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                    .UseAllAvailableWidth();

                invoiceInfoTable.AddCell(new Cell().Add(new Paragraph("Ez egy elektronikus számla.")
                    .SetFont(regular).SetFontSize(10)).SetBorder(Border.NO_BORDER));

                invoiceInfoTable.AddCell(new Cell().Add(new Paragraph("Sorszám: E-DVSC-2025-2958")
                    .SetFont(regular).SetFontSize(10).SetTextAlignment(TextAlignment.RIGHT)).SetBorder(Border.NO_BORDER));

                document.Add(invoiceInfoTable);
                document.Add(new Paragraph(" ").SetMarginBottom(10));

                // --- Buyer and Payment Info Section ---
                Table buyerPaymentTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                    .UseAllAvailableWidth();

                // Buyer details
                Cell buyerCell = new Cell().SetBorder(Border.NO_BORDER);
                buyerCell.Add(new Paragraph("VEVŐ:").SetFont(bold).SetFontSize(11));
                buyerCell.Add(new Paragraph("Géczi Kornél").SetFont(regular).SetFontSize(10));
                buyerCell.Add(new Paragraph("4031 Debrecen").SetFont(regular).SetFontSize(10));
                buyerCell.Add(new Paragraph("Derék utca 100. X/83.").SetFont(regular).SetFontSize(10));
                buyerPaymentTable.AddCell(buyerCell);

                // Payment details
                Cell paymentCell = new Cell().SetBorder(Border.NO_BORDER);
                Table paymentDetailsTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }));

                paymentDetailsTable.AddCell(new Cell().Add(new Paragraph("Fizetési mód:"))
                    .SetBorder(Border.NO_BORDER).SetPaddingRight(5));
                paymentDetailsTable.AddCell(new Cell().Add(new Paragraph("Otp Simplepay"))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                paymentDetailsTable.AddCell(new Cell().Add(new Paragraph("Teljesítés dátuma:"))
                    .SetBorder(Border.NO_BORDER).SetPaddingRight(5));
                paymentDetailsTable.AddCell(new Cell().Add(new Paragraph("2025.03.01."))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                paymentDetailsTable.AddCell(new Cell().Add(new Paragraph("Kiállítás dátuma:"))
                    .SetBorder(Border.NO_BORDER).SetPaddingRight(5));
                paymentDetailsTable.AddCell(new Cell().Add(new Paragraph("2025.03.01."))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                Cell deadlineCell = new Cell(1, 2).Add(
                    new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 }))
                        .AddCell(new Cell().Add(new Paragraph("Fizetési határidő:"))
                            .SetBorder(Border.NO_BORDER).SetBackgroundColor(goldColor).SetPaddingRight(5))
                        .AddCell(new Cell().Add(new Paragraph("2025.03.01."))
                            .SetBorder(Border.NO_BORDER).SetBackgroundColor(goldColor).SetTextAlignment(TextAlignment.RIGHT))
                        .UseAllAvailableWidth()
                ).SetBorder(Border.NO_BORDER).SetPadding(0);

                paymentDetailsTable.AddCell(deadlineCell);
                paymentCell.Add(paymentDetailsTable);
                buyerPaymentTable.AddCell(paymentCell);

                document.Add(buyerPaymentTable);
                document.Add(new Paragraph(" ").SetMarginBottom(10));

                // --- Items Table ---
                Table itemsTable = new Table(UnitValue.CreatePercentArray(new float[] { 35, 10, 15, 10, 15, 15 }))
                    .UseAllAvailableWidth()
                    .SetBorder(new SolidBorder(1));

                // Header row
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Megnevezés").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Menny.").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Egységár").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Nettó ár").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Áfa").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Áfaérték").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));
                itemsTable.AddHeaderCell(new Cell().Add(new Paragraph("Bruttó ár").SetFont(bold))
                    .SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetPadding(5));

                // Item row
                itemsTable.AddCell(new Cell().Add(new Paragraph("DVSC - FTC").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));
                itemsTable.AddCell(new Cell().Add(new Paragraph("1").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));
                itemsTable.AddCell(new Cell().Add(new Paragraph("1969").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));
                itemsTable.AddCell(new Cell().Add(new Paragraph("1969").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));
                itemsTable.AddCell(new Cell().Add(new Paragraph("27%").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));
                itemsTable.AddCell(new Cell().Add(new Paragraph("531").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));
                itemsTable.AddCell(new Cell().Add(new Paragraph("2500").SetPadding(5))
                    .SetBackgroundColor(ColorConstants.WHITE));

                // Alapár row
                itemsTable.AddCell(new Cell(1, 7).Add(new Paragraph("Alapár").SetPadding(2).SetFontSize(9))
                    .SetBackgroundColor(ColorConstants.WHITE));

                document.Add(itemsTable);

                // --- Totals Section ---
                Table totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 60, 10, 15, 15 }))
                    .UseAllAvailableWidth();

                totalsTable.AddCell(new Cell().Add(new Paragraph("Összesen:").SetFont(bold))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));
                totalsTable.AddCell(new Cell().Add(new Paragraph("1969"))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));
                totalsTable.AddCell(new Cell().Add(new Paragraph("531"))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));
                totalsTable.AddCell(new Cell().Add(new Paragraph("2500"))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));

                // VAT breakdown
                totalsTable.AddCell(new Cell(1, 3).Add(new Paragraph("áfa 27 %: 531"))
                    .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));
                totalsTable.AddCell(new Cell().Add(new Paragraph(""))
                    .SetBorder(Border.NO_BORDER));

                document.Add(totalsTable);

                // Final total
                Paragraph finalTotal = new Paragraph()
                    .Add(new Text("Összesen:\n").SetFont(bold).SetFontSize(14).SetTextAlignment(TextAlignment.RIGHT))
                    .Add(new Text("2 500 HUF").SetFont(bold).SetFontSize(14).SetFontColor(goldColor))
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetMarginTop(20);
                document.Add(finalTotal);

                // Footer text
                Paragraph footerText = new Paragraph(
                    "A fenti összeg a Debreceni Nagyerdei Stadion-üzemeltető Kft., mint megbízott értékesítő számláján kerül bevétele-zésre.")
                    .SetFont(regular)
                    .SetFontSize(9)
                    .SetMarginTop(20);
                document.Add(footerText);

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
