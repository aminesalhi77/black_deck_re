namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FragmentSummonConfig", menuName = "ScriptableObject/FragmentSummon/FragmentSummonConfig", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonConfig : BaseConfig, IAutoConfigurable, IFragmentSummonConfig, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<FragmentSummonCardConfig, Int32> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnAfterDeserialize>b__11_0(FragmentSummonCardConfig c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <Get>b__0(FragmentSummonCardConfig x) { }

	}

	[SerializeField]
	internal List<FragmentSummonCardConfig> fragmentSummon; //Field offset: 0x18
	[SerializeField]
	internal List<Int32> ranksList; //Field offset: 0x20
	[SerializeField]
	[Space]
	internal string universalShardSources; //Field offset: 0x28

	private override IReadOnlyList<IFragmentSummonCardConfig> BlackDeck.IFragmentSummonConfig.FragmentSummon
	{
		private get { } //Length: 8
	}

	public override IReadOnlyList<Int32> RanksList
	{
		 get { } //Length: 8
	}

	public override string UniversalShardSources
	{
		 get { } //Length: 8
	}

	public FragmentSummonConfig() { }

	private override IReadOnlyList<IFragmentSummonCardConfig> BlackDeck.IFragmentSummonConfig.get_FragmentSummon() { }

	public override IFragmentSummonCardConfig Get(string cardId) { }

	public override IReadOnlyList<Int32> get_RanksList() { }

	public override string get_UniversalShardSources() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public override void UpdateConfig(bool strict) { }

}

