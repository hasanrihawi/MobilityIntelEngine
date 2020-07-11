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

			var commingScopes = context.User.Claims.Where(s => s.Type == "scope").ToList();
			var currentRequirment = context.Requirements
				.Select(s => (ClaimsAuthorizationRequirement)s).FirstOrDefault(s => s.ClaimType == "scope");
			foreach (var scope in currentRequirment.AllowedValues)
			{
				if (!commingScopes.Select(s => s.Value).Contains(scope))
					throw new Shared.Core.AuthenticationException(StringsConsts.Locations.Authorization, ErrorCodes.NotAuthorized, "", null);
			}
			return Task.CompletedTask;
		}
	}
}
