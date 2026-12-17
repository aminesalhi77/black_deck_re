namespace PlayFab.EconomyModels;

public class KeywordSet : PlayFabBaseModel
{
	[Nullable(1)]
	public List<String> Values; //Field offset: 0x10

	public KeywordSet() { }

}

