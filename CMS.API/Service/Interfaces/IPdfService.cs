using DinkToPdf;

namespace CMS.Service.Interfaces;

public interface IPdfService
{
    byte[] GeneratePdf(string htmlContent, GlobalSettings? globalSettings = null, ObjectSettings? objectSettings = null);
}
