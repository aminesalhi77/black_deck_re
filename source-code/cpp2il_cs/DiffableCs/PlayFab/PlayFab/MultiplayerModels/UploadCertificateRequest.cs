namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class UploadCertificateRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public Certificate GameCertificate; //Field offset: 0x20

	public UploadCertificateRequest() { }

}

