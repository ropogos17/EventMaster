using EventMaster.Models;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Draw;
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
            using (MemoryStream ms = new())
            {
                // Initialize PDF document
                PdfWriter writer = new(ms);
                PdfDocument pdf = new(writer);
                pdf.SetDefaultPageSize(PageSize.A4);
                pdf.GetDocumentInfo().SetAuthor("EventMaster GmbH.");
                pdf.GetDocumentInfo().SetTitle("E-SZÁMLA");
                pdf.GetDocumentInfo().SetCreator("EventMaster GmbH.");
                pdf.GetDocumentInfo().SetProducer("EventMaster GmbH.");
                PageSize customSize = new(794, 1123);
                Document document = new(pdf, customSize);
                //document.SetProperty(Property.HEIGHT, PageSize.A4.GetHeight());
                document.SetMargins(79.4f, 79.4f, 79.4f, 79.4f);

                // Fonts
                // Font size's exchange rate: 1pt => here: 1.5pt
                PdfFont quickSandLight = PdfFontFactory.CreateFont(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts", "Quicksand", "static", "Quicksand-Light.ttf"), PdfEncodings.UTF8);
                PdfFont quickSand = PdfFontFactory.CreateFont(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts", "Quicksand", "static", "Quicksand-Regular.ttf"), PdfEncodings.UTF8);
                PdfFont quickSandBold = PdfFontFactory.CreateFont(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts", "Quicksand", "static", "Quicksand-Bold.ttf"), PdfEncodings.UTF8);
                PdfFont quickSandSemiBold = PdfFontFactory.CreateFont(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts", "Quicksand", "static", "Quicksand-SemiBold.ttf"), PdfEncodings.UTF8);
                PdfFont quickSandMedium = PdfFontFactory.CreateFont(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts", "Quicksand", "static", "Quicksand-Medium.ttf"), PdfEncodings.UTF8);

                // Logo
                string logoPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Images", "only_logo.png");
                ImageData imageData = ImageDataFactory.Create(logoPath);
                Image logo = new(imageData);
                logo.SetWidth(242.8f);
                logo.SetHeight(242.8f);
                logo.SetFixedPosition(25.2f, customSize.GetHeight() - 242.8f - 19.5f);
                document.Add(logo);

                // Company title
                Text companyTitleName = new Text("EventMaster\n")
                    .SetFont(quickSandBold)
                    .SetFontSize(38)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetFontColor(new DeviceRgb(38, 85, 118));

                Text companySecondaryTitle = new Text("GmbH.")
                    .SetFont(quickSand)
                    .SetFontSize(15.25f)
                    .SetTextAlignment(TextAlignment.RIGHT);

                Paragraph companyTitle = new Paragraph()
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetCharacterSpacing(2f)
                    .SetSpacingRatio(1)
                    .SetMultipliedLeading(0.9f)
                    .SetPadding(0)
                    .SetMargin(0);
                companyTitle.Add(companyTitleName);
                companyTitle.Add(companySecondaryTitle);

                document.Add(companyTitle);

                document.Close();
                return ms.ToArray();
            }
        }
    }
}
