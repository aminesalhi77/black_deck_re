using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigLiveOpsBattlePass : BaseConfig, IConfigLiveOpsBattlePass, ISerializationCallbackReceiver
{
	[SerializeField]
	private LiveOpsBattlePassCommonData? commonData;

	[SerializeField]
	private LiveOpsBattlePassTournamentData? tournamentData;

	private ObscuredInt _obscuredLevelUnlockPrice;

	private ObscuredInt _obscuredLevelsUnlockPrice5;

	private ObscuredInt _obscuredLevelsUnlockPrice10;

	public Color BackgroundColor => default;

	public string DefaultOfferId => null;

	public string PremiumOfferId => null;

	public int LevelExp => 0;

	public int FirstBonusLevel => 0;

	public int BonusLevelRepeat => 0;

	public long AdsCooldown => 0L;

	public int AdsViewExp => 0;

	public int LevelUnlockPrice => 0;

	public int LevelsUnlockPrice5 => 0;

	public int LevelsUnlockPrice10 => 0;

	public string TournamentId => null;

	public int TournamentUnlockLevel => 0;

	public bool IsAnyPassTournament => false;

	public bool IsDefaultTournament => false;

	public bool IsPremiumTournament => false;

	public string GetTournamentRulesKey()
	{
		return null;
	}

	public void OnBeforeSerialize()
	{
	}

	public virtual void OnAfterDeserialize()
	{
	}

	public void UpdateData(LiveOpsBattlePassCommonData common, LiveOpsBattlePassTournamentData? tournament)
	{
	}

	public void UpdateData(LiveOpsBattlePassCommonData commonData, LiveOpsBattlePassTournamentData tournamentData, string eventId)
	{
	}

	private void ValidateFields(string eventId)
	{
	}
}
