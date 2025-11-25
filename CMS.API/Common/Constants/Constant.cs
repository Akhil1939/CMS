namespace CMS.Common.Constants;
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
        public const string UserDoesntExists = "User with this email does'nt exists.";
        public const string MenuWithThisNameExists = "Menu with this name already exists.";
        public const string MenuWithIdDoesntExists = "Menu with this id does'nt exists.";
        public const string MenuItemAlreadyExists = "Menu item with same name already exists";
        public const string MenuItemIdNotExists = "Menu item with this id does'nt exists.";
        public const string TableNameAlreadyExists = "Table with the same name already exists.";
        public const string TableIdNotExists = "Table with this id does'nt exists.";
        public const string ErrorOrder = "Error placing order.";
        public const string NoOrderExists = "No such order exists.";
        public const string ReEnterOTP = "Re enter OTP.";
        public const string TableNotAvailable = "Table is not available.";
        public const string RegisteratExistingUser = "User with this credentials already exists.";
        public const string RefreshTokenIsEmpty = "Refresh token is empty.";
        public const string UserNotFound = "No user found.";
        public const string InValidRefreshToken = "Invalid refresh token.";
        public const string InValidAccessToken = "Access token is invalid.";
    }

    public static class SuccessMessages
    {
        public const string AddedSuccessfully = "{0} added successfully.";
        public const string UpdatedSuccessfully = "{0} updated successfully.";
        public const string DeletedSuccessfully = "{0} deleted successfully.";
        public const string MenuAddedSuccessfully = "Menu added successfully.";
        public const string MenuEditdSuccessfully = "Menu edited successfully.";
        public const string MenuIsActive = "Menu is active.";
        public const string MenuIsInActive = "Menu is inactive.";
        public const string MenuDeletedSuccessfully = "Menu deleted successfully.";
        public const string MenuFetchedSuccessfully = "Menu fetched successfully.";
        public const string MenuItemsFetchedSuccessfully = "Menu item fetched successfully.";
        public const string MenuItemAddedSuccessfully = "Menu item added succesfully.";
        public const string MenuItemEditedSuccessfully = "Menu item edited succesfully.";
        public const string MenuItemDeletedSuccessfully = "Menu item deleted succesfully.";
        public const string TableAddedSuccessfully = "Table added successfully.";
        public const string TableEditedSuccessfully = "Table updated successfully.";
        public const string TableDeletedSuccessfully = "Table deleted successfully.";
        public const string OrderPlaced = "Order placed successfully.";
        public const string OrderEdited = "Order edited successfully.";
        public const string TableFetchedSuccessfully = "Table data fetched successfully.";
        public const string RattingAddedSuccessfully = "Ratting added successfully.";
        public const string TableBookedSuccessfully = "Table booked succesfully.";
        public const string AvailableSlotsFetchSuccessfully = "Available slots fetched successfully.";
        public const string OTPSent = "Otp sent on email.";
        public const string OrderFetchSuccessfully = "Order fetched successfully.";
        public const string EmailSentSuccessfully = "Email sent succcessfully.";
        public const string OrderPaid = "Order paid.";
    }

}
