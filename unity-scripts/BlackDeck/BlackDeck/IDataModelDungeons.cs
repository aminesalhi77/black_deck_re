namespace BlackDeck;

public interface IDataModelDungeons
{
	int LastDungeonsEpisodeEntered { get; }

	int LastDungeonsLevelEntered { get; }

	bool IsAlertDungeonsAllEnergy { get; }

	bool IsAlertDungeonsFactionEnergy { get; }

	IDataModelProgressDungeon GetProgress(string id);
}
