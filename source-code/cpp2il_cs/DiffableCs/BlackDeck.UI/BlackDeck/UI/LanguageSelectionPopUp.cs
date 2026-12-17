namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LanguageSelectionPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public LanguageSelectionPopUp <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string lang; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal void <SetupButton>b__0() { }

	}

	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x118
	[SerializeField]
	private String[] availableLanguages; //Field offset: 0x120
	[SerializeField]
	private DefaultButton currentLanguageButtonPrefab; //Field offset: 0x128
	[SerializeField]
	private DefaultButton otherLanguageButtonPrefab; //Field offset: 0x130
	private bool _isAllLangugesButton; //Field offset: 0x138
	private string _currentLanguage; //Field offset: 0x140
	private Action<String> _onSelectLanguage; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LanguageSelectionPopUp() { }

	public virtual void AddData(WindowData data) { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	private void SetupButton(string lang, bool isCurrent, string localizeKey) { }

	private void SetupButtons() { }

}

