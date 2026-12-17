using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMiniGames : IFeature
{
	MiniGameMode Mode { get; }

	bool IsLoadingGame { get; }

	int AvailableBattlePuzzles { get; }

	IConfigBattlePuzzle NextBattlePuzzles { get; }

	bool IsBattlePuzzlesActive { get; }

	bool IsTutorialFingerBattlePuzzle { get; }

	IReadOnlyList<IDataModelMission> BattlePuzzlesMissions { get; }

	event Action<bool> OnComplete;

	IReadOnlyList<IDataModelItem> GetReward(IConfigMiniGame configMiniGame);

	void PlayMiniGame(MiniGameMode mode, bool isLoading, bool isTutorial);

	UniTask CompleteMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token);

	UniTask CompleteMiniGame(IReadOnlyList<IDataModelItem> loot, IMinigameLogs logs, CancellationToken token);

	UniTask<bool> DefeatMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token);

	void LeaveMiniGame();
}
