namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SelectCardDynamicGrid : DynamicGrid<SelectCard, IDeckCard>
{
	[CompilerGenerated]
	private bool <IsMaxLevelState>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private bool <IsUseCardExpSlider>k__BackingField; //Field offset: 0x179

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public bool IsMaxLevelState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsUseCardExpSlider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public SelectCardDynamicGrid() { }

	protected virtual DynamicElement<SelectCard, IDeckCard> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	[CompilerGenerated]
	public bool get_IsMaxLevelState() { }

	[CompilerGenerated]
	public bool get_IsUseCardExpSlider() { }

	[CompilerGenerated]
	public void set_IsMaxLevelState(bool value) { }

	[CompilerGenerated]
	public void set_IsUseCardExpSlider(bool value) { }

}

