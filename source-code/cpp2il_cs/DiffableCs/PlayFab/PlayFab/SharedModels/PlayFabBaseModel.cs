namespace PlayFab.SharedModels;

public class PlayFabBaseModel
{

	public PlayFabBaseModel() { }

	[NullableContext(1)]
	public string ToJson() { }

}

