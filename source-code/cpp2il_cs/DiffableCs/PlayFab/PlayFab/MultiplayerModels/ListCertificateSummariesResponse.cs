namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ListCertificateSummariesResponse : PlayFabResultCommon
{
	public List<CertificateSummary> CertificateSummaries; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListCertificateSummariesResponse() { }

}

