namespace UnityEngine.Localization.Settings;

[Nullable(0)]
[NullableContext(1)]
public class PlayerPrefLocaleSelector : IStartupLocaleSelector, IInitialize
{
	[SerializeField]
	private string m_PlayerPreferenceKey; //Field offset: 0x10

	public string PlayerPreferenceKey
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PlayerPrefLocaleSelector() { }

	public string get_PlayerPreferenceKey() { }

	public override Locale GetStartupLocale(ILocalesProvider availableLocales) { }

	public override void PostInitialization(LocalizationSettings settings) { }

	public void set_PlayerPreferenceKey(string value) { }

}

