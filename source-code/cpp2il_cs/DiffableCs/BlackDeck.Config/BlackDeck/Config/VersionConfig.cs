namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class VersionConfig : IVersionConfig
{
	[SerializeField]
	private string _appVersion; //Field offset: 0x10
	[SerializeField]
	private string _configVersion; //Field offset: 0x18

	public override string AppVersion
	{
		 get { } //Length: 8
	}

	public override string ConfigVersion
	{
		 get { } //Length: 8
	}

	public VersionConfig(string appVersion, string configVersion) { }

	public VersionConfig(Version appVersion, string configVersion) { }

	public override string get_AppVersion() { }

	public override string get_ConfigVersion() { }

}

