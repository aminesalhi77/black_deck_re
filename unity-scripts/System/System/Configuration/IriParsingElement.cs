namespace System.Configuration;

public sealed class IriParsingElement : ConfigurationElement
{
	public bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override ConfigurationPropertyCollection Properties => null;
}
