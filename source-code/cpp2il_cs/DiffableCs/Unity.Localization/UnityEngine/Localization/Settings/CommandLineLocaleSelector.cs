namespace UnityEngine.Localization.Settings;

[Nullable(0)]
[NullableContext(1)]
public class CommandLineLocaleSelector : IStartupLocaleSelector
{
	[SerializeField]
	private string m_CommandLineArgument; //Field offset: 0x10

	public string CommandLineArgument
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public CommandLineLocaleSelector() { }

	public string get_CommandLineArgument() { }

	public override Locale GetStartupLocale(ILocalesProvider availableLocales) { }

	public void set_CommandLineArgument(string value) { }

}

