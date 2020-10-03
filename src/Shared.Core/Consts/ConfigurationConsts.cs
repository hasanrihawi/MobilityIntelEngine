namespace com.Shared.Core.Consts
{
	public class ConfigurationConsts
	{
		public const string ServiceId = "DataApi/{version}";
	
		public const string AuthorizationPolicy = "authorization_policy";

		public const string PermissionsConst = "permissions";
	}

	public class Permissions
	{
		public const string accessExperienceapi = "access:experienceapi";
		public const string accessAdminapi = "access:adminapi";

		public const string GetBrands = "get:brands";
		public const string WriteBrands = "write:brands";
		public const string DeleteBrands = "delete:brands";

		public const string GetCategories = "get:Categories";
		public const string WriteCategories = "write:Categories";
		public const string DeleteCategories = "delete:Categories";
	}

	public class PoliciesConsts
	{
		public const string AllowAll = "AllowAll";
	}
}
