using Blazor.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Blazor.Api.Auth;

public class ApiAuthorizationHandler : AuthorizationHandler<RolesAuthorizationRequirement>
{
	private readonly BlazorCalendarDbContext _dbContext;
	private readonly IHttpContextAccessor _httpContextAccessor;
	private readonly IApiKeyValidation _apiKeyValidation;


	public ApiAuthorizationHandler(BlazorCalendarDbContext identityTenantDbContext,
		IHttpContextAccessor httpContextAccessor, IApiKeyValidation apiKeyValidation)
	{
		_dbContext = identityTenantDbContext;
		_httpContextAccessor = httpContextAccessor;
		_apiKeyValidation = apiKeyValidation;
	}

	protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
		RolesAuthorizationRequirement requirement)
	{
		string apiKey = _httpContextAccessor?.HttpContext?.Request.Headers[ApiConstants.ApiKeyHeaderName].ToString();

		if (string.IsNullOrWhiteSpace(apiKey))
		{
			context.Fail();
			return Task.CompletedTask;
		}

		if (!_apiKeyValidation.IsValidApiKey(apiKey))
		{
			context.Fail();
			return Task.CompletedTask;
		}

		var found = false;
		if (!requirement.AllowedRoles.Any() || requirement.AllowedRoles.Any(r => r.Equals(ApiConstants.NullRole)))
		{
			// it means any logged in user is allowed to access the resource
			found = true;
		}
		else
		{
			//var userId = context.User.GetUserId();
			//var roles = requirement.AllowedRoles;
			//var roleIds = await _dbContext.Roles
			//	.Where(p => roles.Contains(p.Name))
			//	.Select(p => p.Id)
			//	.ToListAsync();

			//found = await _dbContext.UserRoles
			//	.Where(p => roleIds.Contains(p.RoleId) && p.UserId == userId)
			//	.AnyAsync();

			var apiUser = new ApiUser(["Admin"]);

			if (requirement.AllowedRoles.Any(requiredRole => apiUser.Roles.Any(apiRole => apiRole.Equals(requiredRole, StringComparison.OrdinalIgnoreCase))))
			{
				found = true;
			}
		}


		if (found)
		{
			context.Succeed(requirement);
		}
		else
		{
			context.Fail();
		}

		return Task.CompletedTask;
	}
}

public record ApiUser(string[] Roles);