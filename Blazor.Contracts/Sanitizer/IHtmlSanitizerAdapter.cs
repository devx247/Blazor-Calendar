namespace Blazor.Contracts.Sanitizer;

public interface IHtmlSanitizerAdapter
{
	string Sanitize(string html);
}