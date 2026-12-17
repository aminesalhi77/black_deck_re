namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateBuildWithProcessBasedServerRequest : PlayFabRequestCommon
{
	public Nullable<Boolean> AreAssetsReadonly; //Field offset: 0x18
	public string BuildName; //Field offset: 0x20
	public Dictionary<String, String> CustomTags; //Field offset: 0x28
	public List<AssetReferenceParams> GameAssetReferences; //Field offset: 0x30
	public List<GameCertificateReferenceParams> GameCertificateReferences; //Field offset: 0x38
	public string GameWorkingDirectory; //Field offset: 0x40
	public InstrumentationConfiguration InstrumentationConfiguration; //Field offset: 0x48
	public Nullable<Boolean> IsOSPreview; //Field offset: 0x50
	public Dictionary<String, String> Metadata; //Field offset: 0x58
	public MonitoringApplicationConfigurationParams MonitoringApplicationConfiguration; //Field offset: 0x60
	public int MultiplayerServerCountPerVm; //Field offset: 0x68
	public string OsPlatform; //Field offset: 0x70
	public List<Port> Ports; //Field offset: 0x78
	public List<BuildRegionParams> RegionConfigurations; //Field offset: 0x80
	public string StartMultiplayerServerCommand; //Field offset: 0x88
	public Nullable<Boolean> UseStreamingForAssetDownloads; //Field offset: 0x90
	public Nullable<AzureVmSize> VmSize; //Field offset: 0x94

	public CreateBuildWithProcessBasedServerRequest() { }

}

