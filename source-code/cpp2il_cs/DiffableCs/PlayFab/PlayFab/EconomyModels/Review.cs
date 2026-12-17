namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class Review : PlayFabBaseModel
{
	public int HelpfulNegative; //Field offset: 0x10
	public int HelpfulPositive; //Field offset: 0x14
	public bool IsInstalled; //Field offset: 0x18
	public string ItemId; //Field offset: 0x20
	public string ItemVersion; //Field offset: 0x28
	public string Locale; //Field offset: 0x30
	public int Rating; //Field offset: 0x38
	public EntityKey ReviewerEntity; //Field offset: 0x40
	public string ReviewerId; //Field offset: 0x48
	public string ReviewId; //Field offset: 0x50
	public string ReviewText; //Field offset: 0x58
	public DateTime Submitted; //Field offset: 0x60
	public string Title; //Field offset: 0x68

	public Review() { }

}

