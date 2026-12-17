namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchmakingPlayerAttributes : PlayFabBaseModel
{
	public object DataObject; //Field offset: 0x10
	public string EscapedDataObject; //Field offset: 0x18

	public MatchmakingPlayerAttributes() { }

}

