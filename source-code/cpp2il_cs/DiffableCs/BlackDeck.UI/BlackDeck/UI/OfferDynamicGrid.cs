namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class OfferDynamicGrid : DynamicGrid<OfferDynamicPanel, OfferDynamic>
{
	[CompilerGenerated]
	private SourceType <Source>k__BackingField; //Field offset: 0x178

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public SourceType Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OfferDynamicGrid() { }

	protected virtual DynamicElement<OfferDynamicPanel, OfferDynamic> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	[CompilerGenerated]
	public SourceType get_Source() { }

	[CompilerGenerated]
	public void set_Source(SourceType value) { }

}

