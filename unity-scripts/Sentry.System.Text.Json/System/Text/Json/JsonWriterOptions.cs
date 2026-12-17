using System.Text.Encodings.Web;

namespace System.Text.Json;

internal struct JsonWriterOptions
{
	private int _optionsMask;

	public JavaScriptEncoder? Encoder { get; set; }

	public bool Indented
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool SkipValidation
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal bool IndentedOrNotSkipValidation => false;
}
