namespace System.Configuration;

public sealed class ConfigurationSettings
{

	public static NameValueCollection AppSettings
	{
		 get { } //Length: 56
	}

	internal ConfigurationSettings() { }

	public static NameValueCollection get_AppSettings() { }

	[Obsolete("This method is obsolete, it has been replaced by System.Configuration!System.Configuration.ConfigurationManager.GetSection")]
	public static object GetConfig(string sectionName) { }

}

