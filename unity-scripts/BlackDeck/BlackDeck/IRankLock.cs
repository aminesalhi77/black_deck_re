namespace BlackDeck;

public interface IRankLock
{
	ConfigEnums.LockFeature LockFeature { get; }

	int Rank { get; }

	int Stage { get; }

	int VisibleRank { get; }

	int VisibleStage { get; }

	LockMode Mode { get; set; }

	bool IsShowWindow { get; }

	bool IsShowAtRankUpWindow { get; }

	bool IsCheckBanned { get; }

	string Image { get; }

	string Label { get; }

	string Description { get; }

	string PopUpTag { get; }
}
