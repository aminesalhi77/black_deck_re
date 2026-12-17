namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonCardConfig : IFragmentSummonCardConfig, ISerializationCallbackReceiver
{
	[FromCsv("%Card")]
	[SerializeField]
	internal string cardId; //Field offset: 0x10
	[FromCsv("Rank")]
	[SerializeField]
	internal int rank; //Field offset: 0x18
	[FromCsv("ShardPrice")]
	[SerializeField]
	internal int shardPrice; //Field offset: 0x1C
	[FromCsv("ShardSources")]
	[SerializeField]
	internal string shardSources; //Field offset: 0x20
	[FromCsv("IsEmptyShardSources")]
	[SerializeField]
	internal bool isEmptyShardSources; //Field offset: 0x28
	[FromCsv("Limit")]
	[SerializeField]
	internal int limit; //Field offset: 0x2C
	[FromCsv("InRarityPool")]
	[SerializeField]
	internal int inRarityPool; //Field offset: 0x30
	[FromCsv("Tradable")]
	[SerializeField]
	internal int tradable; //Field offset: 0x34
	private ObscuredInt _obscuredShardPrice; //Field offset: 0x38

	private override string BlackDeck.IFragmentSummonCardConfig.CardId
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IFragmentSummonCardConfig.InRarityPool
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IFragmentSummonCardConfig.IsEmptyShardSources
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IFragmentSummonCardConfig.Limit
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IFragmentSummonCardConfig.Rank
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IFragmentSummonCardConfig.ShardPrice
	{
		private get { } //Length: 48
	}

	private override string BlackDeck.IFragmentSummonCardConfig.ShardSources
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IFragmentSummonCardConfig.Tradable
	{
		private get { } //Length: 8
	}

	public FragmentSummonCardConfig() { }

	private override string BlackDeck.IFragmentSummonCardConfig.get_CardId() { }

	private override int BlackDeck.IFragmentSummonCardConfig.get_InRarityPool() { }

	private override bool BlackDeck.IFragmentSummonCardConfig.get_IsEmptyShardSources() { }

	private override int BlackDeck.IFragmentSummonCardConfig.get_Limit() { }

	private override int BlackDeck.IFragmentSummonCardConfig.get_Rank() { }

	private override int BlackDeck.IFragmentSummonCardConfig.get_ShardPrice() { }

	private override string BlackDeck.IFragmentSummonCardConfig.get_ShardSources() { }

	private override int BlackDeck.IFragmentSummonCardConfig.get_Tradable() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

