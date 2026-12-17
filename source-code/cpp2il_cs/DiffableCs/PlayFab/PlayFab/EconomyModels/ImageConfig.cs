namespace PlayFab.EconomyModels;

public class ImageConfig : PlayFabBaseModel
{
	[Nullable(1)]
	public List<String> Tags; //Field offset: 0x10

	public ImageConfig() { }

}

