namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FilterSparringPitCardPopUp : FilterCardPopUp
{
	[CompilerGenerated]
	private Action<CardTypes> OnCardTypeChanged; //Field offset: 0xC8
	[SerializeField]
	private TabsPanel cardTypeTabs; //Field offset: 0xD0

	public event Action<CardTypes> OnCardTypeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public CardTypes CardType
	{
		 get { } //Length: 32
		 set { } //Length: 144
	}

	public virtual bool IsFilter
	{
		 get { } //Length: 56
	}

	public FilterSparringPitCardPopUp() { }

	[CompilerGenerated]
	public void add_OnCardTypeChanged(Action<CardTypes> value) { }

	public CardTypes get_CardType() { }

	public virtual bool get_IsFilter() { }

	protected virtual void OnChangedInvoke() { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnCardTypeChanged(Action<CardTypes> value) { }

	public virtual void ResetElement() { }

	public void set_CardType(CardTypes value) { }

	public virtual void Setup() { }

	protected virtual void SilentResetFilters() { }

}

