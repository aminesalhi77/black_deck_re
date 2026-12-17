namespace BlackDeck;

[NullableContext(1)]
public interface ILocalization
{

	public event Action LocalizationChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public string Language
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_LocalizationChanged(Action value) { }

	public string get_Language() { }

	public void InitBuiltInLocalization() { }

	public bool IsHaveLocalize(string keys) { }

	public UniTask LocalizationLoad(string bundleName, CancellationToken token) { }

	public string Localize(string localizationKey) { }

	public string Localize(string localizationKey, Object[] args) { }

	[CompilerGenerated]
	public void remove_LocalizationChanged(Action value) { }

	public void set_Language(string value) { }

	public LocalizationValidationResult ValidateSimple(IEnumerable<String> keys) { }

}

