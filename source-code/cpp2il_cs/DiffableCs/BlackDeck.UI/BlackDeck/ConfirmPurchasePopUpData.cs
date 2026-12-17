namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class ConfirmPurchasePopUpData : WindowData
{
	[CompilerGenerated]
	private readonly string <Label>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Text>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <Localize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<String> <AddText>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <CloseEverywhere>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<ConfirmPurchasePopUpBTN> <BTNs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <SpriteName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <SpriteSize>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Action <CloseCallback>k__BackingField; //Field offset: 0x50

	public List<String> AddText
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public List<ConfirmPurchasePopUpBTN> BTNs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Action CloseCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool CloseEverywhere
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Label
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool Localize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string SpriteName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float SpriteSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Text
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConfirmPurchasePopUpData(string label, string text, bool localize, List<String> addText, bool closeEverywhere, List<ConfirmPurchasePopUpBTN> BTNs, string spriteName, float spriteSize = 250, Action closeCallback = null) { }

	[CompilerGenerated]
	public List<String> get_AddText() { }

	[CompilerGenerated]
	public List<ConfirmPurchasePopUpBTN> get_BTNs() { }

	[CompilerGenerated]
	public Action get_CloseCallback() { }

	[CompilerGenerated]
	public bool get_CloseEverywhere() { }

	[CompilerGenerated]
	public string get_Label() { }

	[CompilerGenerated]
	public bool get_Localize() { }

	[CompilerGenerated]
	public string get_SpriteName() { }

	[CompilerGenerated]
	public float get_SpriteSize() { }

	[CompilerGenerated]
	public string get_Text() { }

}

