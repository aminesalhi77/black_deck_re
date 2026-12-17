namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateBuildWithCustomContainerResponse : PlayFabResultCommon
{
	public Nullable<Boolean> AreAssetsReadonly; //Field offset: 0x20
	public string BuildId; //Field offset: 0x28
	public string BuildName; //Field offset: 0x30
	public Nullable<ContainerFlavor> ContainerFlavor; //Field offset: 0x38
	public string ContainerRunCommand; //Field offset: 0x40
	public Nullable<DateTime> CreationTime; //Field offset: 0x48
	public ContainerImageReference CustomGameContainerImage; //Field offset: 0x58
	public List<AssetReference> GameAssetReferences; //Field offset: 0x60
	public List<GameCertificateReference> GameCertificateReferences; //Field offset: 0x68
	public LinuxInstrumentationConfiguration LinuxInstrumentationConfiguration; //Field offset: 0x70
	public Dictionary<String, String> Metadata; //Field offset: 0x78
	public MonitoringApplicationConfiguration MonitoringApplicationConfiguration; //Field offset: 0x80
	public int MultiplayerServerCountPerVm; //Field offset: 0x88
	public string OsPlatform; //Field offset: 0x90
	public List<Port> Ports; //Field offset: 0x98
	public List<BuildRegion> RegionConfigurations; //Field offset: 0xA0
	public ServerResourceConstraintParams ServerResourceConstraints; //Field offset: 0xA8
	public string ServerType; //Field offset: 0xB0
	public Nullable<Boolean> UseStreamingForAssetDownloads; //Field offset: 0xB8
	public Nullable<AzureVmSize> VmSize; //Field offset: 0xBC

	public CreateBuildWithCustomContainerResponse() { }

}

