using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureCheats : IFeature
{
	bool IsTestNotification { get; }

	bool IsClickObjectEnable { get; }

	bool IsUseFuseWithoutCards { get; }

	List<string> SelectedCards { get; set; }

	string SelectedGod { get; set; }

	bool ShowPowersInfoDebug { get; }

	bool OverrideNetworkMode { get; set; }

	bool OverrideNakamaSettings { get; set; }

	NetworkMode NetworkMode { get; set; }

	string NakamaScheme { get; set; }

	string NakamaServerAddress { get; set; }

	string NakamaServerKey { get; set; }

	int NakamaServerPort { get; set; }

	int GuildShard { get; }

	string EnemyGuildId { get; set; }

	string WarId { get; set; }

	bool IsCopyDeckButtonsActive { get; }

	void AddOffers(List<string> ids);

	void ShowDebugPanel();

	void x5();

	void SkipTutorial();

	void SetRank(int rank);

	void SetCups(int cups);

	void AddResource(ConfigEnums.ResourceType resourceType, int resourceCount);

	IDataModelArenaPlayer ChangeArenaPlayerCardsDefend(IDataModelArenaPlayer dataPlayer, IReadOnlyList<IDeckCard> cards);

	IArenaPlayerCheatConverter GetArenaPlayerCheatConverter();
}
