namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestTraitLevelUp : BaseRequest<DataRequestTraitLevelUp, DataResultTraitLevelUp>
{
	public string UpgradeCardId; //Field offset: 0x48
	public IReadOnlyList<String> SacrificeCardIds; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"resource", "rarity", "amount"})]
	public IReadOnlyList<ValueTuple`3<ResourceType, Int32, Int32>> SacrificeEvolveResources; //Field offset: 0x58

	public DataRequestTraitLevelUp() { }

}

