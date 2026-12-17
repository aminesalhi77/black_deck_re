namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class WarningPopUpControllerWindowData : WindowData
{
	[CompilerGenerated]
	private readonly string <Label>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Info>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <Localize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Offset>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <CloseEverywhere>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly List<WarningPopUpControllerBTN> <BTNs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<IDataModelItem> <Items>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsNeedHide>k__BackingField; //Field offset: 0x40

	public List<WarningPopUpControllerBTN> BTNs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool CloseEverywhere
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Info
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsNeedHide
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<IDataModelItem> Items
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

	public int Offset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WarningPopUpControllerWindowData(string label, string info, bool localize, List<WarningPopUpControllerBTN> BTNs, int offset = 0, IReadOnlyList<IDataModelItem> items = null, bool closeEverywhere = false, bool isNeedHide = true) { }

	[CompilerGenerated]
	public List<WarningPopUpControllerBTN> get_BTNs() { }

	[CompilerGenerated]
	public bool get_CloseEverywhere() { }

	[CompilerGenerated]
	public string get_Info() { }

	[CompilerGenerated]
	public bool get_IsNeedHide() { }

	[CompilerGenerated]
	public IReadOnlyList<IDataModelItem> get_Items() { }

	[CompilerGenerated]
	public string get_Label() { }

	[CompilerGenerated]
	public bool get_Localize() { }

	[CompilerGenerated]
	public int get_Offset() { }

}

