using System.Configuration;

namespace System.Net.Configuration;

public sealed class WebUtilityElement : ConfigurationElement
{
	protected override ConfigurationPropertyCollection Properties => null;

	public UnicodeDecodingConformance UnicodeDecodingConformance
	{
		get
		{
			return UnicodeDecodingConformance.Auto;
		}
		set
		{
		}
	}

	public UnicodeEncodingConformance UnicodeEncodingConformance
	{
		get
		{
			return UnicodeEncodingConformance.Auto;
		}
		set
		{
		}
	}
}
