namespace Blazor.Api.Auth;

public interface IApiKeyValidation
{
	bool IsValidApiKey(string userApiKey);
}