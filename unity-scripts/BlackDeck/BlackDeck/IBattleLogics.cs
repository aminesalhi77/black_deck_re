using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IBattleLogics
{
	CancellationTokenSource CancellationToken { get; }

	bool IsPauseMove { set; }

	bool StopEveryTurn { set; }

	IBattleLogicsAI AI { get; }

	IBattleLogicsFields Fields { get; }

	IBattleLogicsDelivery Delivery { get; }

	IBattleLogicsTrigger Trigger { get; }

	IBattleLogicsUtils Utils { get; }

	IBattleLogicsAutoplay Autoplay { get; }

	IBattleLogs BattleLogs { get; }

	IFeatureCampaign FeatureCampaign { get; }

	IFeatureTutorial FeatureTutorial { get; }

	IFeatureBattle FeatureBattle { get; }

	IFeatureCardCollection FeatureCardCollection { get; }

	IFeatureCardInfo FeatureCardInfo { get; }

	IFeatureApplication FeatureApplication { get; }

	ConfigEnums.GameMode GameMode { get; }

	int BattleCardID { get; }

	bool GameStarted { get; }

	int GameFinished { get; }

	int TurnNumber { get; }

	int TurnNumberAutoplay { get; }

	int AllTurnNumber { get; }

	int AllyTurnNumber { get; }

	bool IsLeave { get; }

	bool MoveAvailable { get; }

	bool StaticTriggerRepeat { get; set; }

	int DeadCardInProgress { get; set; }

	ConfigEnums.BattleTeamType CurrentTeamTurnFirst { get; }

	ConfigEnums.BattleTeamType CurrentTeamTurnSecond { get; }

	IReadOnlyList<IBattleCard> StartCardsAlly { get; }

	IReadOnlyList<IBattleCard> StartCardsEnemy { get; }

	bool IsBothTeamControl { get; }

	bool IsAttackAnimation { get; set; }

	bool BlockGiveCardsAlly { get; set; }

	bool BlockGiveCardsEnemy { get; set; }

	event Action OnTurnStarted;

	void StartBattle(bool randomTeamFirst = false);

	void Reset(bool isDispose = false);

	bool InProgressGivesCards();

	bool InProgressBaseAttack();

	UniTask<bool> WaitDeliveryEffectInProgress();

	UniTask<bool> Wait(bool delay = true);

	UniTask<bool> Delay(int millisecondsDelay, bool ignoreTimeScale = false);

	UniTask<bool> WaitWhile(Func<bool> predicate);

	UniTask<bool> WaitForEndOfFrame();

	UniTaskVoid StartMove(IBattleCard attackCard, IBattleCard targetCard);

	UniTaskVoid TryContinueFight();

	UniTaskVoid LeaveGame();

	UniTask AdResurrect(IBattleCard card, RectTransform rectTransform);

	UniTask ExecuteTriggerTurnGodsAlly(IBattleCard targetCard);

	bool IsGodsRestart();

	bool IsValidRogueDaggerTarget(IBattleCard? card);
}
