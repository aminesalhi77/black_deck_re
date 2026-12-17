using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using CodeStage.AntiCheat.ObscuredTypes;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json.Linq;
using UnityEngine;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck.Data
{
	public class BattleLogs : IBattleLogs
	{
		private class BattleStats : IBattleStats
		{
			public int TurnEntered
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public int Attacked
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public int WasAttacked
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public bool CardWasDead
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public bool WasRevived
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public int TurnWhenDied
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public List<string> LastAttackingCardTags
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public BattleStats()
			{
				throw null;
			}
		}

		private class DeadResult : IBattleDataDeadResult
		{
			public string CardConfigId
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public IReadOnlyList<string> LastAttackingCardTags
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public int TurnWhenDied
			{
				get
				{
					throw null;
				}
				set
				{
					throw null;
				}
			}

			public DeadResult(IBattleCard card, IReadOnlyList<string> lastAttackingCardTags, int turnWhenDied)
			{
				throw null;
			}
		}

		private readonly DateTime _battleStartTime;

		private readonly Dictionary<IBattleCard, BattleStats> _friendsCardsStats;

		private readonly Dictionary<IBattleCard, BattleStats> _enemiesCardsStats;

		private readonly List<IBattleCardEffect> _appliedEffect;

		private ConfigEnums.GameMode _gameMode;

		private BigNumber _allDeckBasePower;

		public bool BossInLevel
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public BigNumber StartDeckPowerAlly
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public BigNumber StartDeckPowerEnemy
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int AllyDeckCardsCount
		{
			get
			{
				throw null;
			}
		}

		public int AllyDeckEquipedCardsCount
		{
			get
			{
				throw null;
			}
		}

		public int AllyDeckEquipAmount
		{
			get
			{
				throw null;
			}
		}

		public double AllyDeckNonEquipPower
		{
			get
			{
				throw null;
			}
		}

		public double AllyDeckBasePower
		{
			get
			{
				throw null;
			}
		}

		public BattleLogs(IReadOnlyList<IBattleCard> startCardsAlly, IReadOnlyList<IBattleCard> startCardsEnemy, bool sendAnalytics, ConfigEnums.GameMode mode)
		{
			throw null;
		}

		public void AddStartGuildBossCards(IReadOnlyList<IBattleCard> startCards)
		{
			throw null;
		}

		public void AddGuildBossCard(IBattleCard card)
		{
			throw null;
		}

		public void SetTurnEntered(IBattleCard inCard, ConfigEnums.BattleTeamType team, int turn)
		{
			throw null;
		}

		public void OnCardApplyEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		public void OnCardAttack(IBattleCard attackCard, IBattleCard defendCard)
		{
			throw null;
		}

		public void OnCardDead(IBattleCard card, int turnNumber)
		{
			throw null;
		}

		public void OnCardRevived(IBattleCard card)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCardEffect> GetCardsAppliedEffects()
		{
			throw null;
		}

		public IReadOnlyList<IBattleDataDeadResult> GetDeadEnemyCards()
		{
			throw null;
		}

		public Dictionary<string, object> GenerateBattleLog(IReadOnlyList<IBattleCard> friendsCards, IReadOnlyList<IBattleCard> enemiesCards)
		{
			throw null;
		}

		public JObject GetCardsDeckObject(ConfigEnums.BattleTeamType battleTeamType)
		{
			throw null;
		}

		private JObject CreateCardsDeckObject(Dictionary<IBattleCard, BattleStats> cardsInDeck)
		{
			throw null;
		}

		private JObject CreateCardObject(Dictionary<IBattleCard, BattleStats> cardsInDeck, IBattleCard card)
		{
			throw null;
		}

		public int MinimumCardLevel(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public bool HaveDeadCards(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public int FoilCards(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}
	}
}
namespace BlackDeck.Battle
{
	public class BattleLogics : IBattleLogics
	{
		private sealed class <>c__DisplayClass194_0
		{
			public bool isAnimation;

			public BattleLogics <>4__this;

			public IBattleCard target;

			public Func<bool> <>9__3;

			public <>c__DisplayClass194_0()
			{
				throw null;
			}

			internal bool <ExecuteRogueDaggers>b__3()
			{
				throw null;
			}

			internal void <ExecuteRogueDaggers>g__Action|2()
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass218_0
		{
			public BattleLogics <>4__this;

			public bool isAnimationInProgress;

			public bool isShake;

			public <>c__DisplayClass218_0()
			{
				throw null;
			}

			internal void <ExecuteTriggerTurnGuildBoss>g__FxCallbackAction|0()
			{
				throw null;
			}

			internal bool <ExecuteTriggerTurnGuildBoss>b__1()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AdResurrect>d__201 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IBattleCard card;

			public BattleLogics <>4__this;

			public RectTransform rectTransform;

			private string <deliveryKey>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleBegin>d__179 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private IFeatureTutorialStage <active>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleBeginGiveCards>d__180 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private int <addCount>5__2;

			private UniTask<int>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <BattleBeginGiveCardsGuildBoss>d__213 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<int>.Awaiter <>u__1;

			private int <addCount>5__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckLeaderIsAlive>d__199 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			public ConfigEnums.BattleTeamType teamType;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Delay>d__176 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			public int millisecondsDelay;

			public bool ignoreTimeScale;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ExecuteAfterAltarActivationTrigger>d__211 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			public ConfigEnums.BattleTeamType teamType;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ExecuteRogueDaggers>d__194 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private <>c__DisplayClass194_0 <>8__1;

			private IEnumerator<IBattleCard> <>7__wrap1;

			private IBattleCard <card>5__3;

			private List<IBattleCardEffect> <effects>5__4;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ExecuteTriggerTurnGodsAlly>d__210 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			public IBattleCard targetCard;

			private IBattleCard <card>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ExecuteTriggerTurnGodsEnemy>d__209 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private IBattleCard <card>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ExecuteTriggerTurnGuildBoss>d__218 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private <>c__DisplayClass218_0 <>8__1;

			private IBattleCard <card>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCardGuildBoss>d__216 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCards>d__205 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<int> <>t__builder;

			public BattleLogics <>4__this;

			public ConfigEnums.BattleTeamType team;

			public int amount;

			private IEnumerator<IBattleCard> <>7__wrap1;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<(bool, int)>.Awaiter <>u__2;

			private UniTask<int>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCardsGods>d__212 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(bool, int)> <>t__builder;

			public BattleLogics <>4__this;

			public ConfigEnums.BattleTeamType team;

			public int amount;

			private UniTask<int>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCardsGuildBoss>d__214 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(bool, int)> <>t__builder;

			public BattleLogics <>4__this;

			public ConfigEnums.BattleTeamType team;

			public int amount;

			private UniTask<int>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <IsLeadersAlive>d__198 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			private bool <isFirstLeaderAlive>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <KillAllCards>d__202 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			public ConfigEnums.BattleTeamType teamType;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LeaveGame>d__200 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <NextTurn>d__168 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ProcessGuildBoss>d__215 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<int> <>t__builder;

			public BattleLogics <>4__this;

			public int amount;

			private int <count>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartMove>d__183 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			public IBattleCard attackCard;

			public IBattleCard targetCard;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private UniTask<int>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TransferTurn>d__169 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private int <battleStage>5__2;

			private IEnumerator<IBattleCard> <>7__wrap2;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryContinueFight>d__184 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask<int>.Awaiter <>u__2;

			private UniTask.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Wait>d__175 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			public bool delay;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitDeliveryEffectInProgress>d__174 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitForEndOfFrame>d__178 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitForMoveStarted>d__170 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitForRedealCards>d__181 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogics <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WaitWhile>d__177 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogics <>4__this;

			public Func<bool> predicate;

			private UniTask.Awaiter <>u__1;

			private TaskAwaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnTurnStarted;

		private readonly BattleLogicsAI _ai;

		private readonly BattleLogicsFields _fields;

		private readonly BattleLogicsDelivery _delivery;

		private readonly BattleLogicsTrigger _trigger;

		private readonly BattleLogicsUtils _utils;

		private readonly BattleLogicsAutoplay _autoplay;

		private readonly BattleLogicsAds _ads;

		private BattleLogs _battleLogs;

		private int _battleCardID;

		public const int BaseDelay = 250;

		public const int StartDelay = 500;

		public const int GiveCardDelay = 150;

		public const int DeadDelay = 850;

		private ObscuredBool _gameStarted;

		private ObscuredInt _gameFinished;

		private ObscuredInt _turnNumber;

		private ObscuredInt _turnNumberAutoplay;

		private ObscuredInt _allyTurnNumber;

		private ObscuredBool _isLeave;

		public ObscuredInt BaseAttackInProgress;

		public ObscuredInt GivesCardsInProgress;

		private ObscuredBool _moveAvailable;

		private ObscuredBool _staticTriggerRepeat;

		private ObscuredInt _deadCardInProgress;

		private ObscuredBool _isAttackAnimation;

		private ObscuredBool _blockGiveCardsAlly;

		private ObscuredBool _blockGiveCardsEnemy;

		private DateTime _timeStartBattle;

		private BigNumber _mageLuckCycleAlly;

		private BigNumber _mageLuckCycleEnemy;

		private BigNumber _attackCardMageLuckValue;

		private IBattleCard _allyRogueTarget;

		private IBattleCard _enemyRogueTarget;

		public CancellationTokenSource CancellationToken
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsPauseMove
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool StopEveryTurn
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IBattleLogicsAI AI
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogicsFields Fields
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogicsDelivery Delivery
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogicsTrigger Trigger
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogicsUtils Utils
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogicsAutoplay Autoplay
		{
			get
			{
				throw null;
			}
		}

		public IBattleLogs BattleLogs
		{
			get
			{
				throw null;
			}
		}

		public IFeatureApplication FeatureApplication
		{
			get
			{
				throw null;
			}
		}

		public IFeatureCampaign FeatureCampaign
		{
			get
			{
				throw null;
			}
		}

		public IFeatureDungeons FeatureDungeons
		{
			get
			{
				throw null;
			}
		}

		public IFeatureTutorial FeatureTutorial
		{
			get
			{
				throw null;
			}
		}

		public IFeatureAdRewards FeatureAdRewards
		{
			get
			{
				throw null;
			}
		}

		public IFeatureAutoGrinding FeatureAutoGrinding
		{
			get
			{
				throw null;
			}
		}

		public IFeatureBattle FeatureBattle
		{
			get
			{
				throw null;
			}
		}

		public IFeatureTower FeatureTower
		{
			get
			{
				throw null;
			}
		}

		public IFeatureCardCollection FeatureCardCollection
		{
			get
			{
				throw null;
			}
		}

		public IFeatureCardInfo FeatureCardInfo
		{
			get
			{
				throw null;
			}
		}

		public IFeaturePreBattleWindows FeaturePreBattleWindows
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GameMode GameMode
		{
			get
			{
				throw null;
			}
		}

		public int BattleCardID
		{
			get
			{
				throw null;
			}
		}

		public int TargetStage
		{
			get
			{
				throw null;
			}
		}

		public bool GameStarted
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int GameFinished
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int TurnNumber
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int TurnNumberAutoplay
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int AllTurnNumber
		{
			get
			{
				throw null;
			}
		}

		public int AllyTurnNumber
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsLeave
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Dictionary<string, float> DeliveryEffectsInProgress
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool MoveAvailable
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool StaticTriggerRepeat
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int DeadCardInProgress
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ConfigEnums.BattleTeamType CurrentTeamTurnFirst
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ConfigEnums.BattleTeamType CurrentTeamTurnSecond
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCard> StartCardsAlly
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCard> StartCardsEnemy
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsBothTeamControl
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsAttackAnimation
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool BlockGiveCardsAlly
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool BlockGiveCardsEnemy
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public event Action OnTurnStarted
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public BattleLogics()
		{
			throw null;
		}

		~BattleLogics()
		{
			throw null;
		}

		public void StartBattle(bool randomTeamFirst = false)
		{
			throw null;
		}

		public void Reset(bool isDisposeReset = false)
		{
			throw null;
		}

		private bool BlockGiveCardsByTeam(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		private UniTask<bool> NextTurn()
		{
			throw null;
		}

		private UniTask TransferTurn()
		{
			throw null;
		}

		private UniTask WaitForMoveStarted()
		{
			throw null;
		}

		private bool InProgress()
		{
			throw null;
		}

		public bool InProgressGivesCards()
		{
			throw null;
		}

		public bool InProgressBaseAttack()
		{
			throw null;
		}

		public UniTask<bool> WaitDeliveryEffectInProgress()
		{
			throw null;
		}

		public UniTask<bool> Wait(bool delay = true)
		{
			throw null;
		}

		public UniTask<bool> Delay(int millisecondsDelay, bool ignoreTimeScale = false)
		{
			throw null;
		}

		public UniTask<bool> WaitWhile(Func<bool> predicate)
		{
			throw null;
		}

		public UniTask<bool> WaitForEndOfFrame()
		{
			throw null;
		}

		private UniTask BattleBegin()
		{
			throw null;
		}

		private UniTask BattleBeginGiveCards()
		{
			throw null;
		}

		private UniTask WaitForRedealCards()
		{
			throw null;
		}

		public void StartMove(IBattleMoveResult move)
		{
			throw null;
		}

		public UniTaskVoid StartMove(IBattleCard attackCard, IBattleCard targetCard)
		{
			throw null;
		}

		public UniTaskVoid TryContinueFight()
		{
			throw null;
		}

		public bool IsGodsRestart()
		{
			throw null;
		}

		private void CalculateMageLuck(IBattleCard card)
		{
			throw null;
		}

		private bool IsMageLuck()
		{
			throw null;
		}

		private IBattleCard GetRogueDaggerTarget(IReadOnlyList<IBattleCard> cards)
		{
			throw null;
		}

		public bool IsValidRogueDaggerTarget(IBattleCard card)
		{
			throw null;
		}

		private void ValidateRogueTarget(ConfigEnums.BattleTeamType teamType, IReadOnlyList<IBattleCard> cards)
		{
			throw null;
		}

		private void UpdateRogueDaggers(IBattleCard targetCard = null)
		{
			throw null;
		}

		private void SetRogueDaggerTarget(IReadOnlyList<IBattleCard> cards, IBattleCard targetCard)
		{
			throw null;
		}

		private void ResetRogueTargets()
		{
			throw null;
		}

		private UniTask ExecuteRogueDaggers()
		{
			throw null;
		}

		private bool CheckGameIsEnd()
		{
			throw null;
		}

		private bool CheckGameIsWin()
		{
			throw null;
		}

		private bool CheckGameIsLose()
		{
			throw null;
		}

		private UniTask<bool> IsLeadersAlive()
		{
			throw null;
		}

		private UniTask<bool> CheckLeaderIsAlive(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public UniTaskVoid LeaveGame()
		{
			throw null;
		}

		public UniTask AdResurrect(IBattleCard card, RectTransform rectTransform)
		{
			throw null;
		}

		private UniTask<bool> KillAllCards(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		private bool CheckContinueTurn(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private bool CheckSkipTurn(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private UniTask<int> GiveCards(ConfigEnums.BattleTeamType team, int amount = -1)
		{
			throw null;
		}

		private IEnumerable<IBattleCard> GetSummonInProgressCards()
		{
			throw null;
		}

		private bool IsVisualEffectsInProgress()
		{
			throw null;
		}

		private void GodsAllyMoveStarted()
		{
			throw null;
		}

		private UniTask ExecuteTriggerTurnGodsEnemy()
		{
			throw null;
		}

		public UniTask ExecuteTriggerTurnGodsAlly(IBattleCard targetCard)
		{
			throw null;
		}

		private UniTask ExecuteAfterAltarActivationTrigger(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		private UniTask<(bool, int)> GiveCardsGods(ConfigEnums.BattleTeamType team, int amount)
		{
			throw null;
		}

		private UniTask<bool> BattleBeginGiveCardsGuildBoss()
		{
			throw null;
		}

		private UniTask<(bool, int)> GiveCardsGuildBoss(ConfigEnums.BattleTeamType team, int amount)
		{
			throw null;
		}

		private UniTask<int> ProcessGuildBoss(int amount = -1)
		{
			throw null;
		}

		private UniTask GiveCardGuildBoss()
		{
			throw null;
		}

		private void TurnCompletedGuildBoss()
		{
			throw null;
		}

		private UniTask ExecuteTriggerTurnGuildBoss()
		{
			throw null;
		}

		private bool <WaitDeliveryEffectInProgress>b__174_0()
		{
			throw null;
		}

		private bool <StartMove>b__183_0()
		{
			throw null;
		}

		private bool <CheckSkipTurn>b__204_1(IBattleCard c)
		{
			throw null;
		}

		private bool <CheckSkipTurn>b__204_2(IBattleCard c)
		{
			throw null;
		}
	}
	public class BattleLogicsAds
	{
		[StructLayout((LayoutKind)3)]
		private struct <AdResurrect>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogicsAds <>4__this;

			public RectTransform rectTransform;

			public IBattleCard card;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateAdResurrectCard>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ConfigEnums.BattleTeamType battleTeamType;

			public BattleLogicsAds <>4__this;

			private float <delay>5__2;

			private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly BattleLogics _controller;

		private int _turnNumberAdWasShown;

		private bool _isAdCardVidible;

		private IFeatureAdRewards FeatureAdRewards
		{
			get
			{
				throw null;
			}
		}

		private IFeatureApplication FeatureApplication
		{
			get
			{
				throw null;
			}
		}

		private IBattleLogicsFields Fields
		{
			get
			{
				throw null;
			}
		}

		public BattleLogicsAds(BattleLogics controller)
		{
			throw null;
		}

		public UniTask AdResurrect(IBattleCard card, RectTransform rectTransform)
		{
			throw null;
		}

		public UniTask UpdateAdResurrectCard(ConfigEnums.BattleTeamType battleTeamType)
		{
			throw null;
		}

		public void HideAdResurrectCard()
		{
			throw null;
		}

		private bool TryPlaceAdResurrectCard(float delay)
		{
			throw null;
		}

		private BigNumber GetCardPower(IEnumerable<IBattleCard> cards)
		{
			throw null;
		}
	}
	public class BattleLogicsAI : IBattleLogicsAI
	{
		private readonly BattleLogics _controller;

		private List<BattleMoveResult> _moveResults;

		private List<IBattleCard> _attackCards;

		private List<IBattleCard> _targetCards;

		public IDataAI ConfigBot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IDataAI ConfigPlayer
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IBattleMoveResult BestMove
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleMoveResult> AllMoves
		{
			get
			{
				throw null;
			}
		}

		public BattleLogicsAI(BattleLogics controller)
		{
			throw null;
		}

		public void CalculateMoves(ConfigEnums.BattleTeamType team, int turnNumber)
		{
			throw null;
		}

		private IBattleMoveResult ChoiceMove(IDataAI config, int turnNumber)
		{
			throw null;
		}

		private void UpdateCards(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private void UpdateVariation(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private void GenerateBaseMoveResult(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private BigNumber GetCardsBalance(IEnumerable<IBattleCard> cards, BigNumber minHp)
		{
			throw null;
		}

		private void CalculationVariation(BattleMoveResult result)
		{
			throw null;
		}

		private void CalculateTargetBalance(BattleMoveResult result)
		{
			throw null;
		}

		private void CalculateAttackBalance(BattleMoveResult result)
		{
			throw null;
		}

		private bool <ChoiceMove>b__20_2(BattleMoveResult item)
		{
			throw null;
		}

		private bool <ChoiceMove>b__20_3(BattleMoveResult item)
		{
			throw null;
		}

		private bool <GenerateBaseMoveResult>b__23_4(IBattleCard c)
		{
			throw null;
		}

		private bool <GenerateBaseMoveResult>b__23_5(IBattleCard c)
		{
			throw null;
		}
	}
	[Serializable]
	public class BattleMoveResult : IBattleMoveResult
	{
		private BigNumber _attackBalanceStart;

		private BigNumber _targetBalanceStart;

		private float _targetAggressiveness;

		public BigNumber Result
		{
			get
			{
				throw null;
			}
		}

		public BigNumber AttackBalanceDiff
		{
			get
			{
				throw null;
			}
		}

		public BigNumber TargetBalanceDiff
		{
			get
			{
				throw null;
			}
		}

		public BigNumber AttackBalanceResult
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public BigNumber TargetBalanceResult
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IBattleCard AttackCard
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IBattleCard TargetCard
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BattleMoveResult(IBattleCard attackCard, IBattleCard targetCard)
		{
			throw null;
		}

		public BattleMoveResult(BigNumber attackBalanceStart, BigNumber targetBalanceStart, IBattleCard attackCard, IBattleCard targetCard, float targetAggressiveness)
		{
			throw null;
		}
	}
	public class BattleLogicsAutoplay : IBattleLogicsAutoplay
	{
		[StructLayout((LayoutKind)3)]
		private struct <StartAutoplay>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogicsAutoplay <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private Action m_OnBattleSpeedChanged;

		private const int MAX_BATTLE_SPEED = 3;

		private readonly BattleLogics _controller;

		private bool _useX2SpeedByDefault;

		private int _defaultAutoPlayStartSpeed;

		private CancellationTokenSource _battleCancelationToken;

		private readonly IFeatureAutoGrinding _featureAutoGrinding;

		private readonly IFeatureSettings _featureSettings;

		private int _currentBattleSpeed;

		private UniTask _autoPlayTask;

		private bool _isCheatSpeedEnabled;

		public bool AutoPlayEnable
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action OnBattleSpeedChanged
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public BattleLogicsAutoplay(BattleLogics controller)
		{
			throw null;
		}

		public void Setup()
		{
			throw null;
		}

		public void RestorePlayerSettings()
		{
			throw null;
		}

		private UniTask StartAutoplay()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public void StopAutoplay()
		{
			throw null;
		}

		public void CancelAutoplay()
		{
			throw null;
		}

		public void BlockAutoplay()
		{
			throw null;
		}

		public void SetStateAutoplayButton(bool state, bool animation = true, bool sendAnalytics = true)
		{
			throw null;
		}

		private void SetStateSpeedButton(int battleSpeed, bool sendAnalytics = true)
		{
			throw null;
		}

		private int GetDisplayableSpeed(int battleSpeed)
		{
			throw null;
		}

		public int GetDisplayableSpeed()
		{
			throw null;
		}

		public int GetBattleSpeed()
		{
			throw null;
		}

		public void OnAutoplayButtonClick()
		{
			throw null;
		}

		public void OnXSpeedButtonClick()
		{
			throw null;
		}

		private bool <StartAutoplay>b__20_0()
		{
			throw null;
		}

		private bool <StartAutoplay>b__20_1()
		{
			throw null;
		}

		private bool <StartAutoplay>b__20_2()
		{
			throw null;
		}
	}
	public class BattleLogicsDelivery : IBattleLogicsDelivery
	{
		private sealed class <>c__DisplayClass15_0
		{
			public BattleLogicsDelivery <>4__this;

			public IBattleCard attackCard;

			public bool animationComplete;

			public IBattleCard targetCard;

			public List<IBattleCardEffect> effect1;

			public bool isNeedRetaliate;

			public List<IBattleCardEffect> effect2;

			public List<IBattleCardEffect> effects;

			public <>c__DisplayClass15_0()
			{
				throw null;
			}

			internal bool <StartMove>b__4()
			{
				throw null;
			}

			internal bool <StartMove>b__5()
			{
				throw null;
			}

			internal BigNumber <StartMove>b__0(BigNumber x, IBattleCard card)
			{
				throw null;
			}

			internal void <StartMove>b__6()
			{
				throw null;
			}

			internal void <StartMove>b__2()
			{
				throw null;
			}

			internal void <StartMove>g__Action1|3()
			{
				throw null;
			}

			internal bool <StartMove>b__7()
			{
				throw null;
			}

			internal bool <StartMove>b__8()
			{
				throw null;
			}

			internal bool <StartMove>b__9()
			{
				throw null;
			}

			internal bool <StartMove>b__10()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DeliveryEffectStart>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public List<IBattleCardEffect> effects;

			public BattleLogicsDelivery <>4__this;

			private List<string> <deliveryKeys>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <StartMove>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogicsDelivery <>4__this;

			public IBattleCard attackCard;

			public IBattleCard targetCard;

			private <>c__DisplayClass15_0 <>8__1;

			private string <deliveryKey>5__2;

			private List<IBattleCard> <targetCards>5__3;

			private BigNumber <damageToTargets>5__4;

			private BigNumber <damageToAttacker>5__5;

			private UniTask<bool>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly BattleLogics _controller;

		private bool _deliveryEffectInProgress;

		private int _deliveryEffectProcessingCount;

		private readonly List<List<IBattleCardEffect>> _cardEffectsOrder;

		public bool IsDeliveryEffectInProgress
		{
			get
			{
				throw null;
			}
		}

		public BattleLogicsDelivery(BattleLogics controller)
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public UniTask DeliveryEffectStart(List<IBattleCardEffect> effects)
		{
			throw null;
		}

		public void DeliveryChainDamageEffect(List<IBattleCardEffect> effects, IBattleCard fxStartPosCard = null)
		{
			throw null;
		}

		private void DeliveryEffectProcessing(List<IBattleCardEffect> cardEffects, bool needDelivery, IBattleCard fxStartPosCard = null, bool isRetaliate = false)
		{
			throw null;
		}

		private void DeliveryEffectFinish(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, Action afterDelivery, bool needDelivery, IBattleCard fxStartPosCard = null, bool isRetaliate = false)
		{
			throw null;
		}

		public void AddEffect(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, bool isRetaliate = false)
		{
			throw null;
		}

		private void DeliveryEffectFinish(IBattleCardEffect effect)
		{
			throw null;
		}

		private void EffectFinish(IBattleCardEffect effect)
		{
			throw null;
		}

		public UniTask<bool> StartMove(IBattleCard attackCard, IBattleCard targetCard)
		{
			throw null;
		}

		private bool IsRemoveEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		private IBattleCardEffect GetTrampleEffect(IBattleCard attackCard, IBattleCard targetCard, IReadOnlyList<IBattleCard> targetCards)
		{
			throw null;
		}

		private List<IBattleCardEffect> CombineEffects(ref List<IBattleCardEffect> effects)
		{
			throw null;
		}

		private int RemoveBadStatusEffect(ref List<IBattleCardEffect> effects)
		{
			throw null;
		}

		private static void GetEffectByType(IEnumerable<IBattleCardEffect> effects, out ConfigEnums.ParticleArrowType arrow, out ConfigEnums.CardParticleEffectsType particle, bool isAttack)
		{
			throw null;
		}

		private static void GetEffectByType(IBattleCardEffect effect, ref ConfigEnums.ParticleArrowType arrow, ref ConfigEnums.CardParticleEffectsType particle, bool isAttack)
		{
			throw null;
		}

		private bool <DeliveryEffectStart>b__8_0()
		{
			throw null;
		}

		private bool <DeliveryEffectStart>b__8_1()
		{
			throw null;
		}

		private bool <DeliveryEffectStart>b__8_2()
		{
			throw null;
		}
	}
	public class BattleLogicsFields : IBattleLogicsFields
	{
		private sealed class <>c__DisplayClass93_0
		{
			public BattleCard card;

			public BattleLogicsFields <>4__this;

			public <>c__DisplayClass93_0()
			{
				throw null;
			}

			internal void <SummoningGuildBoss>g__FxCallback|0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCardGuildBoss>d__182 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogicsFields <>4__this;

			public IBattleCard battleCard;

			public bool isForceOnDeskState;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCards>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<int> <>t__builder;

			public ConfigEnums.BattleTeamType team;

			public BattleLogicsFields <>4__this;

			public int amount;

			private UniTask<int>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GiveCards>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<int> <>t__builder;

			public BattleLogicsFields <>4__this;

			public ConfigEnums.BattleTeamType team;

			public List<BattleCard> cardsInDeck;

			public int amount;

			public List<BattleCard> cardsOnDesk;

			private int <count>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Summoning>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public IBattleCardEffect effect;

			public BattleLogicsFields <>4__this;

			public ConfigEnums.BattleTeamType teamType;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SummoningGuildBoss>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogicsFields <>4__this;

			public int summonCount;

			public IDeckCard cardData;

			public BigNumber cardPower;

			public IBattleCardEffect effect;

			public RectTransform positionStart;

			private <>c__DisplayClass93_0 <>8__1;

			private IEnumerator<BattleCard> <>7__wrap1;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly BattleLogics _controller;

		private readonly Dictionary<int, List<int>> _defaultNeighborsMapping;

		private IFeatureGuildWar _featureGuildWar;

		private IReadOnlyList<IDeckCard> EnemiesCardsPositions;

		private IReadOnlyList<IDeckCard> AlliesCardsPositions;

		private BattleCard _enemyAltar;

		private BattleCard _allyAltar;

		private ObscuredInt _enemyAltarStartFullHp;

		private ObscuredInt _enemyAltarStartHp;

		private ObscuredInt _enemyAltarHp;

		private ObscuredInt _allyAltarHp;

		private ObscuredInt _allyAltarStartHp;

		private ObscuredInt _allyAltarResultHp;

		private IFeatureGuildBoss _featureGuildBoss;

		private IFeatureCardInfo _featureCardInfo;

		private ObscuredLong _guildBossDamage;

		private ObscuredLong _guildBossStartDamage;

		private ObscuredBool _isDefeated;

		private BattleCard _guildBossCard;

		private readonly List<BattleCardArray> _cardsOrder;

		private readonly Dictionary<int, List<int>> _guildBossNeighborsMapping;

		private List<BattleCardArray2D> EnemiesCardsByPosition
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		private List<BattleCardArray2D> AlliesCardsByPosition
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		private List<BattleCard> EnemiesCards
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> AlliesCards
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> EnemiesCardsInDeck
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> AlliesCardsInDeck
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> EnemiesCardsOnDesk
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> AlliesCardsOnDesk
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> EnemiesCardsOnCache
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> AlliesCardsOnCache
		{
			get
			{
				throw null;
			}
		}

		private Dictionary<string, BattleCard> EnemiesCardsStarted
		{
			get
			{
				throw null;
			}
		}

		private Dictionary<string, BattleCard> AlliesCardsStarted
		{
			get
			{
				throw null;
			}
		}

		private List<BattleCard> SpecialCards
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCard> GetAlliesCards
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCard> GetEnemiesCards
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard EnemyAltar
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard AllyAltar
		{
			get
			{
				throw null;
			}
		}

		public int EnemyAltarStartFullHp
		{
			get
			{
				throw null;
			}
		}

		public int EnemyAltarStartHp
		{
			get
			{
				throw null;
			}
		}

		public int EnemyAltarHP
		{
			get
			{
				throw null;
			}
		}

		public int AllyAltarHP
		{
			get
			{
				throw null;
			}
		}

		public int AllyAltarStartHP
		{
			get
			{
				throw null;
			}
		}

		public int AllyAltarResultHP
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildBoss GuildBoss
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IConfigGuildBossDifficulty GuildBossDifficulty
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IBattleCard GuildBossCard
		{
			get
			{
				throw null;
			}
		}

		public long GuildBossDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public long GuildBossStartDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsDefeated
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BattleLogicsFields(BattleLogics controller)
		{
			throw null;
		}

		public void Setup()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public int GetCardsInDeckCount(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public int GetNotReadyCardsCount()
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetAllCardsOnDesk()
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetCardsOnDesk(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetCardsInDeck(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetRemainingCard(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetKilledCards(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetCardsOnCache(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public IReadOnlyDictionary<string, IBattleCard> GetCardsStarted(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private IReadOnlyList<IBattleCard> GetCardNeighbors(IBattleCard battleCard, bool isSelfInclusive = true)
		{
			throw null;
		}

		private List<IBattleCard> GetMirrorCards(List<IBattleCard> cards)
		{
			throw null;
		}

		public int GetMaxPossibleAttackedCards(IBattleCard attackCard)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetCardsByAttackPattern(IBattleCard attackCard, IBattleCard targetCard)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetCardsByAttackPattern(ConfigEnums.AttackPattern attackPattern, IBattleCard targetCard, int targetsCount)
		{
			throw null;
		}

		private IReadOnlyList<IBattleCard> FindCardsByAttackPattern(ConfigEnums.AttackPattern attackPattern, IBattleCard card, int targetsCount)
		{
			throw null;
		}

		private List<int> GetPositionOnDesk(List<BattleCardArray2D> cardsByPosition, IBattleCard card)
		{
			throw null;
		}

		public ConfigEnums.BattleTeamType SwapTeam(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public List<IBattleCard> GetTargets(IBattleCardAbilityBase ability, List<IBattleCard> targetsCard, bool isTrigger)
		{
			throw null;
		}

		private void CheckTargetType(IBattleCardAbilityBase ability, List<IBattleCard> cards, List<IBattleCard> targetsCard)
		{
			throw null;
		}

		private void CheckTargetFilterType(IBattleCardAbilityBase ability, ref List<IBattleCard> cards, List<IBattleCard> targetsCard)
		{
			throw null;
		}

		private void CheckTargetTags(IBattleCardAbilityBase ability, List<IBattleCard> cards)
		{
			throw null;
		}

		private void CheckTargetPriorityMode(IBattleCardAbilityBase ability, List<IBattleCard> cards)
		{
			throw null;
		}

		private void ValidateCards(IBattleCardAbilityBase ability, List<IBattleCard> cards)
		{
			throw null;
		}

		private void RemoveAltars(List<IBattleCard> cards, IBattleCardAbilityBase ability)
		{
			throw null;
		}

		private void RemoveCardsByPriority(List<IBattleCard> cards, int abilityTargetCount, Func<IBattleCard, object> groupSelector, bool ascending)
		{
			throw null;
		}

		public void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private void AddCardsAllies(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		private void AddCardsEnemies(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		private List<BattleCard> CreateCards(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GenerateSpecialCards(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		public void DestroySpecialCard(IBattleCard card)
		{
			throw null;
		}

		private void CageModification(bool modification, IBattleCard card)
		{
			throw null;
		}

		public void GiveLeaderCard(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private void GiveLeaderCard(List<BattleCard> cardsInDeck, List<BattleCard> cardsOnDesk, ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public UniTask<int> GiveCards(ConfigEnums.BattleTeamType team, int amount = -1)
		{
			throw null;
		}

		public void HideAdResurrectCard()
		{
			throw null;
		}

		public bool TryPlaceAdResurrectCard(float delay)
		{
			throw null;
		}

		public void CardResurrect(IBattleCard battleCard)
		{
			throw null;
		}

		private UniTask<int> GiveCards(List<BattleCard> cardsInDeck, List<BattleCard> cardsOnDesk, ConfigEnums.BattleTeamType team, int amount = -1)
		{
			throw null;
		}

		public void ChangeControl(IBattleCard source, Vector3 sourcePosition, IBattleCard target, Vector3 targetPosition)
		{
			throw null;
		}

		public void ChangeControl(IBattleCard battleCard, Vector3 startPosition)
		{
			throw null;
		}

		private void ChangeTeam(IBattleCard baseCard, Vector3 startPosition, ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public UniTask Summoning(IBattleCardEffect effect, ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		private UniTask SummoningGuildBoss(int summonCount, IDeckCard cardData, BigNumber cardPower, RectTransform positionStart, IBattleCardEffect effect)
		{
			throw null;
		}

		private void Summoning(int summonCount, IDeckCard cardData, BigNumber cardPower, RectTransform positionStart, IBattleCardEffect effect)
		{
			throw null;
		}

		private IReadOnlyList<BattleCard> CreateSummonCards(int summonCount, IDeckCard cardData, BigNumber cardPower, IBattleCardEffect effect)
		{
			throw null;
		}

		private IDeckCard CreateSummonDeckCard(IDeckCard statsCard, IDeckCard skillsCard, ConfigEnums.BattleTeamType teamType, string cardName, string skinId)
		{
			throw null;
		}

		private IDeckCard CreateSummonDeckCardWithoutSkills(IDeckCard statsCard, ConfigEnums.BattleTeamType teamType, string cardName, string skinId)
		{
			throw null;
		}

		private bool TakeFreePosition(ConfigEnums.BattleTeamType team, BattleCard card, bool toLeaderSlot = false)
		{
			throw null;
		}

		private bool TakeFreePosition(List<BattleCardArray2D> cardsByPosition, BattleCard card, bool toLeaderSlot, bool isDefault = true)
		{
			throw null;
		}

		public void ClearPosition(IBattleCard card)
		{
			throw null;
		}

		private void ClearPosition(List<BattleCardArray2D> cardsByPosition, List<BattleCard> onDesk, List<BattleCard> onCache, IBattleCard card)
		{
			throw null;
		}

		public void ClearDeck(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		public int GetFreePositionCount(ConfigEnums.BattleTeamType team)
		{
			throw null;
		}

		private int FindFreePositionCount(List<BattleCardArray2D> cardsByPosition)
		{
			throw null;
		}

		private List<BattleCardArray2D> GenerateArray(IReadOnlyList<IRectTransformArray> rectTransformArrays)
		{
			throw null;
		}

		private void SetupGods()
		{
			throw null;
		}

		private void ResetGods()
		{
			throw null;
		}

		public void SetupGodsAfterVersus()
		{
			throw null;
		}

		public int GetAltarTakenDamage(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public int GetGodsAbilityStep(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public void ValidateGodsAbilityStepAlly()
		{
			throw null;
		}

		public void ResetGodsAbilityStep(ConfigEnums.BattleTeamType teamType, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public int GetGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public void ChangeGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType, int amount)
		{
			throw null;
		}

		public bool IsGodsAbilityAvailable(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		public void TryAddGodsDamage(IBattleCard card, BigNumber damage, bool isRetaliate = false)
		{
			throw null;
		}

		public void HealAltar(ConfigEnums.BattleTeamType teamType, int heal)
		{
			throw null;
		}

		public void AllyAltarHPNull()
		{
			throw null;
		}

		private int ModifyAltarDamage(IBattleCard card, int damage)
		{
			throw null;
		}

		private IBattleCard GetAltar(ConfigEnums.BattleTeamType teamType)
		{
			throw null;
		}

		private bool GodsTakeFreePosition(ConfigEnums.BattleTeamType team, BattleCard card)
		{
			throw null;
		}

		private bool GodsTakeFreePosition(List<BattleCardArray2D> cardsByPosition, IReadOnlyList<IDeckCard> cardsPositions, BattleCard card)
		{
			throw null;
		}

		private void GodsTakeAltarPosition(List<BattleCardArray2D> cardsByPosition, BattleCard card)
		{
			throw null;
		}

		private void GodsAddCardsAllies(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		private void GodsAddCardsEnemies(IReadOnlyList<IDeckCard> cards)
		{
			throw null;
		}

		private void SetupGuildBoss()
		{
			throw null;
		}

		private void ResetGuildBoss()
		{
			throw null;
		}

		public UniTask<bool> GiveCardGuildBoss(IBattleCard battleCard, bool isForceOnDeskState = false)
		{
			throw null;
		}

		private bool TakeFreePositionGuildBoss(BattleCard card)
		{
			throw null;
		}

		public bool TryAddGuildBossDamage(IBattleCard card, BigNumber damage)
		{
			throw null;
		}

		public int GetGuildBossAbilityStep()
		{
			throw null;
		}

		public int GetGuildBossAbilityCooldown()
		{
			throw null;
		}

		public bool IsCardSquare(IBattleCard card)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCard> GetGuildBossCards()
		{
			throw null;
		}

		private IBattleCard GetRandomGuildBossCard()
		{
			throw null;
		}
	}
	public class BattleCardArray2D
	{
		public List<BattleCardArray> BattleCards
		{
			get
			{
				throw null;
			}
		}

		public BattleCardArray2D()
		{
			throw null;
		}

		public BattleCardArray2D(int count)
		{
			throw null;
		}
	}
	public class BattleCardArray
	{
		public BattleCard Card
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool LeaderSlot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		private RectTransform RectTransform
		{
			get
			{
				throw null;
			}
		}

		public BattleCardArray(RectTransform rectTransform)
		{
			throw null;
		}

		public void SetCard(int slot, BattleCard card, bool isDefault = true)
		{
			throw null;
		}

		public void ClearCard()
		{
			throw null;
		}
	}
	public class BattleLogicsTrigger : IBattleLogicsTrigger
	{
		[StructLayout((LayoutKind)3)]
		private struct <ExecuteTriggerOnCardParry>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleLogicsTrigger <>4__this;

			public IBattleCard targetCard;

			public IBattleCardEffect effect;

			public BigNumber triggerValue;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly BattleLogics _controller;

		private BigNumber _chainDamagePower;

		private IBattleCard _chainDamageAttackCard;

		private ConfigEnums.BattleTeamType? _chainDamageTargetTeamType;

		public BattleLogicsTrigger(BattleLogics controller)
		{
			throw null;
		}

		public void ExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public void ExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public List<IBattleCardEffect> PreExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public List<IBattleCardEffect> PreExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		private IReadOnlyList<IBattleCardEffect> GenerateEffects(IReadOnlyList<IBattleCardAbilityBase> abilities, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		private void TryForceApplyDistributeAbility(ConfigEnums.AbilityTriggerType triggerType, ref List<IBattleCardEffect> effects)
		{
			throw null;
		}

		private void TryExecuteImmediatelyAbilities(IReadOnlyList<IBattleCardAbilityBase> abilities, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		private void TryExecuteImmediatelyEffects(ref List<IBattleCardEffect> effects)
		{
			throw null;
		}

		private void CheckAbilityUsage(IBattleCardAbilityBase ability, bool wasUsed)
		{
			throw null;
		}

		public void ExecuteTriggerOnStatic(IBattleCard targetCard = null)
		{
			throw null;
		}

		public void ExecuteTriggerOnSpawn(IBattleCard targetCard)
		{
			throw null;
		}

		public void ExecuteTriggerOnStartBattle()
		{
			throw null;
		}

		public void ExecuteTriggerOnCardDamage(IBattleCard targetCard, IBattleCardEffect effect, BigNumber overFlowValue)
		{
			throw null;
		}

		public UniTask ExecuteTriggerOnCardParry(IBattleCard targetCard, IBattleCardEffect effect, BigNumber triggerValue)
		{
			throw null;
		}

		public void ExecuteTriggerOnShieldBreak(IBattleCard targetCard, bool isPenetrated)
		{
			throw null;
		}

		public void ExecuteTriggerOnTransformation(IBattleCard targetCard)
		{
			throw null;
		}

		public void ExecuteTriggerOnPhaseIn(IBattleCard targetCard)
		{
			throw null;
		}

		public void ExecuteTriggerOnCardDeath(IBattleCard targetCard, IReadOnlyList<IBattleCardEffect> effects, bool exile, ref bool deadTriggerExecuted)
		{
			throw null;
		}

		public void ExecuteTriggerOnCreate(IBattleCard targetCard)
		{
			throw null;
		}

		public void ExecuteTriggerOnTrigger(IBattleCardEffect effect)
		{
			throw null;
		}

		public void ExecuteTriggerOnDistribute(IBattleCardAbilityBase ability)
		{
			throw null;
		}

		public void ExecuteTriggerOnReincarnate(IBattleCard targetCard)
		{
			throw null;
		}

		public void ExecuteUpdateCardsState(IBattleCard removeCard)
		{
			throw null;
		}

		public void ExecuteChainDamage(IBattleCard attackCard, IBattleCard targetCard, bool isFirst, IBattleCardEffect previousEffect)
		{
			throw null;
		}

		private bool <ExecuteTriggerOnCardParry>b__15_0()
		{
			throw null;
		}

		private bool <ExecuteTriggerOnCardParry>b__15_1()
		{
			throw null;
		}
	}
	public class BattleLogicsUtils : IBattleLogicsUtils
	{
		[StructLayout((LayoutKind)3)]
		private struct <FirstDelay>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogicsUtils <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SecondDelay>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public BattleLogicsUtils <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly BattleLogics _controller;

		private const string _SUMMONED_TAG = "Summoned";

		private const string _TRANSFORMED_TAG = "Transformed";

		private const string _HEALTHY_TAG = "Healthy";

		private const string _DAMAGED_TAG = "Damaged";

		private const string _SKIP_BOSS_SHIELD_CHECK_TAG = "SkipBossShieldCheck";

		private const string _SKIP_STEALTH_CHECK_TAG = "SkipStealthCheck";

		private const string _SUMMON_FOR_ALLY_TAG = "SummonForAlly";

		private const string _SUMMON_FOR_ENEMY_TAG = "SummonForEnemy";

		private const string _DYING_TAG = "Dying";

		private const string _IGNORE_BOSS_SHIELD = "IgnoreBossShield";

		private const string _PRESERVE_ON_REINCARNATE_TAG = "PreserveOnReincarnate";

		private const string _REINCARNATING_TAG = "Reincarnating";

		private const string GUILD_BOSS_ENRAGE__EFFECT_TAG = "GuildBossEnrageEffect";

		private const int _MIN_CRITICAL_DAMAGE_PERCENT = 150;

		public string SummonedTag
		{
			get
			{
				throw null;
			}
		}

		public string TransformedTag
		{
			get
			{
				throw null;
			}
		}

		public string HealthyTag
		{
			get
			{
				throw null;
			}
		}

		public string DamagedTag
		{
			get
			{
				throw null;
			}
		}

		public string SkipBossShieldCheckTag
		{
			get
			{
				throw null;
			}
		}

		public string SkipStealthCheckTag
		{
			get
			{
				throw null;
			}
		}

		public string SummonForAllyTag
		{
			get
			{
				throw null;
			}
		}

		public string SummonForEnemyTag
		{
			get
			{
				throw null;
			}
		}

		public string DyingTag
		{
			get
			{
				throw null;
			}
		}

		public string IgnoreBossShieldTag
		{
			get
			{
				throw null;
			}
		}

		public string PreserveOnReincarnateTag
		{
			get
			{
				throw null;
			}
		}

		public string ReincarnatingTag
		{
			get
			{
				throw null;
			}
		}

		public string GuildBossEnrageEffectTag
		{
			get
			{
				throw null;
			}
		}

		public int MinCriticalDamagePercent
		{
			get
			{
				throw null;
			}
		}

		public BattleLogicsUtils(BattleLogics controller)
		{
			throw null;
		}

		public UniTask<bool> FirstDelay()
		{
			throw null;
		}

		public UniTask<bool> SecondDelay()
		{
			throw null;
		}

		public bool IsNeedRetaliate(IBattleCard attackCard, IBattleCard targetCard)
		{
			throw null;
		}

		public bool IsNeedCombineEffect(ConfigEnums.AbilityType type)
		{
			throw null;
		}

		public bool IsNeedDeliveryEffect(ConfigEnums.AbilityType type)
		{
			throw null;
		}

		public (ConfigEnums.AttackPattern, int) GetAttackPatternAndTargetCount(IBattleCard attackCard)
		{
			throw null;
		}

		public bool IsMatchesTag(List<string> where, string targetTag)
		{
			throw null;
		}

		public bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags)
		{
			throw null;
		}
	}
	public class BattleCard : IBattleCard
	{
		private int _battleCardID;

		public IDeckCard DeckCard
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IBattleCardState State
		{
			get
			{
				throw null;
			}
		}

		public IConfigCard Config
		{
			get
			{
				throw null;
			}
		}

		public string BattleCardIDStr
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int BattleCardID
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int SlotID
		{
			get
			{
				throw null;
			}
			internal set
			{
				throw null;
			}
		}

		public IBattleLogics BattleLogics
		{
			get
			{
				throw null;
			}
		}

		public BattleCard(IDeckCard deckCard, IBattleLogics battleLogics)
		{
			throw null;
		}

		public void CardTransformation(IBattleCardEffect effect, IConfigAbilityTransformation transformationConfig)
		{
			throw null;
		}

		public bool IsMatchesTag(string targetTag)
		{
			throw null;
		}

		public bool IsMatchesTags(IReadOnlyList<IAbilitiesTargetTags> targetTags)
		{
			throw null;
		}

		public bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags)
		{
			throw null;
		}

		public void CreateController(RectTransform rectTransform, bool isDefault = true)
		{
			throw null;
		}

		public void DestroyController()
		{
			throw null;
		}

		private List<string> GetEffects()
		{
			throw null;
		}

		private IDeckCard CreateTransformationDeckCard(IDeckCard statsDeckCard, IDeckCard skillsDeckCard, string cardName, string skinId)
		{
			throw null;
		}

		public string GetEffectName()
		{
			throw null;
		}
	}
	public class BattleCardAbilityBase : IBattleCardAbilityBase
	{
		private int _allyLimitPerTurn;

		private int _enemyLimitPerTurn;

		private int _allyLimitTriggersPerTurn;

		private int _enemyLimitTriggersPerTurn;

		public IBattleCard Owner
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard Source
		{
			get
			{
				throw null;
			}
		}

		public IConfigAbilityBase Config
		{
			get
			{
				throw null;
			}
		}

		public List<string> Tags
		{
			get
			{
				throw null;
			}
		}

		public int Turns
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private int Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		private int TargetLimit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Guid Guid
		{
			get
			{
				throw null;
			}
		}

		public virtual ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public virtual IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType
		{
			get
			{
				throw null;
			}
		}

		public BattleCardAbilityBase(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
		{
			throw null;
		}

		protected bool CheckUse(ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public virtual IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards)
		{
			throw null;
		}

		public virtual bool CheckLimit()
		{
			throw null;
		}

		public int GetCurrentLimit()
		{
			throw null;
		}

		public void NextTurn()
		{
			throw null;
		}

		public void Usage()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		public virtual void TargetUsageError()
		{
			throw null;
		}

		public void ValidateTurns()
		{
			throw null;
		}

		public void ResetTurns()
		{
			throw null;
		}

		public void ChangeTurns(int amount)
		{
			throw null;
		}

		public bool CheckChanceOnTrigger()
		{
			throw null;
		}

		private bool IsPhaseOut()
		{
			throw null;
		}

		private int GetLimitTriggersPerTurn()
		{
			throw null;
		}

		private int GetLimitPerTurn()
		{
			throw null;
		}

		protected void IncreaseLimits()
		{
			throw null;
		}

		protected bool CheckTriggerChance()
		{
			throw null;
		}
	}
	public class BattleCardAbilityNone : BattleCardAbilityBase
	{
		public BattleCardAbilityNone(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
		{
			throw null;
		}
	}
	public class BattleCardAbilityResurrection : BattleCardAbilityBase
	{
		public BattleCardAbilityResurrection(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
		{
			throw null;
		}

		public override IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards)
		{
			throw null;
		}

		private bool <GenerateEffect>b__1_0(IBattleCardEffect effect)
		{
			throw null;
		}
	}
	public class BattleCardAbilityTransformation : BattleCardAbilityBase
	{
		public BattleCardAbilityTransformation(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
		{
			throw null;
		}

		public override IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards)
		{
			throw null;
		}

		private bool TransformationAvailable(IBattleCard targetCard)
		{
			throw null;
		}

		private bool CheckTransformation(IBattleCard card, IBattleCard targetCard)
		{
			throw null;
		}

		private bool CheckTransformation(IBattleCard card, IConfigCard targetCard)
		{
			throw null;
		}

		private bool IsMatchesTag(IReadOnlyList<string> where, string targetTag)
		{
			throw null;
		}

		private bool TransformationAvailable(IBattleCard card, IBattleCard targetCard, string tag)
		{
			throw null;
		}

		private bool TransformationAvailable(IBattleCard card, IConfigCard targetCard, string tag)
		{
			throw null;
		}
	}
	public sealed class BattleCardDamageInfo : IBattleCardDamageInfo
	{
		public BigNumber Value
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsEvasion
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsBlock
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsParry
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsCritical
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsTankArmor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public BattleCardDamageInfo()
		{
			throw null;
		}
	}
	public class BattleCardEffect : IBattleCardEffect, IBattleDataCardEffect
	{
		private BigNumber _value;

		private BigNumber _effectCapValue;

		public ConfigEnums.AbilityType Type
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityPhaseOutType PhaseOutType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityType SuppressType
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityDurationType DurationType
		{
			get
			{
				throw null;
			}
		}

		public Guid Guid
		{
			get
			{
				throw null;
			}
		}

		public string TargetCardId
		{
			get
			{
				throw null;
			}
		}

		public bool IsTargetCardEnemy
		{
			get
			{
				throw null;
			}
		}

		public string SourceCardId
		{
			get
			{
				throw null;
			}
		}

		public List<string> Tags
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard Owner
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard Target
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard Source
		{
			get
			{
				throw null;
			}
		}

		public IDeckCard SourceOrigin
		{
			get
			{
				throw null;
			}
		}

		public IDeckCard TargetOrigin
		{
			get
			{
				throw null;
			}
		}

		public IBattleCardAbilityBase Ability
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityTriggerType TriggerType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCard> TriggerCards
		{
			get
			{
				throw null;
			}
		}

		public bool IsPause
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Turn
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Duration
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool RemoveOnDeath
		{
			get
			{
				throw null;
			}
		}

		public int Parameter
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public BigNumber Value
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool StaticValue
		{
			get
			{
				throw null;
			}
		}

		public void RemoveValue()
		{
			throw null;
		}

		public void UpdateEffectCapValue(BigNumber effectCapValue, BigNumber newEffectValue)
		{
			throw null;
		}

		public void ForceUpdateDuration(int duration)
		{
			throw null;
		}

		public void UpdateValue()
		{
			throw null;
		}

		public void ForceUpdateValue(BigNumber value)
		{
			throw null;
		}

		public void PauseEffect(bool isPause)
		{
			throw null;
		}

		public void TurnCompleted()
		{
			throw null;
		}

		public bool EffectIsEnded()
		{
			throw null;
		}

		public bool IsShockableEffect()
		{
			throw null;
		}

		public void SetSuppressType(ConfigEnums.AbilityType suppressType)
		{
			throw null;
		}

		private void CalculateValue()
		{
			throw null;
		}

		private void ModifyValue()
		{
			throw null;
		}

		private void ModifyDuration()
		{
			throw null;
		}

		private IBattleCardState GetTriggerCardState()
		{
			throw null;
		}

		private void RoundValue(BigNumber strength)
		{
			throw null;
		}

		public BattleCardEffect(ConfigEnums.AbilityType type, IBattleCardEffect effect, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public BattleCardEffect(ConfigEnums.AbilityType type, IBattleCard owner, IBattleCard source, IBattleCard target, BigNumber effectValue, ConfigEnums.AbilityTriggerType triggerType)
		{
			throw null;
		}

		public BattleCardEffect(List<string> tags, IBattleCard owner, IBattleCard source, IBattleCard target, IBattleCardAbilityBase ability, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards, int overrideDuration = -1)
		{
			throw null;
		}
	}
	public class BattleCardState : IBattleCardState
	{
		private sealed class <>c__DisplayClass246_0
		{
			public BattleCardState <>4__this;

			public IConfigAbilityTransformation transformationConfig;

			public List<IBattleCardEffect> inheritEffect;

			public List<IBattleCardEffect> damageEffects;

			public <>c__DisplayClass246_0()
			{
				throw null;
			}

			internal bool <TransformationAsync>b__5()
			{
				throw null;
			}

			internal bool <TransformationAsync>b__6()
			{
				throw null;
			}

			internal void <TransformationAsync>g__Action|4()
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass247_0
		{
			[StructLayout((LayoutKind)3)]
			private struct <<SummoningAsync>g__FxCallback|0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncVoidMethodBuilder <>t__builder;

				public <>c__DisplayClass247_0 <>4__this;

				private UniTask.Awaiter <>u__1;

				private void MoveNext()
				{
					throw null;
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				private void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					throw null;
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public BattleCardState <>4__this;

			public IBattleCardEffect effect;

			public ConfigEnums.BattleTeamType teamType;

			public <>c__DisplayClass247_0()
			{
				throw null;
			}

			internal bool <SummoningAsync>b__1()
			{
				throw null;
			}

			internal void <SummoningAsync>g__FxCallback|0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ChangeControlAsync>d__249 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			public IBattleCardEffect effect;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Dead>d__238 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			public bool delay;

			public bool exile;

			public bool shakeUI;

			public bool stealth;

			private UniTask.Awaiter <>u__1;

			private UniTask<bool>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Dying>d__237 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private sealed class <GetAllTags>d__143 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			public BattleCardState <>4__this;

			private IEnumerator<string> <>7__wrap1;

			private List<IBattleCardEffect>.Enumerator <>7__wrap2;

			private List<string>.Enumerator <>7__wrap3;

			string IEnumerator<string>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetAllTags>d__143(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			private void <>m__Finally2()
			{
				throw null;
			}

			private void <>m__Finally3()
			{
				throw null;
			}

			private void <>m__Finally4()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GodRestart>d__193 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			public bool delay;

			public bool exile;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SecondWind>d__236 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SummoningAsync>d__247 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			public IBattleCardEffect effect;

			private <>c__DisplayClass247_0 <>8__1;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TransformationAsync>d__246 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public BattleCardState <>4__this;

			private <>c__DisplayClass246_0 <>8__1;

			public IBattleCardEffect effect;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private BigNumber _strengthStart;

		private BigNumber _strengthMax;

		private BigNumber _strengthCurrent;

		private BigNumber _accuracyModifier;

		private BigNumber _spellBlockModifier;

		private BigNumber _criticalChanceModifier;

		private BigNumber _criticalDamageModifier;

		private BigNumber _antiCriticalChanceModifier;

		private BigNumber _antiCriticalDamageModifier;

		private BigNumber _evasionCycle;

		private readonly List<IConfigAbilityBase> _setsAbilities;

		private readonly List<BattleCardAbilityBase> _abilities;

		private readonly List<IBattleCardEffect> _effects;

		private readonly List<IBattleCardEffect> _cacheEffects;

		private readonly Dictionary<BattleCardAbilityBase, IBattleCardEffect> _distributed;

		private readonly HashSet<Guid> _statuses;

		private readonly HashSet<Guid> _cacheStatuses;

		private int _waitCounter;

		private bool _needUpdateTags;

		private readonly List<string> _cardTags;

		private bool _equalizerIsUpdate;

		private bool _deadTriggerExecuted;

		private BigNumber _equalizer;

		private BigNumber _buffValue;

		private bool _isPhaseOutEffect;

		private bool _isGodRestartProcess;

		private bool _isDying;

		private int _summonCount;

		private int _visualEffectCount;

		private bool _isSecondWindProcess;

		private bool _isSecondWindExecuted;

		private bool _isRogueMark;

		private readonly List<IBattleCardEffect> _transformativeEffects;

		private const string LightningEffectTag = "LightningEffect";

		private const string SuppressLightningEffectTag = "SuppressLightningEffect";

		private const string SporeEffectTag = "SporeEffect";

		private const string ShocableAbilityTag = "ShockableAbility";

		private const string ShockableEffectTag = "ShockableEffect";

		private bool _isUiResurrectBlocked;

		private int _resurrectCount;

		private int _resurrectTurn;

		private BigNumber _resurrectStrength;

		private bool _fxIsPlayed;

		private IBattleCard Card
		{
			get
			{
				throw null;
			}
		}

		public BigNumber DeckPower
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ConfigEnums.BattleCardStateType StateType
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ConfigEnums.AttackTypes AttackTypeModified
		{
			get
			{
				throw null;
			}
		}

		public BigNumber StrengthStart
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber StrengthMax
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber StrengthCurrent
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber ReceivedDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BigNumber CausedDamage
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private bool InAction
		{
			get
			{
				throw null;
			}
		}

		public bool IsReady
		{
			get
			{
				throw null;
			}
		}

		public bool IsDead
		{
			get
			{
				throw null;
			}
		}

		public bool IsCanAttack
		{
			get
			{
				throw null;
			}
		}

		public bool HasBossShield
		{
			get
			{
				throw null;
			}
		}

		public bool HasBossShieldEffect
		{
			get
			{
				throw null;
			}
		}

		public bool HasPhaseOut
		{
			get
			{
				throw null;
			}
		}

		public bool HasGodPhaseOut
		{
			get
			{
				throw null;
			}
		}

		public bool HasShield
		{
			get
			{
				throw null;
			}
		}

		public bool HasPiercing
		{
			get
			{
				throw null;
			}
		}

		public bool HasFocus
		{
			get
			{
				throw null;
			}
		}

		public bool HasTrample
		{
			get
			{
				throw null;
			}
		}

		public bool HasRogueDagger
		{
			get
			{
				throw null;
			}
		}

		public bool IsPriorityTarget
		{
			get
			{
				throw null;
			}
		}

		public bool HasStealth
		{
			get
			{
				throw null;
			}
		}

		public bool IsCanBeResurrected
		{
			get
			{
				throw null;
			}
		}

		public IConfigAbilityModifyAttackPattern ModifyAttackEffect
		{
			get
			{
				throw null;
			}
		}

		private float RangedMultiplier
		{
			get
			{
				throw null;
			}
		}

		private float DamageMultiplier
		{
			get
			{
				throw null;
			}
		}

		public BigNumber StrengthModified
		{
			get
			{
				throw null;
			}
		}

		public BigNumber TakenDamage
		{
			get
			{
				throw null;
			}
		}

		public BigNumber BuffPower
		{
			get
			{
				throw null;
			}
		}

		public bool IsEvasion
		{
			get
			{
				throw null;
			}
		}

		public BigNumber Evasion
		{
			get
			{
				throw null;
			}
		}

		public bool IsVisualEffectsInProgress
		{
			get
			{
				throw null;
			}
		}

		public bool IsSummonInProgress
		{
			get
			{
				throw null;
			}
		}

		public bool IsRogueMark
		{
			get
			{
				throw null;
			}
		}

		public IBattleCard LastAttackedCard
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IBattleCard LastAttackingCard
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IBattleCard LastAttackedTarget
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCardEffect> TransformativeEffects
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBattleCardEffect> SuppressedEffects
		{
			get
			{
				throw null;
			}
		}

		public int ResurrectTurnUi
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public BattleCardState(BattleCard card)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCardEffect> GetEffects()
		{
			throw null;
		}

		public IReadOnlyList<IBattleCardEffect> GetEffectByType(ConfigEnums.AbilityType type)
		{
			throw null;
		}

		private IReadOnlyList<IBattleCardEffect> GetBestEffectByType(ConfigEnums.AbilityType type)
		{
			throw null;
		}

		private IReadOnlyList<IBattleCardEffect> GetBestResurrectEffects()
		{
			throw null;
		}

		private bool ContainsEffect(IBattleCardEffect targetEffect)
		{
			throw null;
		}

		private ConfigEnums.BattleCardEffectBoostType ModifyValueCheck(IBattleCardAbilityBase ability)
		{
			throw null;
		}

		private ConfigEnums.BattleCardEffectBoostType ModifyDurationCheck(IBattleCardAbilityBase ability)
		{
			throw null;
		}

		public ConfigEnums.BattleCardEffectBoostType IsAbilityHaveModifier(IBattleCardAbilityBase ability)
		{
			throw null;
		}

		public IReadOnlyList<IBattleCardAbilityBase> GetAbilities()
		{
			throw null;
		}

		public IReadOnlyList<IBattleCardAbilityBase> GetAbilitiesByType(ConfigEnums.AbilityType type)
		{
			throw null;
		}

		private IReadOnlyList<IBattleCardAbilityBase> GetWorkingAbilities(List<BattleCardAbilityBase> abilities)
		{
			throw null;
		}

		private void DispelEffects(IBattleCardEffect dispelEffect)
		{
			throw null;
		}

		private void DispelEffects(List<IBattleCardEffect> effects, IBattleCardEffect dispelEffect, IConfigAbilityDispel config)
		{
			throw null;
		}

		private void AddEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		private void RemoveEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		private void RemoveEffect(List<IBattleCardEffect> effects, IBattleCardEffect effect)
		{
			throw null;
		}

		private void RemoveEffects()
		{
			throw null;
		}

		public void SetStateType(ConfigEnums.BattleCardStateType state, bool waitCounter = false, bool force = false)
		{
			throw null;
		}

		public void ForceWaitCounterApply(int count = 1)
		{
			throw null;
		}

		public bool IsActiveStealthFX()
		{
			throw null;
		}

		private bool IsRemoveOnDeath(IBattleCardEffect effect)
		{
			throw null;
		}

		private bool IsRemoveOnTransformation(IBattleCardEffect effect)
		{
			throw null;
		}

		private bool IsElementAbilityModifier(ConfigEnums.BattleCardEffectBoostType targetBoostType)
		{
			throw null;
		}

		private IEnumerable<IBattleCardAbilityBase> GetElementAbilities()
		{
			throw null;
		}

		public bool IsWorkingAbility(IBattleCardAbilityBase ability)
		{
			throw null;
		}

		public BigNumber MaxHeal(BigNumber value)
		{
			throw null;
		}

		public BigNumber MaxDamage(BigNumber value)
		{
			throw null;
		}

		public BigNumber GetBalance(BigNumber damage, BigNumber oppositeMinHp)
		{
			throw null;
		}

		private double CheckRogueDaggersBalance(IBattleCard target, double attackBalance)
		{
			throw null;
		}

		public void AddReceivedDamage(BigNumber damage)
		{
			throw null;
		}

		public void AddCausedDamage(BigNumber damage)
		{
			throw null;
		}

		private void PrepareEvasionAbility()
		{
			throw null;
		}

		public BigNumber GetStatsValue(ConfigEnums.AbilityStatsType statsType, bool startValue = false)
		{
			throw null;
		}

		public void SetupBalance(BigNumber balance)
		{
			throw null;
		}

		public void Setup(BigNumber powerStart, BigNumber powerMax)
		{
			throw null;
		}

		public void Setup(IBattleCardState state)
		{
			throw null;
		}

		public void Setup(IConfigCard config, BigNumber deckPower, BigNumber strengthStart, BigNumber causedDamage = default(BigNumber))
		{
			throw null;
		}

		private void AddAbility(IAbilitiesObjects abilities)
		{
			throw null;
		}

		public void AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source)
		{
			throw null;
		}

		public IBattleCardAbilityBase AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source, IBattleCardEffect effectDistribute)
		{
			throw null;
		}

		public void ClearAbility()
		{
			throw null;
		}

		private BattleCardAbilityBase GenerateAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source)
		{
			throw null;
		}

		private void ApplyModifier(IStageCardsConfig config)
		{
			throw null;
		}

		public List<string> GetTags()
		{
			throw null;
		}

		private IEnumerable<string> GetAllTags()
		{
			throw null;
		}

		public bool TryGetDistributedAbility(IBattleCardEffect effect, out IBattleCardAbilityBase ability)
		{
			throw null;
		}

		public void EffectTurnCompleted(ConfigEnums.AbilityDurationType durationType)
		{
			throw null;
		}

		public void EffectSuppressTurnCompleted(ConfigEnums.AbilityDurationType durationType)
		{
			throw null;
		}

		public void TurnCompleted()
		{
			throw null;
		}

		public void CheckResurrect()
		{
			throw null;
		}

		public void CheckPhaseOut(ConfigEnums.AbilityPhaseOutType phaseOutType)
		{
			throw null;
		}

		public void UpdateCardState(bool executeTrigger = false)
		{
			throw null;
		}

		private void UpdateStatusEffect()
		{
			throw null;
		}

		public void AddTransformativeEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		private UniTask GodRestart(bool delay, bool exile)
		{
			throw null;
		}

		private bool CheckIsDead()
		{
			throw null;
		}

		public IBattleCardDamageInfo AddEffects(List<IBattleCardEffect> effects)
		{
			throw null;
		}

		public void AddEffect(IBattleCardEffect effect, out bool isBlock)
		{
			throw null;
		}

		private bool SupportParryCheck(IBattleCardEffect damageEffect)
		{
			throw null;
		}

		private bool TankArmorCheck(IBattleCardEffect effect, bool isCritical)
		{
			throw null;
		}

		private BigNumber CalculateCriticalDamagePercent(IBattleCardEffect effect)
		{
			throw null;
		}

		private void ShieldTriggered(bool isPenetrated)
		{
			throw null;
		}

		private bool EffectIsBlocked(IBattleCardEffect effect)
		{
			throw null;
		}

		public BigNumber ApplyEffect(IBattleCardEffect effect, bool triggerInvoke = true)
		{
			throw null;
		}

		private void SupportSpellCastFx(IBattleCardEffect effect, Action callback, Action animationCallBack)
		{
			throw null;
		}

		private void SupportBuff(IBattleCardEffect effect)
		{
			throw null;
		}

		private void SupportPurify(IBattleCardEffect effect)
		{
			throw null;
		}

		private void SupportParry(IBattleCardEffect effect)
		{
			throw null;
		}

		private void VisualEffectCallback()
		{
			throw null;
		}

		private void UpdateEffects(BigNumber targetPower)
		{
			throw null;
		}

		private void RemoveDistributeAbility(IBattleCardEffect effect)
		{
			throw null;
		}

		private void CheckLimitEffectValue(BigNumber targetPower)
		{
			throw null;
		}

		private bool IsLimitEffectValueReached(IBattleCardEffect newEffect)
		{
			throw null;
		}

		private void CheckPhaseOutEffect()
		{
			throw null;
		}

		private bool CheckShockableEffect(IBattleCardEffect effect)
		{
			throw null;
		}

		private void UpdateEffects(List<IBattleCardEffect> add, List<IBattleCardEffect> remove, IBattleCardEffect effect, BigNumber targetPower, bool fxRevers)
		{
			throw null;
		}

		private void ResetEqualizer(IBattleCardEffect effect, BigNumber targetPower)
		{
			throw null;
		}

		private bool ResurrectionAvailable()
		{
			throw null;
		}

		private IBattleCardEffect GetResurrectEffect()
		{
			throw null;
		}

		private bool NeedToUpdateUI(IReadOnlyList<IBattleCardAbilityBase> abilities, IReadOnlyList<IBattleCardEffect> effects)
		{
			throw null;
		}

		public void UpdateUI()
		{
			throw null;
		}

		private void ChangeStateFX(bool state, ConfigEnums.CardCanvasEffectsType fx)
		{
			throw null;
		}

		public void UseAbilityFX()
		{
			throw null;
		}

		public void EnableRogueMark(bool isEnabled)
		{
			throw null;
		}

		public bool IsSecondWindAvailable()
		{
			throw null;
		}

		private void PlayFX(IBattleCardEffect effect, BigNumber targetPower)
		{
			throw null;
		}

		private void PlayInversedFX(IBattleCardEffect effect, BigNumber targetPower)
		{
			throw null;
		}

		private void Destroy(IBattleCardEffect effect)
		{
			throw null;
		}

		private UniTask SecondWind()
		{
			throw null;
		}

		private UniTask Dying()
		{
			throw null;
		}

		public UniTask Dead(bool delay = true, bool exile = false, bool stealth = false, bool shakeUI = true)
		{
			throw null;
		}

		private void Resurrect()
		{
			throw null;
		}

		private void PhaseOutStart(IBattleCardEffect phaseOutEffect)
		{
			throw null;
		}

		private void PhaseOutStartCallback()
		{
			throw null;
		}

		private void PhaseOutEnd(IBattleCardEffect phaseOutEffect)
		{
			throw null;
		}

		private void PauseEffects(List<IBattleCardEffect> effects, bool isPause)
		{
			throw null;
		}

		private void ChargeAltar(IBattleCardEffect effect)
		{
			throw null;
		}

		private void Transformation(IBattleCardEffect effect)
		{
			throw null;
		}

		private UniTask TransformationAsync(IBattleCardEffect effect)
		{
			throw null;
		}

		private UniTask SummoningAsync(IBattleCardEffect effect)
		{
			throw null;
		}

		private void ChangeControl(IBattleCardEffect effect)
		{
			throw null;
		}

		private UniTask ChangeControlAsync(IBattleCardEffect effect, CancellationToken token)
		{
			throw null;
		}

		private void SetStatus(ConfigEnums.AbilityType statusType)
		{
			throw null;
		}

		private void ResetStatus()
		{
			throw null;
		}

		private bool RemoveStatusEffects(List<IBattleCardEffect> effects)
		{
			throw null;
		}

		private void <SupportBuff>g__FxCallBack|204_0()
		{
			throw null;
		}

		private void <SupportPurify>g__FxCallBack|205_0()
		{
			throw null;
		}

		private void <SupportParry>g__FxCallBack|206_0()
		{
			throw null;
		}

		private void <UseAbilityFX>b__230_0()
		{
			throw null;
		}

		private bool <SecondWind>b__236_0()
		{
			throw null;
		}

		private bool <SecondWind>b__236_1()
		{
			throw null;
		}

		private void <SecondWind>g__Action|236_3()
		{
			throw null;
		}

		private bool <Dying>b__237_1()
		{
			throw null;
		}

		private bool <Dying>b__237_2()
		{
			throw null;
		}

		private void <Dying>g__Action|237_0()
		{
			throw null;
		}

		private bool <Dead>b__238_1()
		{
			throw null;
		}

		private void <Dead>g__Action|238_0()
		{
			throw null;
		}

		private void <Resurrect>g__Action|239_2()
		{
			throw null;
		}

		private bool <PhaseOutStart>b__240_0(IBattleCardEffect e)
		{
			throw null;
		}

		private bool <PhaseOutStart>b__240_1(IBattleCardEffect e)
		{
			throw null;
		}

		private bool <PhaseOutStart>b__240_2(IBattleCardEffect e)
		{
			throw null;
		}

		private bool <PhaseOutStart>b__240_3(IBattleCardEffect e)
		{
			throw null;
		}
	}
}
