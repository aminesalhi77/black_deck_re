namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class WarningPopUpControllerBTN
{
	[CompilerGenerated]
	private readonly string <BtnText>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <BtnLocalize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Action <BtnAction>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ButtonColor <BtnColor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <PreferredWidth>k__BackingField; //Field offset: 0x2C

	public Action BtnAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ButtonColor BtnColor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool BtnLocalize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string BtnText
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float PreferredWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WarningPopUpControllerBTN(ButtonColor btnColor, string btnText, bool btnLocalize, Action btnAction, float preferredWidth = 0) { }

	[CompilerGenerated]
	public Action get_BtnAction() { }

	[CompilerGenerated]
	public ButtonColor get_BtnColor() { }

	[CompilerGenerated]
	public bool get_BtnLocalize() { }

	[CompilerGenerated]
	public string get_BtnText() { }

	[CompilerGenerated]
	public float get_PreferredWidth() { }

}

