using Blazor.Contracts.Sanitizer;
using Ganss.Xss;


namespace Blazor.Application.Sanitizer;

public class HtmlSanitizerAdapter : IHtmlSanitizerAdapter
{
	private readonly HtmlSanitizer _htmlSanitizer = new();
	
	public string Sanitize(string html)
	{
		return _htmlSanitizer.Sanitize(html);
	}
}