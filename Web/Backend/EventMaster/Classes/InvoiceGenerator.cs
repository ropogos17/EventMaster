using EventMaster.Models;
using iText.Commons.Actions;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Kernel.Pdf.Event;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Globalization;
using static EventMaster.Email.Services.EmailService;

namespace EventMaster.Classes
{
    /// <summary>
    /// This class is responsible for generating the invoice PDF for an event.
    /// </summary>
    public class InvoiceGenerator
    {
        /// <summary>
        /// Generates a PDF invoice for an event with localized text based on provided translations.
        /// Creates a complete invoice document including header, event details, line items, and payment summary.
        /// </summary>
        /// <param name="event">The event for which to generate the invoice, including all services and pricing information.</param>
        /// <param name="translations">Collection of translated text items for localization.</param>
        /// <returns>Byte array containing the generated PDF document.</returns>
        /// <exception cref="ArgumentNullException">Thrown when event, services, client, billing information, or payment date is missing.</exception>
        /// <exception cref="InvalidDataException">Thrown when price is not set for any service.</exception>
        public byte[] GenerateInvoice(Event @event, IEnumerable<LangDictionaryDto> translations)
        {
            if (@event == null || @event.EventServices == null || @event.EventServices.Count == 0 || @event.Client == null || @event.Client.Billing == null || @event.PayDate == null)
            {
                throw new ArgumentNullException(nameof(@event));
            }

            using (MemoryStream ms = new())
            {
                // Initialize PDF document
                PdfWriter writer = new(ms);
                PdfDocument pdf = new(writer);
                pdf.SetDefaultPageSize(PageSize.A4);
                pdf.GetDocumentInfo().SetAuthor("EventMaster GmbH.");
                string e_invoice = translations.First(x => x.Key == "e_invoice").Value;
                pdf.GetDocumentInfo().SetTitle(e_invoice);
                pdf.GetDocumentInfo().SetCreator("EventMaster GmbH.");
                pdf.GetDocumentInfo().SetProducer("EventMaster GmbH.");
                PageSize customSize = new(794, 1123);
                Document document = new(pdf, customSize);
                //document.SetProperty(Property.HEIGHT, PageSize.A4.GetHeight());
                document.SetMargins(79.4f, 79.4f, 79.4f, 79.4f);

                string[] placeInJapanRussian = ["Место", "場所"];
                bool isInRussianOrJapan = placeInJapanRussian.Contains(translations.First(x => x.Key == "place").Value);

                // Fonts
                // Font size's exchange rate: 1pt => here: 1.5pt
                string defaultFontPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts");
                string fontFolderPath = isInRussianOrJapan ?
                    System.IO.Path.Combine(defaultFontPath, "Nunito_Sans") :
                    System.IO.Path.Combine(defaultFontPath, "Quicksand", "static");

                PdfFont quickSandLight = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, $"{(isInRussianOrJapan ? "NunitoSans" : "Quicksand")}-Light.ttf"), PdfEncodings.CP1250);
                PdfFont quickSand = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, $"{(isInRussianOrJapan ? "NunitoSans" : "Quicksand")}-Regular.ttf"), PdfEncodings.CP1250);
                PdfFont quickSandBold = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, $"{(isInRussianOrJapan ? "NunitoSans" : "Quicksand")}-Bold.ttf"), PdfEncodings.CP1250);
                PdfFont quickSandSemiBold = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, $"{(isInRussianOrJapan ? "NunitoSans" : "Quicksand")}-SemiBold.ttf"), PdfEncodings.CP1250);
                PdfFont quickSandMedium = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, isInRussianOrJapan ? "NunitoSans-Black.ttf" : "Quicksand-Medium.ttf"), PdfEncodings.CP1250);

                // Add footer
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, quickSand));

                // Logo
                string logoPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Images", "only_logo.png");
                ImageData imageData = ImageDataFactory.Create(logoPath);
                Image logo = new(imageData);
                logo.SetWidth(242.8f);
                logo.SetHeight(242.8f);
                logo.SetFixedPosition(25.2f, customSize.GetHeight() - 242.8f - 19.5f);
                document.Add(logo);

                #region Header
                // Add Header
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
                    .SetMargins(0, 0, 40, 0);
                companyTitle.Add(companyTitleName);
                companyTitle.Add(companySecondaryTitle);
                document.Add(companyTitle);

                Text invoiceTitle = new Text($"{e_invoice}\n")
                    .SetFont(quickSandSemiBold)
                    .SetFontSize(51.5f)
                    .SetTextAlignment(TextAlignment.RIGHT);
                Text invoiceSerial = new Text("#E-EV-" + @event.Id.ToString("D5"))
                    .SetFont(quickSand)
                    .SetFontSize(34f)
                    .SetTextAlignment(TextAlignment.RIGHT);

                Paragraph invoiceTitleParagraph = new Paragraph()
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetCharacterSpacing(2f)
                    .SetSpacingRatio(1)
                    .SetMultipliedLeading(0.8f)
                    .SetPadding(0)
                    .SetMargins(0, 0, 10, 0);
                invoiceTitleParagraph.Add(invoiceTitle);
                invoiceTitleParagraph.Add(invoiceSerial);
                document.Add(invoiceTitleParagraph);

                // Horizontal line
                LineSeparator line = new(new SolidLine(3));
                line.SetMarginBottom(20);
                document.Add(line);
                #endregion



                document.Add(CreateHeaderTable(@event, translations));

                #region EventName

                // Event name
                string eventNameText = translations.First(x => x.Key == "event_name_review").Value;
                Text eventNameTitle = new Text($"{eventNameText}:\n")
                    .SetFont(quickSandMedium)
                    .SetFontSize(16.5f)
                    .SetTextAlignment(TextAlignment.CENTER);

                Text eventNameValue = new Text(@event.Name)
                    .SetFont(quickSandBold)
                    .SetFontSize(25.5f)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontColor(new DeviceRgb(38, 85, 118));

                Paragraph eventName = new Paragraph()
                    .Add(eventNameTitle)
                    .Add(eventNameValue)
                    .SetCharacterSpacing(2f)
                    .SetMargins(40, 0, 20, 0)
                    .SetMultipliedLeading(0.9f)
                    .SetTextAlignment(TextAlignment.CENTER);

                document.Add(eventName);
                #endregion

                #region Items
                // Items
                Table itemsTable = new(UnitValue.CreatePercentArray([4, 2, 1, 2, 2]));
                itemsTable.SetWidth(UnitValue.CreatePercentValue(100));
                itemsTable.SetFixedLayout();

                float itemRowHeight = 46.5f;

                // Header
                string[] headerStrings = [
                    translations.First(x => x.Key == "description_pdf").Value,
                    translations.First(x => x.Key == "net_price").Value,
                    translations.First(x => x.Key == "vat").Value,
                    translations.First(x => x.Key == "vat_value").Value,
                    translations.First(x => x.Key == "gross_price").Value
                    ];

                foreach (string headerString in headerStrings)
                {
                    itemsTable.AddHeaderCell(
                        new Cell()
                            .Add(new Paragraph(headerString)
                            .SetFont(quickSandSemiBold)
                            .SetFontSize(15f)
                            .SetTextAlignment(headerString == translations.First(x => x.Key == "description_pdf").Value ? TextAlignment.LEFT : TextAlignment.RIGHT))
                            .SetPaddings(5, 0, 5, 0)
                            .SetBorder(Border.NO_BORDER)
                            .SetBorderBottom(new SolidBorder(3))
                            .SetBorderTop(new SolidBorder(1))
                        );
                }

                // Items data
                for (int eventServiceIndex = 0; eventServiceIndex < @event.EventServices.Count; eventServiceIndex++)
                {
                    EventService service = @event.EventServices.ToList()[eventServiceIndex];

                    if (service.Service.Name == "place")
                    {
                        service.Event.Name = translations.FirstOrDefault(x => x.Key == "place")?.Value ?? "Place";
                    }
                    itemsTable.AddCell(
                        new Cell()
                            .Add(new Paragraph(service.Service.Name)
                            .SetFont(quickSandBold)
                            .SetFontSize(15f)
                            .SetTextAlignment(TextAlignment.LEFT))
                            .SetMinHeight(35.5f)
                            .SetPaddings(7, 0, 7, 0)
                            .SetBorder(Border.NO_BORDER)
                            .SetBorderBottom(new SolidBorder(eventServiceIndex == @event.EventServices.Count - 1 ? 3 : 1))
                        );
                    int price = service.Price ?? throw new InvalidDataException("Price must be set for all services.");

                    int[] priceValues = [Convert.ToInt32(Math.Round(price / 1.27)), 27, Convert.ToInt32(Math.Round(price - (price / 1.27))), price];

                    for (int priceValueIndex = 0; priceValueIndex < priceValues.Length; priceValueIndex++)
                    {
                        itemsTable.AddCell(
                            new Cell()
                                .Add(new Paragraph(priceValueIndex == 1 ? 
                                    priceValues[priceValueIndex] + "%" : 
                                    priceValues[priceValueIndex].ToString("C0", new CultureInfo("hu-HU")))
                                .SetFont(quickSand)
                                .SetFontSize(15f)
                                .SetTextAlignment(TextAlignment.RIGHT))
                                .SetMinHeight(35.5f)
                                .SetPaddings(7, 0, 7, 0)
                                .SetBorder(Border.NO_BORDER)
                                .SetBorderBottom(new SolidBorder(eventServiceIndex == @event.EventServices.Count - 1 ? 3 : 1))
                            );
                    }
                }
                document.Add(itemsTable);
                #endregion

                #region Summary
                // Summary
                Table summaryTable = new(UnitValue.CreatePercentArray([499, 196, 305]));
                summaryTable.SetWidth(UnitValue.CreatePercentValue(100));
                summaryTable.SetFixedLayout();

                float summaryRowHeight = 77.8f;

                string commentText = translations.First(x => x.Key == "note").Value;
                Cell comment = new Cell()
                    .SetMaxWidth(316.95f)
                    .Add(new Paragraph($"{commentText}: -")
                    .SetFont(quickSand)
                    .SetFontSize(16.5f)
                    .SetTextAlignment(TextAlignment.LEFT))
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                    .SetMinHeight(summaryRowHeight)
                    .SetBorder(Border.NO_BORDER);
                summaryTable.AddCell(comment);

                string totalText = translations.First(x => x.Key == "total").Value;
                Cell summaryTitleCell = new Cell()
                    .SetMaxWidth(124.5f)
                    .Add(new Paragraph($"{totalText}:")
                    .SetFont(quickSandSemiBold)
                    .SetFontColor(new DeviceRgb(38, 85, 118))
                    .SetFontSize(21f)
                    .SetTextAlignment(TextAlignment.RIGHT))
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                    .SetMinHeight(summaryRowHeight)
                    .SetBorder(Border.NO_BORDER);
                summaryTable.AddCell(summaryTitleCell);

                Cell summaryValueCell = new Cell()
                    .SetMaxWidth(193.75f)
                    .Add(new Paragraph(@event.EventServices.Sum(es => es.Price).Value.ToString("C0", new CultureInfo("hu-HU")))
                    .SetFont(quickSandSemiBold)
                    .SetFontSize(21f)
                    .SetTextAlignment(TextAlignment.RIGHT))
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                    .SetMinHeight(summaryRowHeight)
                    .SetBorder(Border.NO_BORDER);
                summaryTable.AddCell(summaryValueCell);

                document.Add(summaryTable);
                #endregion

                document.Close();
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Creates a table cell with specified formatting for the invoice header.
        /// </summary>
        /// <param name="text">The text content of the cell.</param>
        /// <param name="height">The minimum height of the cell.</param>
        /// <param name="font">The font to use for the cell text.</param>
        /// <param name="rowSpan">The number of rows this cell should span (default 1).</param>
        /// <param name="colspan">The number of columns this cell should span (default 1).</param>
        /// <param name="paragraphType">Formatting type: 0 for title style (uppercase), 1 for right-aligned text, 2 for left-aligned text.</param>
        /// <returns>A formatted Cell object ready to be added to a table.</returns>
        private static Cell CreateHeaderCell(string text, float height, PdfFont font, int rowSpan = 1, int colspan = 1, int paragraphType = 0)
        {
            Paragraph p0 = new Paragraph(text.ToUpper())
                .SetFont(font)
                .SetFontSize(19.5f)
                .SetMultipliedLeading(0.8f)
                .SetFontColor(new DeviceRgb(38, 85, 118));

            Paragraph p1 = new Paragraph(text)
                .SetFont(font)
                .SetMultipliedLeading(1.2f)
                .SetFontSize(15f);

            Cell cell = new Cell(rowSpan, colspan)
                    .Add(paragraphType == 0 ? p0 : p1)
                    .SetTextAlignment(paragraphType == 1 ? TextAlignment.RIGHT : TextAlignment.LEFT)
                    .SetVerticalAlignment(VerticalAlignment.TOP)
                    .SetBorder(Border.NO_BORDER)
                    .SetMinHeight(height);
            return cell;
        }

        /// <summary>
        /// Creates the header table for the invoice containing client, company, and payment information.
        /// The table includes separate sections for customer details, invoice issuer details, and payment information.
        /// </summary>
        /// <param name="event">The event for which the invoice is being generated.</param>
        /// <param name="translations">Collection of translated text items for localization.</param>
        /// <returns>A formatted Table object containing all the header information.</returns>
        /// <exception cref="ArgumentNullException">Thrown when event data is incomplete or missing.</exception>
        private Table CreateHeaderTable(Event @event, IEnumerable<LangDictionaryDto> translations)
        {
            if (@event == null || @event.EventServices == null || @event.EventServices.Count == 0 || @event.Client == null || @event.Client.Billing == null || @event.PayDate == null)
            {
                throw new ArgumentNullException(nameof(@event));
            }
            DateTime payDate = @event.PayDate.Value;

            // Invoice details
            Billing billing = @event.Client.Billing;
            string billingAddress = $"{billing.Zip} {billing.City}, \n{billing.Address}";

            string[] placeInJapanRussian = ["Место", "場所"];
            bool isInRussianOrJapan = placeInJapanRussian.Contains(translations.First(x => x.Key == "place").Value);

            string defaultFontPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Files", "Fonts");
            string fontFolderPath = isInRussianOrJapan ?
                System.IO.Path.Combine(defaultFontPath, "Nunito_Sans") :
                System.IO.Path.Combine(defaultFontPath, "Quicksand", "static");

            PdfFont quickSand = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, $"{(isInRussianOrJapan ? "NunitoSans" : "Quicksand")}-Regular.ttf"), PdfEncodings.CP1250);
            PdfFont quickSandSemiBold = PdfFontFactory.CreateFont(System.IO.Path.Combine(fontFolderPath, $"{(isInRussianOrJapan ? "NunitoSans" : "Quicksand")}-SemiBold.ttf"), PdfEncodings.CP1250);

            string customerText = translations.First(x => x.Key == "customer_pdf").Value;
            string invoice_issuerText = translations.First(x => x.Key == "invoice_issuer").Value;
            string paymentText = translations.First(x => x.Key == "payment").Value;
            string bankText = translations.First(x => x.Key == "bank").Value;
            string accountNumberText = translations.First(x => x.Key == "account_number").Value;
            string taxIdText = translations.First(x => x.Key == "tax_id").Value;
            string paymentMethodText = translations.First(x => x.Key == "method").Value;
            string date_of_fulfillmentText = translations.First(x => x.Key == "date_of_fulfillment").Value;
            string bank_transferText = translations.First(x => x.Key == "bank_transfer_pdf").Value;
            string dateText = translations.First(x => x.Key == "date_pdf").Value;

            int[] invoiceDetailsTitles = [0, 2, 6, 11];
            string[] invoiceDetailsValues = [
                customerText, 
                billing.Name,
                invoice_issuerText, 
                "EventMaster GmbH.", 
                billingAddress, 
                "86150 Augsburg, \nRathaus Platz 2.",
                paymentText, 
                $"{bankText}\n{accountNumberText}\n{taxIdText}", 
                $"OTP {bankText}\n11773384-12345678\n12345678-1-42\nHU12345678", 
                $"{paymentMethodText}\n{date_of_fulfillmentText}", 
                $"{bank_transferText}\n{payDate.ToLongDateString()}",
                dateText, 
                payDate.ToLongDateString()
                ];
            Table table = new(UnitValue.CreatePercentArray([10, 10, 1, 10, 10]));
            table.SetWidth(UnitValue.CreatePercentValue(100));

            table.SetFixedLayout();

            // Define row heights
            float normalRowHeight = 30f;
            float higherRowHeight = 50f;
            float spaceRowHeight = 10f;

            // Row 1
            table.AddCell(CreateHeaderCell(customerText, normalRowHeight + higherRowHeight, quickSandSemiBold, 2));
            table.AddCell(CreateHeaderCell(billing.Name, normalRowHeight, quickSand, paragraphType: 1));
            table.AddCell(CreateHeaderCell("", normalRowHeight, quickSandSemiBold, 7, 1));
            table.AddCell(CreateHeaderCell(invoice_issuerText, normalRowHeight + higherRowHeight, quickSandSemiBold, 2));
            table.AddCell(CreateHeaderCell("EventMaster GmbH.", normalRowHeight, quickSand, paragraphType: 1));

            // Row 2
            table.AddCell(CreateHeaderCell(billingAddress, higherRowHeight, quickSand, paragraphType: 1));
            table.AddCell(CreateHeaderCell("86150 Augsburg, \nRathaus Platz 2.", higherRowHeight, quickSand, paragraphType: 1));

            // Row 3
            table.AddCell(CreateHeaderCell("", spaceRowHeight, quickSandSemiBold, 1, 5));

            // Row 4
            table.AddCell(CreateHeaderCell(paymentText, normalRowHeight, quickSandSemiBold, 1, 2));
            table.AddCell(CreateHeaderCell($"{bankText}\n{accountNumberText}\n{taxIdText}", normalRowHeight + higherRowHeight, quickSand, 2, 1, 2));
            table.AddCell(CreateHeaderCell($"OTP {bankText}\n11773384-12345678\n12345678-1-42\nHU12345678", normalRowHeight + higherRowHeight, quickSand, 2, 1, 1));

            // Row 5
            table.AddCell(CreateHeaderCell($"{paymentMethodText}\n{date_of_fulfillmentText}", higherRowHeight, quickSand, 1, 1, 2));
            table.AddCell(CreateHeaderCell($"{bank_transferText}\n{payDate.ToShortDateString()}", higherRowHeight, quickSand, 1, 1, 1));

            // Row 6
            table.AddCell(CreateHeaderCell("", spaceRowHeight, quickSandSemiBold, 1, 5));

            // Row 7
            table.AddCell(CreateHeaderCell(dateText, normalRowHeight, quickSandSemiBold));
            table.AddCell(CreateHeaderCell(payDate.ToShortDateString(), normalRowHeight, quickSand, 1, 1, 1));
            table.AddCell(CreateHeaderCell("", normalRowHeight, quickSandSemiBold, 1, 2));

            return table;
        }
    }

    /// <summary>
    /// Event handler responsible for adding consistent footers to each page of the PDF document.
    /// Implements the footer with copyright information and page numbering.
    /// </summary>
    public class FooterEventHandler : AbstractPdfDocumentEventHandler
    {
        private Document document;
        private PdfFont font;

        /// <summary>
        /// Initializes a new instance of the <see cref="FooterEventHandler"/> class.
        /// </summary>
        /// <param name="document">The document to which the footer will be applied.</param>
        /// <param name="font">The font to use for footer text.</param>
        public FooterEventHandler(Document document, PdfFont font)
        {
            this.document = document;
            this.font = font;
        }

        //protected override void OnAcceptedEvent(AbstractPdfDocumentEvent @event)
        //{
        //    PdfDocumentEvent docEvent = (PdfDocumentEvent)@event;
        //    PdfDocument pdf = docEvent.GetDocument();
        //    PdfPage page = docEvent.GetPage();
        //    Rectangle pageSize = page.GetPageSize();

        //    int currentPage = pdf.GetPageNumber(page);
        //    int totalPages = pdf.GetNumberOfPages();

        //    Table footerTable = new Table([1, 2, 1])
        //        .SetHeight(50.9f)
        //        .SetFixedPosition(79.4f, 30, 635.2f)
        //        .SetFont(font)
        //        .SetFontSize(17.4f)
        //        .SetBorder(Border.NO_BORDER)
        //        .SetBorderTop(new SolidBorder(3));

        //    Cell leftCell = new Cell()
        //        .SetMaxWidth(158.8f)
        //        .SetBorder(Border.NO_BORDER);
        //    footerTable.AddCell(leftCell);

        //    Cell centerCell = new Cell()
        //        .SetMaxWidth(317.6f)
        //        .Add(new Paragraph("© EventMaster GmbH. 2025")
        //            .SetTextAlignment(TextAlignment.CENTER)
        //            .SetMargin(0)
        //            .SetVerticalAlignment(VerticalAlignment.MIDDLE))
        //        .SetBorder(Border.NO_BORDER);
        //    footerTable.AddCell(centerCell);

        //    Cell rightCell = new Cell()
        //        .SetMaxWidth(158.8f)
        //        .Add(new Paragraph($"Oldal {currentPage}/{totalPages}")
        //            .SetTextAlignment(TextAlignment.RIGHT)
        //            .SetMargin(0)
        //            .SetVerticalAlignment(VerticalAlignment.MIDDLE))
        //        .SetBorder(Border.NO_BORDER);
        //    footerTable.AddCell(rightCell);

        //    document.Add(footerTable);
        //}

        /// <summary>
        /// Handles the end-page event by adding footer elements to each page.
        /// Creates a footer with a horizontal line, copyright information centered, and page numbers on the right.
        /// </summary>
        /// <param name="event">The PDF document event containing page information.</param>
        protected override void OnAcceptedEvent(AbstractPdfDocumentEvent @event)
        {
            PdfDocumentEvent docEvent = (PdfDocumentEvent)@event;
            PdfDocument pdf = docEvent.GetDocument();
            PdfPage page = docEvent.GetPage();
            Rectangle pageSize = page.GetPageSize();
            PdfCanvas canvas = new(page);

            // Get font for text
            float footerY = pageSize.GetBottom() + 79.4f;
            float textY = footerY - 30;

            // Draw line
            canvas.SaveState()
                .SetStrokeColor(color: new DeviceRgb(38, 85, 118))
                .SetLineWidth(3f)
                .MoveTo(pageSize.GetLeft() + 79.4, footerY)
                .LineTo(pageSize.GetRight() - 79.4, footerY)
                .Stroke()
                .RestoreState();

            // Draw page numbers on left
            int currentPage = pdf.GetPageNumber(page);
            int totalPages = pdf.GetNumberOfPages();
            String pageText = $"{currentPage}/{totalPages}";
            float pageTextWidth = font.GetWidth(pageText, 17.4f);
            canvas.BeginText()
                .SetFontAndSize(font, 17.4f)
                .MoveText(pageSize.GetWidth() - 79.4f - pageTextWidth, textY)
                .ShowText(pageText)
                .EndText();

            // Draw copyright in center
            String copyrightText = "© EventMaster GmbH. 2025";
            float textWidth = font.GetWidth(copyrightText, 17.4f);
            float centerX = (pageSize.GetWidth() - textWidth) / 2;
            canvas.BeginText()
                .SetFontAndSize(font, 17.4f)
                .MoveText(centerX, textY)
                .ShowText(copyrightText)
                .EndText();
        }
    }
}
