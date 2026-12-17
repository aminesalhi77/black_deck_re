namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FusionConfig", menuName = "ScriptableObject/Configs/FusionConfig")]
[Nullable(0)]
[NullableContext(1)]
public class FusionConfig : BaseConfig, IConfigFusion, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <Get>b__0(FuseCardConfig x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string fuseId; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <GetResources>b__0(FuseCardConfig x) { }

	}

	[SerializeField]
	private List<FuseCardConfig> fusionCardConfig; //Field offset: 0x18

	private override IReadOnlyList<IConfigFuseCard> BlackDeck.IConfigFusion.ConfigFuseCards
	{
		private get { } //Length: 8
	}

	public FusionConfig() { }

	private override IReadOnlyList<IConfigFuseCard> BlackDeck.IConfigFusion.get_ConfigFuseCards() { }

	public override IConfigFuseCard Get(string id) { }

	public override IReadOnlyList<IConfigFuseCard> GetAllMainFuses() { }

	public override IConfigFuseResources GetResources(string fuseId, int slotIndex) { }

	public override IReadOnlyList<IConfigFuseCard> GetSubFuses(string id) { }

	public override bool HaseFuseWithId(string id) { }

	public override void UpdateConfig(bool strict) { }

}

