using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service.Authentication
{
    public class AuthorizationHandler : IAuthorizationHandler
	{
		public Task HandleAsync(AuthorizationHandlerContext context)
		{
            if (!context.User.Identity.IsAuthenticated)
                return Task.CompletedTask;

            var userPermissions = context.User.Claims.Where(s => s.Type == ConfigurationConsts.PermissionsConst).ToList();
            var apiActionRequiredPermissions = context.Requirements
                .Select(s => (ClaimsAuthorizationRequirement)s).FirstOrDefault(s => s.ClaimType == ConfigurationConsts.PermissionsConst);

            foreach (var ap in apiActionRequiredPermissions.AllowedValues)
            {
                if (!userPermissions.Select(s => s.Value).Contains(ap))
                    throw new AuthenticationException(StringsConsts.Locations.Authorization, ErrorCodes.NotAuthorized, "", null);
            }
            return Task.CompletedTask;
		}
	}
}
