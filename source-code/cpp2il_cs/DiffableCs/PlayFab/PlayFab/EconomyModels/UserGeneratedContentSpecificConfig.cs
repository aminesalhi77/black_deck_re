namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class UserGeneratedContentSpecificConfig : PlayFabBaseModel
{
	public List<String> ContentTypes; //Field offset: 0x10
	public List<String> Tags; //Field offset: 0x18

	public UserGeneratedContentSpecificConfig() { }

}

