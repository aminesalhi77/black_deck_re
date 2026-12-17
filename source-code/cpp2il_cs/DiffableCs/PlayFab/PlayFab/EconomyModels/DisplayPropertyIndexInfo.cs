namespace PlayFab.EconomyModels;

public class DisplayPropertyIndexInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string Name; //Field offset: 0x10
	public Nullable<DisplayPropertyType> Type; //Field offset: 0x18

	public DisplayPropertyIndexInfo() { }

}

