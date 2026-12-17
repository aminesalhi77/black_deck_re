namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class OfferPopUpWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IDataOfferActive <Progress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SourceType <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsAutoOpen>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <IsCheat>k__BackingField; //Field offset: 0x1D

	public bool IsAutoOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsCheat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDataOfferActive Progress
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SourceType Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public OfferPopUpWindowData(IDataOfferActive progress, SourceType source, bool isAutoOpen, bool isCheat = false) { }

	[CompilerGenerated]
	public bool get_IsAutoOpen() { }

	[CompilerGenerated]
	public bool get_IsCheat() { }

	[CompilerGenerated]
	public IDataOfferActive get_Progress() { }

	[CompilerGenerated]
	public SourceType get_Source() { }

}

