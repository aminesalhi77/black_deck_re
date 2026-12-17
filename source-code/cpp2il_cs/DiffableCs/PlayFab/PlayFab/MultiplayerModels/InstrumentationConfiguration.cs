namespace PlayFab.MultiplayerModels;

public class InstrumentationConfiguration : PlayFabBaseModel
{
	public Nullable<Boolean> IsEnabled; //Field offset: 0x10
	[Nullable(1)]
	public List<String> ProcessesToMonitor; //Field offset: 0x18

	public InstrumentationConfiguration() { }

}

