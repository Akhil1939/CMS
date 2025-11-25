using CMS.Service.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.VisualBasic;

namespace CMS.Service.Implementations;

public class PdfService(IConverter converter): IPdfService
{
    private readonly IConverter _converter = converter;

    public byte[] GeneratePdf(string htmlContent, GlobalSettings? globalSettings = null, ObjectSettings? objectSettings = null)
    {
        // Apply default global settings if not provided
        globalSettings ??= new GlobalSettings
        {
            ColorMode = ColorMode.Color,
            Orientation = Orientation.Portrait,
            PaperSize = PaperKind.A4,
            Margins = new MarginSettings { Top = 5 },
        };

        // Apply default object settings if not provided
        objectSettings ??= new ObjectSettings
        {
            PagesCount = true,
            HtmlContent = htmlContent,
            WebSettings = new WebSettings
            {
                DefaultEncoding = "utf-8",
            }
        };

        HtmlToPdfDocument? pdf = new()
        {
            GlobalSettings = globalSettings,
            Objects = { objectSettings }
        };

        return _converter.Convert(pdf);
    }
}
