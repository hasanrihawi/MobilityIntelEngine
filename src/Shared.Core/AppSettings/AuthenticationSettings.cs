namespace com.Shared.Core.AppSettings
{
	public class AuthenticationSettings
	{
		public string Authority { get; set; }
		public string ApiResourceName { get; set; }
		public int RetryAttempts { get; set; }
		public int RetryInterval { get; set; }
		public string RequiredPermissions { get; set; }
	}
}