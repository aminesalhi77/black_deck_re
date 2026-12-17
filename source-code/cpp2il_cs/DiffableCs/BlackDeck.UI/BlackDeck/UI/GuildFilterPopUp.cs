namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildFilterPopUp : BasePopUp
{
	[NullableContext(0)]
	internal enum FilterGuildType
	{
		All = 0,
		Open = 1,
		Private = 2,
	}

	[CompilerGenerated]
	private Action<FilterGuildType, String> OnChanged; //Field offset: 0x60
	[SerializeField]
	private TabsPanel typeTabs; //Field offset: 0x68
	[SerializeField]
	private TMP_Text languageText; //Field offset: 0x70
	[SerializeField]
	private GameObject disableFilterState; //Field offset: 0x78
	private bool _ignoreChanged; //Field offset: 0x80
	private string _language; //Field offset: 0x88
	private IBaseWindow _languageSelectionPopUp; //Field offset: 0x90

	public event Action<FilterGuildType, String> OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public bool IsFilterActive
	{
		 get { } //Length: 260
	}

	public string Language
	{
		 get { } //Length: 8
		 set { } //Length: 364
	}

	public FilterGuildType Type
	{
		 get { } //Length: 28
		 set { } //Length: 140
	}

	public GuildFilterPopUp() { }

	[CompilerGenerated]
	private void <OnLanguageTap>b__21_0(string lang) { }

	[CompilerGenerated]
	public void add_OnChanged(Action<FilterGuildType, String> value) { }

	private void Changed() { }

	public bool get_IsFilterActive() { }

	public string get_Language() { }

	public FilterGuildType get_Type() { }

	protected virtual List<GameObject> GetTapGameObjects() { }

	private void OnAfterCloseWindow(IBaseWindow window) { }

	protected override void OnChangedInvoke() { }

	public virtual void OnCreate() { }

	public void OnLanguageTap() { }

	protected void OnTabSelected(TabInfo tabInfo) { }

	[CompilerGenerated]
	public void remove_OnChanged(Action<FilterGuildType, String> value) { }

	public virtual void ResetElement() { }

	public void set_Language(string value) { }

	public void set_Type(FilterGuildType value) { }

	public override void Setup() { }

	public void Setup(FilterGuildType type, string language) { }

	protected override void SilentResetFilters() { }

}

