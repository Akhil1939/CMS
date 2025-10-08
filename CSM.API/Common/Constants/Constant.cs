namespace CSM.Common.Constants;
public static class Constant
{
    public static readonly string DefaultConnection = "DefaultConnection";
    public static readonly string AppDbConnection = "AppDbConnection";


    public static readonly string Ascending = "asc";
    public static readonly string Descending = "desc";

    public const string Success = "success";
    public const string Error = "error";

    public static readonly string PDFFormat = "application/pdf";

    public static class ErrorMessages
    {
        public const string ResourceNotFound = "Resource not found.";
        public const string InternalServerError = "Internal Server Error.";
        public const string UnhandledException = "Unhandled exception occurred.";
    }

    public static class SuccessMessages
    {
        public const string AddedSuccessfully = "{0} added successfully";
        public const string UpdatedSuccessfully = "{0} updated successfully";
        public const string DeletedSuccessfully = "{0} deleted successfully";

    }

}
