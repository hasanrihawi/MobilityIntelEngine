
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace com.Shared.Core
{
    public static class ErrorCodes
    {
        public const int ContractValidation = 1000;

        public const int FieldNotProvided = 1001;
        public const int OrganizationAlreadyExists = 1002;
        public const int MandatoryFieldsNotProvided = 1003;


        public const int HeaderNotProvided = 1101;
        public const int NotAuthorized = 1109;
        public const int NoUserIdFound = 1110;
        public const int UserNotRegistered = 1111;

        public const int ResourceNotFound = 2006;
        public const int DuplicatedEntry = 2100;
        public const int AddLimitReachedEntry = 2101;
        public const int InvalidUrl = 2102;
        public const int UnSupportedUrl = 2103;
        public const int InvalidEmail = 2104;
        public const int SmsVerificationFailed = 2105;
        public const int OldNameNotMatch = 2106;
        public const int NameNotMatch = 2107;
        public const int AttributeValueAlreadyUsed = 2108;
        public const int InvalidCSV = 2109;

        public const int RequestTimeout = 2222;
        public const int TaskCanceled = 2223;

        public const int RecoverableTechnicalIssue = 3001;
        public const int UnrecoverableTechnicalIssue = 3002;

        public static int TokenIsInvalid = 2020;
    }
    public class ErrorsInformation
    {
        public ErrorsInformation()
        {
            Catalogs = new List<ErrorCatalog>
            {
                new ErrorCatalog()
                {
                    Code = ErrorCodes.ContractValidation,
                    Problem = "Missing fields or not right format request",
                    Action = "Please make sure with entire fields for your request"
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.RecoverableTechnicalIssue,
                    Problem = "Could not communicate with some internal dependencies",
                    Action = "Try again in few seconds or contact the support team",
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.FieldNotProvided,
                    Problem = "The element was missing",
                    Action = "Possible misspelling in field name or its value is null/empty"
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.OrganizationAlreadyExists,
                    Problem = "The Organization already exists",
                    Action = "Please try again using different organization name",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.MandatoryFieldsNotProvided,
                    Problem = "All Mandatory fields should be provided",
                    Action = "Please try again with sending all mandatory fields needed to create the object",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.HeaderNotProvided,
                    Problem = "Header was missing",
                    Action = "Possible misspelling in header name."
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.ResourceNotFound,
                    Problem = "A resource with specified id was not found",
                    Action = "Please be sure that the provided id is valid",
                    HttpResponseCode =(int)HttpStatusCode.NotFound
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.DuplicatedEntry,
                    Problem = "You are trying to add Duplicated Entry",
                    Action = "Please try to use update action if you are trying to update the object",
                    HttpResponseCode = (int)HttpStatusCode.Conflict
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.AddLimitReachedEntry,
                    Problem = "You reached maximum allowed count for add",
                    Action = "Please remove items in order to add more!",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.InvalidUrl,
                    Problem = "You are trying to add invalid url",
                    Action = "Please make sure that all the url's are valid before adding!",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.UnSupportedUrl,
                    Problem = "You are trying to add not supported url provider",
                    Action = "Please make sure that all the url's providers are supported before adding!",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.InvalidEmail,
                    Problem = "You are trying to send email to non mobilityintel email",
                    Action = "Please make sure that you are sending to mobilityintel email!",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.SmsVerificationFailed,
                    Problem = $"There was an error sending the verification code",
                    Action = "Please try again later!",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.OldNameNotMatch,
                    Problem = $"The old name of product is not match the original name",
                    Action = "Be sure the old name the same name of product",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.NameNotMatch,
                    Problem = $"The product name not match",
                    Action = "Make sure passing correct product name",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.InvalidCSV,
                    Problem = $"The uploaded CSV file is not valid",
                    Action = "Please Make sure of the CSV file content",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.AttributeValueAlreadyUsed,
                    Problem = $"This attribute value already used",
                    Action = "Please make sure this value is not used",
                    HttpResponseCode = (int)HttpStatusCode.BadRequest
                },
                new ErrorCatalog()
                {
                    Code = ErrorCodes.UnrecoverableTechnicalIssue,
                    Problem = "There was an internal issue that was not recoverable",
                    Action = "Please contact the helpdesk and provide error code along with correlation-id"
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.RequestTimeout,
                    Problem = "The request timeout has been exceeded",
                    Action = "Please try again",
                    HttpResponseCode = (int)HttpStatusCode.InternalServerError
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.TaskCanceled,
                    Problem = "Could not communicate with some internal dependencies",
                    Action = "Try again in few seconds or contact the support team",
                    HttpResponseCode = (int)HttpStatusCode.GatewayTimeout
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.NotAuthorized,
                    Problem = "Not Authorized",
                    Action = "Please be sure that you have correct permissions",
                    HttpResponseCode = (int)HttpStatusCode.Forbidden
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.NoUserIdFound,
                    Problem = "Unable to extract UserId from the token!",
                    Action = "Please try to logout then loging and try again",
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.UserNotRegistered,
                    Problem = "Unable to find User in the database!",
                    Action = "Please try to re-register again!",
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.TokenIsInvalid,
                    Problem = "Not Authenticated",
                    Action = "Please be sure that you provide valid/non-expired token."
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.RequestTimeout,
                    Problem = "The request timeout has been exceeded",
                    Action = "Please try again",
                    HttpResponseCode = (int)HttpStatusCode.InternalServerError
                },

                new ErrorCatalog()
                {
                    Code = ErrorCodes.TaskCanceled,
                    Problem = "Could not communicate with some internal dependencies",
                    Action = "Try again in few seconds or contact the support team",
                    HttpResponseCode = (int)HttpStatusCode.GatewayTimeout
                }
            };

        }
        public List<ErrorCatalog> Catalogs { get; private set; }

        public ErrorCatalog GetErrorCatalogByCode(int code)
        {
            return Catalogs.FirstOrDefault(x => x.Code == code);
        }
    }

    public class ErrorCatalog
    {
        public int Code { get; set; }
        public string Problem { get; set; }
        public string Action { get; set; }
        public int? HttpResponseCode { get; set; }
    }

}
