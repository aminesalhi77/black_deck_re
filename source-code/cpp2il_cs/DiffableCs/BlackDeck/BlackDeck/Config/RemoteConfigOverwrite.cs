namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RemoteConfigOverwrite", menuName = "ScriptableObject/RemoteConfigOverwrite/RemoteConfigOverwrite")]
[Nullable(0)]
[NullableContext(1)]
public class RemoteConfigOverwrite : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<TextAsset, String> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <get_ConfigsName>b__5_0(TextAsset x) { }

	}

	private const string OVERWRITE_ID_PREFS_KEY = "RemoteConfigOverwriteId"; //Field offset: 0x0
	[SerializeField]
	private TextAsset[] localRemoteConfigOverrides; //Field offset: 0x18

	public IEnumerable<String> ConfigsName
	{
		 get { } //Length: 252
	}

	public string OverwriteIdPrefsKey
	{
		 get { } //Length: 64
	}

	public RemoteConfigOverwrite() { }

	public void Apply(SayKitRemoteConfig remoteConfig) { }

	public IEnumerable<String> get_ConfigsName() { }

	public string get_OverwriteIdPrefsKey() { }

	[NullableContext(2)]
	public string GetOverwriteId(int index) { }

	private bool TryGetOverwrite(int index, out TextAsset overwrite) { }

}

