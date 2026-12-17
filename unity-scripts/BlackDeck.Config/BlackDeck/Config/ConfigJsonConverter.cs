using Newtonsoft.Json;

namespace BlackDeck.Config;

public static class ConfigJsonConverter
{
	private static JsonSerializerSettings GetJsonSerializerSettings(PreserveReferencesHandling referencesHandling, ConfigContractResolver.TechFields techFields)
	{
		return null;
	}

	public static string ToJson(object obj, PreserveReferencesHandling referencesHandling = PreserveReferencesHandling.None, ConfigContractResolver.TechFields techFields = ConfigContractResolver.TechFields.All)
	{
		return null;
	}
}
