namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MonitoringApplicationConfigurationParams : PlayFabBaseModel
{
	public AssetReferenceParams AssetReference; //Field offset: 0x10
	public string ExecutionScriptName; //Field offset: 0x18
	public string InstallationScriptName; //Field offset: 0x20
	public Nullable<Double> OnStartRuntimeInMinutes; //Field offset: 0x28

	public MonitoringApplicationConfigurationParams() { }

}

