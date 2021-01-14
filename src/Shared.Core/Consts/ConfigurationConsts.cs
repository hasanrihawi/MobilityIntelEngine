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

		public const string GetUser = "get:user";
		public const string WriteUser = "write:user";

		public const string GetBrand = "get:brand";
		public const string WriteBrand = "write:brand";
		public const string DeleteBrand = "delete:brand";

		public const string GetCategory = "get:Category";
		public const string WriteCategory = "write:Category";
		public const string DeleteCategory = "delete:Category";

		public const string GetAttribute = "get:attribute";
		public const string WriteAttribute = "write:attribute";
		public const string DeleteAttribute = "delete:attribute";
		
		public const string GetLinkActivity = "get:LinkActivity";

		public const string GetLink = "get:Link";
		public const string WriteLink = "write:Link";
		public const string DeleteLink = "delete:Link";


		public const string GetProduct = "get:Product";
		public const string WriteProduct = "write:Product";
		public const string DeleteProduct = "delete:Product";

		public const string GetProvider = "get:Provider";


		public const string GetSpecification = "get:Specification";
		public const string WriteSpecification = "write:Specification";
		public const string DeleteSpecification = "delete:Specification";

		public const string GetEdition = "get:Edition";

	}

	public class PoliciesConsts
	{
		public const string AllowAll = "AllowAll";
	}
}
