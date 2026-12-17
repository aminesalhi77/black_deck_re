//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SayKitRemoteSettings
{
	[CompilerGenerated]
	private static readonly SayKitRemoteSettings <Instance>k__BackingField; //Field offset: 0x0
	public string facebook_app_id; //Field offset: 0x10
	public string facebook_app_name; //Field offset: 0x18
	public string facebook_client_token; //Field offset: 0x20
	public string admob_app_id; //Field offset: 0x28
	public string store_id; //Field offset: 0x30
	public string firebase; //Field offset: 0x38

	public static SayKitRemoteSettings Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static SayKitRemoteSettings() { }

	private SayKitRemoteSettings() { }

	private void ConfigurationDataError(string fieldName) { }

	[CompilerGenerated]
	public static SayKitRemoteSettings get_Instance() { }

	private string GetRemoteURL() { }

	private void HandleError(string errorName, string errorMessage) { }

}

