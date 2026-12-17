namespace System.Configuration;

public sealed class IdnElement : ConfigurationElement
{
	public UriIdnScope Enabled
	{
		get
		{
			return UriIdnScope.None;
		}
		set
		{
		}
	}

	protected override ConfigurationPropertyCollection Properties => null;
}
