using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureBattle : IFeature
{
	bool BattleIsStarted { get; }

	IFeatureBattleCard Card { get; }

	IBattleLogics BattleLogics { get; set; }

	bool IsRedealLastBattle { get; }

	float CurrentBattleSpeed { get; }

	float CurrentDisplayableBattleSpeed { get; }

	IBattleWindow BattleWindow { get; }

	MonoBehaviour WindowObject { get; }

	bool UIConnected { get; }

	bool AnimationsEnable { get; }

	IReadOnlyList<IRectTransformArray> AlliesCardsPosition { get; }

	IReadOnlyList<IRectTransformArray> EnemiesCardsPosition { get; }

	int TowerStartFloor { get; }

	int TowerFinishFloor { get; }

	bool NeedSetupTowerBar { get; set; }

	float TowerProgress { get; }

	RectTransform GuildBossRect { get; }

	RectTransform AllyAltarRect { get; }

	RectTransform EnemyAltarRect { get; }

	event Action OnBattleSpeedChanged;

	void StartBattle(IDataAI botAI, IDataAI playerAI, bool withUI = false, bool animationsEnable = false, bool randomTeamFirst = false, bool isRedeal = false);

	void StopBattle(Action onClose = null, bool isHideLoadPanel = true, bool force = false);

	void ResetBattle();

	void SetDefaultGameSpeed();

	UniTask BattleVictory();

	UniTask BattleDefeat();

	void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team, bool shuffle = true);

	void SetupBotConfig(IDataAI enemyBotAI);

	void SetupPlayerConfig(IDataAI playerBotAI);

	(ConfigEnums.GameMode, Action) OnLeaveButtonClick();

	void OnAutoplayButtonClick(Action whenBlocked);

	void OnXSpeedButtonClick();

	void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action);

	void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action);

	RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType);

	void GiveStealthCard(IBattleCard card);

	void GiveCard(IBattleCard card, Action onStart = null, Action onFinish = null);

	void OnAllyTurnStart();

	void SetStateLeaveButtonCanvas(bool state);

	void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType teamType);

	void SetBarText(string text, bool localize = false);

	void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond);

	void DisableBackgroundFade();

	void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer);

	void SetupAutoplayDefault();

	void SetupAutoplayBlock();

	void ShowAutoplay(bool animation);

	void HideAutoplay(bool animation);

	void SetBattleSpeed(int battleSpeed);

	void BaseAttack(IBattleCard attackCard, IBattleCard targetCard, Action onCompleteHit, Action onCompleteFull);

	void RangedAttack(IBattleCard attackCard, IBattleCard targetCard, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull);

	void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

	void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

	void ScaleShakeAnimation(IBattleCard card);

	void ShakeUI(bool full = true);

	void ShakeUIGuildBossAttack();

	void UpdateDebug();

	void ShowDamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type);

	void HideDamageBubble(IBattleCard card);

	void PlayFX(IBattleCard card, ConfigEnums.CardParticleEffectsType type, Action? callback = null);

	void PlayFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type);

	void PlayFX(IBattleCard card, ConfigEnums.CardAnimationEffectsType type, Action? callback = null, Action? animationCallback = null);

	void StopFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type);

	void SetupTowerBar(int towerFloor, int unitsCount);

	ITowerBattleCheckpointUI GetTowerBattleCheckpointUI();

	void TowerShowCheckpoint(IReadOnlyList<IDeckCard> cards);

	void TowerCardDestroyed();

	void SetGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty);

	void GiveCardGuildBoss(IBattleCard battleCard, Action onStart = null, Action onFinish = null);

	void AddCardGuildBoss(IBattleCard battleCard);

	void UpdateGuildBossHp();

	void UpdateGuildBossAbilityStep();

	void GuildBossStartAnimation();

	void GuildBossEndAnimation();

	void SetGuildBossBackFxState(bool isActive);

	void SetCardInactive();

	void SetCardActive();

	void SetGuildBossPauseBattle(bool isPause);

	void AddCardAltar(IBattleCard battleCard, bool isAlly);

	void UpdateGodsAbility(ConfigEnums.BattleTeamType teamType);

	void SetupGodsHp();

	void UpdateGodsHp();
}
