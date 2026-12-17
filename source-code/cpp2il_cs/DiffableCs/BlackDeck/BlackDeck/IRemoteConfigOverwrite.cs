namespace BlackDeck;

[NullableContext(1)]
public interface IRemoteConfigOverwrite : IModule
{

	public IEnumerable<String> ConfigsName
	{
		 get { } //Length: 0
	}

	public string OverwriteIdPrefsKey
	{
		 get { } //Length: 0
	}

	public void Apply(SayKitRemoteConfig remoteConfig) { }

	public IEnumerable<String> get_ConfigsName() { }

	public string get_OverwriteIdPrefsKey() { }

	[NullableContext(2)]
	public string GetOverwriteId(int index) { }

}

