namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureMiniGames : IFeature
{

	public event Action<Boolean> OnComplete
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int AvailableBattlePuzzles
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelMission> BattlePuzzlesMissions
	{
		 get { } //Length: 0
	}

	public bool IsBattlePuzzlesActive
	{
		 get { } //Length: 0
	}

	public bool IsLoadingGame
	{
		 get { } //Length: 0
	}

	public bool IsTutorialFingerBattlePuzzle
	{
		 get { } //Length: 0
	}

	public MiniGameMode Mode
	{
		 get { } //Length: 0
	}

	public IConfigBattlePuzzle NextBattlePuzzles
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnComplete(Action<Boolean> value) { }

	public UniTask CompleteMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token) { }

	public UniTask CompleteMiniGame(IReadOnlyList<IDataModelItem> loot, IMinigameLogs logs, CancellationToken token) { }

	public UniTask<Boolean> DefeatMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token) { }

	public int get_AvailableBattlePuzzles() { }

	public IReadOnlyList<IDataModelMission> get_BattlePuzzlesMissions() { }

	public bool get_IsBattlePuzzlesActive() { }

	public bool get_IsLoadingGame() { }

	public bool get_IsTutorialFingerBattlePuzzle() { }

	public MiniGameMode get_Mode() { }

	public IConfigBattlePuzzle get_NextBattlePuzzles() { }

	public IReadOnlyList<IDataModelItem> GetReward(IConfigMiniGame configMiniGame) { }

	public void LeaveMiniGame() { }

	public void PlayMiniGame(MiniGameMode mode, bool isLoading, bool isTutorial) { }

	[CompilerGenerated]
	public void remove_OnComplete(Action<Boolean> value) { }

}

