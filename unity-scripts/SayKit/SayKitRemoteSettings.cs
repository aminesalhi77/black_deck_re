public class SayKitRemoteSettings
{
	public string facebook_app_id;

	public string facebook_app_name;

	public string facebook_client_token;

	public string admob_app_id;

	public string store_id;

	public string firebase;

	public static SayKitRemoteSettings Instance { get; }

	private string GetRemoteURL()
	{
		return null;
	}

	private SayKitRemoteSettings()
	{
	}

	private void ConfigurationDataError(string fieldName)
	{
	}

	private void HandleError(string errorName, string errorMessage)
	{
	}
}
