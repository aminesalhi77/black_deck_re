namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LootConfig", menuName = "ScriptableObject/LootConfig", order = 3)]
[Nullable(0)]
[NullableContext(1)]
internal class LootConfig : BaseConfig, IConfigLoot, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public string groupId; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <GetGroup>b__0(GameItemGroup x) { }

	}

	[Header("Loot")]
	[SerializeField]
	private List<GameItemGroup> groups; //Field offset: 0x18

	public override IReadOnlyList<IGameItemGroup> Groups
	{
		 get { } //Length: 8
	}

	public LootConfig() { }

	public override IReadOnlyList<IGameItemGroup> get_Groups() { }

	public override IGameItemGroup GetGroup(string groupId) { }

	public override void UpdateConfig(bool strict) { }

}

