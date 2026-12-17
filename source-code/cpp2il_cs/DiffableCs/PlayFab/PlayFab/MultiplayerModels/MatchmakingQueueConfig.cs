namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchmakingQueueConfig : PlayFabBaseModel
{
	public BuildAliasParams BuildAliasParams; //Field offset: 0x10
	public string BuildId; //Field offset: 0x18
	public List<DifferenceRule> DifferenceRules; //Field offset: 0x20
	public List<MatchTotalRule> MatchTotalRules; //Field offset: 0x28
	public uint MaxMatchSize; //Field offset: 0x30
	public Nullable<UInt32> MaxTicketSize; //Field offset: 0x34
	public uint MinMatchSize; //Field offset: 0x3C
	public string Name; //Field offset: 0x40
	public RegionSelectionRule RegionSelectionRule; //Field offset: 0x48
	public bool ServerAllocationEnabled; //Field offset: 0x50
	public List<SetIntersectionRule> SetIntersectionRules; //Field offset: 0x58
	public StatisticsVisibilityToPlayers StatisticsVisibilityToPlayers; //Field offset: 0x60
	public List<StringEqualityRule> StringEqualityRules; //Field offset: 0x68
	public List<TeamDifferenceRule> TeamDifferenceRules; //Field offset: 0x70
	public List<MatchmakingQueueTeam> Teams; //Field offset: 0x78
	public TeamSizeBalanceRule TeamSizeBalanceRule; //Field offset: 0x80
	public TeamTicketSizeSimilarityRule TeamTicketSizeSimilarityRule; //Field offset: 0x88

	public MatchmakingQueueConfig() { }

}

