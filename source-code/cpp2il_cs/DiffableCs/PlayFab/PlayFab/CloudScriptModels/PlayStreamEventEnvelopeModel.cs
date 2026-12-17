namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class PlayStreamEventEnvelopeModel : PlayFabBaseModel
{
	public string EntityId; //Field offset: 0x10
	public string EntityType; //Field offset: 0x18
	public string EventData; //Field offset: 0x20
	public string EventName; //Field offset: 0x28
	public string EventNamespace; //Field offset: 0x30
	public string EventSettings; //Field offset: 0x38

	public PlayStreamEventEnvelopeModel() { }

}

