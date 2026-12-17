namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FilterUpgradeCardPopUp : FilterCardPopUp
{
	[NullableContext(0)]
	internal enum FilterUpgradeType
	{
		All = 0,
		Cards = 1,
		Items = 2,
	}

	[CompilerGenerated]
	private Action<FilterUpgradeType> OnUpgradeTypeChanged; //Field offset: 0xC8
	[SerializeField]
	private TabsPanel upgradeTypeTabs; //Field offset: 0xD0

	public event Action<FilterUpgradeType> OnUpgradeTypeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public virtual bool IsFilter
	{
		 get { } //Length: 56
	}

	public FilterUpgradeType UpgradeType
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public FilterUpgradeCardPopUp() { }

	[CompilerGenerated]
	public void add_OnUpgradeTypeChanged(Action<FilterUpgradeType> value) { }

	public virtual bool get_IsFilter() { }

	public FilterUpgradeType get_UpgradeType() { }

	protected virtual void OnChangedInvoke() { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnUpgradeTypeChanged(Action<FilterUpgradeType> value) { }

	public virtual void ResetElement() { }

	public void set_UpgradeType(FilterUpgradeType value) { }

	public virtual void Setup() { }

	protected virtual void SilentResetFilters() { }

}

