using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Authentication
{
	public class AuthorizationHandler : IAuthorizationHandler
	{
		public Task HandleAsync(AuthorizationHandlerContext context)
		{
			if (!context.User.Identity.IsAuthenticated)
				return Task.CompletedTask;

			var userPermissions = context.User.Claims.Where(s => s.Type == ConfigurationConsts.RequiredPermissionsConst).ToList();
			var allowedPermissions = context.Requirements
				.Select(s => (ClaimsAuthorizationRequirement)s).FirstOrDefault(s => s.ClaimType == ConfigurationConsts.RequiredPermissionsConst);

			foreach (var ap in allowedPermissions.AllowedValues)
			{
				if (!userPermissions.Select(s => s.Value).Contains(ap))
					throw new Shared.Core.AuthenticationException(StringsConsts.Locations.Authorization, ErrorCodes.NotAuthorized, "", null);
			}
			return Task.CompletedTask;
		}
	}
}
