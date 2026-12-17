namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardsDynamicGrid : DynamicGrid<CardUI, ICardBase>
{
	[CompilerGenerated]
	private bool <IsUnitTypeState>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private IDeckCard <UpgradeDeckCard>k__BackingField; //Field offset: 0x180

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public bool IsUnitTypeState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public IDeckCard UpgradeDeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public CardsDynamicGrid() { }

	protected virtual DynamicElement<CardUI, ICardBase> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	[CompilerGenerated]
	public bool get_IsUnitTypeState() { }

	[CompilerGenerated]
	public IDeckCard get_UpgradeDeckCard() { }

	[CompilerGenerated]
	public void set_IsUnitTypeState(bool value) { }

	[CompilerGenerated]
	public void set_UpgradeDeckCard(IDeckCard value) { }

}

