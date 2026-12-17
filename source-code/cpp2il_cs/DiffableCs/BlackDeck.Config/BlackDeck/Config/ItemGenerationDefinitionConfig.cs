namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ItemGenerationDefinitionConfig : IConfigItemGenerationDefinition
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[FormerlySerializedAs("slotKey")]
	[SerializeField]
	private string slot; //Field offset: 0x18
	[FormerlySerializedAs("setIdKey")]
	[SerializeField]
	private string set; //Field offset: 0x20
	[FormerlySerializedAs("rarityKey")]
	[SerializeField]
	private string rarity; //Field offset: 0x28
	[FormerlySerializedAs("rankKey")]
	[SerializeField]
	private string rank; //Field offset: 0x30
	[SerializeField]
	private string primaryStat; //Field offset: 0x38
	[SerializeField]
	private List<String> stats; //Field offset: 0x40

	public override string Id
	{
		 get { } //Length: 8
	}

	public override string PrimaryStatKey
	{
		 get { } //Length: 8
	}

	public override string RankKey
	{
		 get { } //Length: 8
	}

	public override string RarityKey
	{
		 get { } //Length: 8
	}

	public override string SetIdKey
	{
		 get { } //Length: 8
	}

	public override string SlotKey
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> Stats
	{
		 get { } //Length: 8
	}

	public ItemGenerationDefinitionConfig(String[] value) { }

	public override string get_Id() { }

	public override string get_PrimaryStatKey() { }

	public override string get_RankKey() { }

	public override string get_RarityKey() { }

	public override string get_SetIdKey() { }

	public override string get_SlotKey() { }

	public override IReadOnlyList<String> get_Stats() { }

}

