namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class Image : PlayFabBaseModel
{
	public string Id; //Field offset: 0x10
	public string Tag; //Field offset: 0x18
	public string Type; //Field offset: 0x20
	public string Url; //Field offset: 0x28

	public Image() { }

}

