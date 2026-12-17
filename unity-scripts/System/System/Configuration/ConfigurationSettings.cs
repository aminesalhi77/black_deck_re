using System.Collections.Specialized;

namespace System.Configuration;

public sealed class ConfigurationSettings
{
	public static NameValueCollection AppSettings => null;

	internal ConfigurationSettings()
	{
	}

	[Obsolete("This method is obsolete, it has been replaced by System.Configuration!System.Configuration.ConfigurationManager.GetSection")]
	public static object GetConfig(string sectionName)
	{
		return null;
	}
}
