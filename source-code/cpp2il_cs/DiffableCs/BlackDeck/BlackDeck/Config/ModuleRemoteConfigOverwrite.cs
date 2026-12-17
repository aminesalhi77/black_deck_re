namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ModuleRemoteConfigOverwrite : MonoBehaviour, IRemoteConfigOverwrite, IModule
{
	[SerializeField]
	private RemoteConfigOverwrite remoteConfigOverwrite; //Field offset: 0x20

	public override IEnumerable<String> ConfigsName
	{
		 get { } //Length: 24
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public override string OverwriteIdPrefsKey
	{
		 get { } //Length: 76
	}

	public ModuleRemoteConfigOverwrite() { }

	public override void Apply(SayKitRemoteConfig remoteConfig) { }

	public override IEnumerable<String> get_ConfigsName() { }

	public override int get_Order() { }

	public override string get_OverwriteIdPrefsKey() { }

	[NullableContext(2)]
	public override string GetOverwriteId(int index) { }

}

