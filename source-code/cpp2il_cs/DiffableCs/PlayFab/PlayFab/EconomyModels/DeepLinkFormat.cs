namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class DeepLinkFormat : PlayFabBaseModel
{
	public string Format; //Field offset: 0x10
	public string Platform; //Field offset: 0x18

	public DeepLinkFormat() { }

}

