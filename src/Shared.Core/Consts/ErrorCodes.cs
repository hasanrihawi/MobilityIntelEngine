
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace com.Shared.Core
{
	public static class ErrorCodes
	{
		public const int FieldNotProvided = 1001;

		public const int HeaderNotProvided = 1101;
        public const int NotAuthorized = 1109;

        public const int ResourceNotFound = 2006;

		public const int RequestTimeout = 2222;
		public const int TaskCanceled = 2223;

		public const int RecoverableTechnicalIssue = 3001;
		public const int UnrecoverableTechnicalIssue = 3002;

		public const int UnreachableAuthenticationService = 3010;

		public const int IncidentErrorCodesStartRange = 3000;
		public const int IncidentErrorCodesEndRange = 3999;

        public static int TokenIsInvalid = 2020;
    }
	public class ErrorsInformation
	{
		public ErrorsInformation()
		{
			Catalogs = new List<ErrorCatalog>();
			
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.RecoverableTechnicalIssue,
				Problem = "Could not communicate with some internal dependencies",
				Action = "Try again in few seconds or contact the support team"
			});
		
			
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.FieldNotProvided,
				Problem = "The element was missing",
				Action = "Possible misspelling in field name or its value is null/empty"
			});
			
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.HeaderNotProvided,
				Problem = "Header was missing",
				Action = "Possible misspelling in header name."
			});
		
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.ResourceNotFound,
				Problem = "A resource with specified id was not found",
				Action = "Please be sure that the provided id is valid"
			});
			
			
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.UnrecoverableTechnicalIssue,
				Problem = "There was an internal issue that was not recoverable",
				Action = "Please contact the helpdesk and provide error code along with correlation-id"
			});
			
			
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.RequestTimeout,
				Problem = "The request timeout has been exceeded",
				Action = "Please try again",
				HttpResponseCode = (int)HttpStatusCode.InternalServerError
			});
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.TaskCanceled,
				Problem = "Could not communicate with some internal dependencies",
				Action = "Try again in few seconds or contact the support team",
				HttpResponseCode = (int)HttpStatusCode.GatewayTimeout
			});
		
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.UnreachableAuthenticationService,
				Problem = "Could not communicate with some internal dependencies",
				Action = "Try again in few seconds or contact the support team"
			});
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.NotAuthorized,
				Problem = "Not Authorized",
				Action = "Please be sure that you have correct permissions",
				HttpResponseCode = (int)HttpStatusCode.Forbidden
			});
            Catalogs.Add(new ErrorCatalog()
            {
                Code = ErrorCodes.TokenIsInvalid,
                Problem = "Not Authenticated",
                Action = "Please be sure that you provide valid/non-expired token."
            });

            Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.RequestTimeout,
				Problem = "The request timeout has been exceeded",
				Action = "Please try again",
				HttpResponseCode = (int)HttpStatusCode.InternalServerError
			});
			Catalogs.Add(new ErrorCatalog()
			{
				Code = ErrorCodes.TaskCanceled,
				Problem = "Could not communicate with some internal dependencies",
				Action = "Try again in few seconds or contact the support team",
				HttpResponseCode = (int)HttpStatusCode.GatewayTimeout
			});
			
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
