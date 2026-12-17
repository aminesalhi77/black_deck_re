namespace BlackDeck.Assets;

[CreateAssetMenu(fileName = "DownloadManager", menuName = "ScriptableObject/Configs/DownloadManager", order = 0)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigDownloadManager : ScriptableObject, IConfigDownloadManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ConfigDownloadGroup, String> <>9__2_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ConfigDownloadGroup, String> <>9__3_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<ConfigDownloadGroup, String> <>9__4_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetDynamicTags>b__3_1(ConfigDownloadGroup g) { }

		[NullableContext(0)]
		internal string <GetMustAwaitTags>b__4_1(ConfigDownloadGroup g) { }

		[NullableContext(0)]
		internal string <GetTags>b__2_1(ConfigDownloadGroup g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public string language; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <GetTags>b__0(ConfigDownloadGroup g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public string language; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <GetDynamicTags>b__0(ConfigDownloadGroup g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public string language; //Field offset: 0x10
		public int currentRank; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <GetMustAwaitTags>b__0(ConfigDownloadGroup g) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string tag; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <GetReferences>b__0(ConfigDownloadGroup g) { }

	}

	[SerializeField]
	private List<ConfigDownloadGroup> groups; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Dictionary<String, Int32> _tagPriorities; //Field offset: 0x20

	public ConfigDownloadManager() { }

	public override IReadOnlyList<String> GetDynamicTags(string language) { }

	public override IReadOnlyList<String> GetMustAwaitTags(int currentRank, string language) { }

	public override int GetPriority(string tag) { }

	public override ValueTuple<IReadOnlyList`1<AssetReferenceT`1<SpriteAtlas>>, AssetReferenceT`1<TMP_SpriteAsset>, AssetReferenceT`1<TMP_FontAsset>> GetReferences(string tag) { }

	public override HashSet<String> GetTags(string language) { }

	public override void ReleaseAtlases() { }

}

