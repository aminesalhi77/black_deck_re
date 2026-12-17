namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CertificateSummary : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public string Thumbprint; //Field offset: 0x18

	public CertificateSummary() { }

}

