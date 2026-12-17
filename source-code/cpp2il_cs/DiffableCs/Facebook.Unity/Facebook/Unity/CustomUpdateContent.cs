namespace Facebook.Unity;

public sealed class CustomUpdateContent
{
	private string _contextTokenId; //Field offset: 0x10
	private CustomUpdateLocalizedText _text; //Field offset: 0x18
	private CustomUpdateLocalizedText _cta; //Field offset: 0x20
	private string _image; //Field offset: 0x28
	private CustomUpdateMedia _media; //Field offset: 0x30
	private string _data; //Field offset: 0x38

	public IDictionary<String, String> toGraphAPIData() { }

}

