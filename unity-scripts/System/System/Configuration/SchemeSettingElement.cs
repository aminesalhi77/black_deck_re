namespace System.Configuration;

public sealed class SchemeSettingElement : ConfigurationElement
{
	public GenericUriParserOptions GenericUriParserOptions => GenericUriParserOptions.Default;

	public string Name => null;

	protected override ConfigurationPropertyCollection Properties => null;
}
