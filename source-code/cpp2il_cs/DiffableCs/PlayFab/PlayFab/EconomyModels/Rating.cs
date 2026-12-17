namespace PlayFab.EconomyModels;

public class Rating : PlayFabBaseModel
{
	public Nullable<Single> Average; //Field offset: 0x10
	public Nullable<Int32> Count1Star; //Field offset: 0x18
	public Nullable<Int32> Count2Star; //Field offset: 0x20
	public Nullable<Int32> Count3Star; //Field offset: 0x28
	public Nullable<Int32> Count4Star; //Field offset: 0x30
	public Nullable<Int32> Count5Star; //Field offset: 0x38
	public Nullable<Int32> TotalCount; //Field offset: 0x40

	public Rating() { }

}

