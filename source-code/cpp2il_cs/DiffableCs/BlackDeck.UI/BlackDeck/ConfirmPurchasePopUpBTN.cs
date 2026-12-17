namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ConfirmPurchasePopUpBTN
{
	[CompilerGenerated]
	private readonly ButtonColor <BtnColor>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Сurrency <Сurrency>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly string <BtnText>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Message <BtnAction>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsLockButton>k__BackingField; //Field offset: 0x28

	public Message BtnAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ButtonColor BtnColor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string BtnText
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsLockButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Сurrency Сurrency
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConfirmPurchasePopUpBTN(ButtonColor btnColor, Сurrency currency, string btnText, Message btnAction, bool isLockButton = false) { }

	[CompilerGenerated]
	public Message get_BtnAction() { }

	[CompilerGenerated]
	public ButtonColor get_BtnColor() { }

	[CompilerGenerated]
	public string get_BtnText() { }

	[CompilerGenerated]
	public bool get_IsLockButton() { }

	[CompilerGenerated]
	public Сurrency get_Сurrency() { }

}

