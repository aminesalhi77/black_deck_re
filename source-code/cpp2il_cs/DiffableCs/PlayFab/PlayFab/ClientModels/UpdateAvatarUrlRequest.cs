namespace PlayFab.ClientModels;

public class UpdateAvatarUrlRequest : PlayFabRequestCommon
{
	[Nullable(1)]
	public string ImageUrl; //Field offset: 0x18

	public UpdateAvatarUrlRequest() { }

}

