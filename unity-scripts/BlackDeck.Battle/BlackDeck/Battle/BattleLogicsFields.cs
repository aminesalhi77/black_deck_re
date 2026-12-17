using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Battle;

public class BattleLogicsFields : IBattleLogicsFields
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass93_0
	{
		public BattleCard card;

		public BattleLogicsFields _003C_003E4__this;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGiveCardGuildBoss_003Ed__182 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogicsFields _003C_003E4__this;

		public IBattleCard battleCard;

		public bool isForceOnDeskState;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGiveCards_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public ConfigEnums.BattleTeamType team;

		public BattleLogicsFields _003C_003E4__this;

		public int amount;

		private UniTask<int>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGiveCards_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public BattleLogicsFields _003C_003E4__this;

		public ConfigEnums.BattleTeamType team;

		public List<BattleCard> cardsInDeck;

		public int amount;

		public List<BattleCard> cardsOnDesk;

		private int _003Ccount_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSummoning_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBattleCardEffect effect;

		public BattleLogicsFields _003C_003E4__this;

		public ConfigEnums.BattleTeamType teamType;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSummoningGuildBoss_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogicsFields _003C_003E4__this;

		public int summonCount;

		public IDeckCard cardData;

		public BigNumber cardPower;

		public IBattleCardEffect effect;

		public RectTransform positionStart;

		private _003C_003Ec__DisplayClass93_0 _003C_003E8__1;

		private IEnumerator<BattleCard> _003C_003E7__wrap1;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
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

	private List<BattleCardArray2D> EnemiesCardsByPosition { get; set; }

	private List<BattleCardArray2D> AlliesCardsByPosition { get; set; }

	private List<BattleCard> EnemiesCards { get; }

	private List<BattleCard> AlliesCards { get; }

	private List<BattleCard> EnemiesCardsInDeck { get; }

	private List<BattleCard> AlliesCardsInDeck { get; }

	private List<BattleCard> EnemiesCardsOnDesk { get; }

	private List<BattleCard> AlliesCardsOnDesk { get; }

	private List<BattleCard> EnemiesCardsOnCache { get; }

	private List<BattleCard> AlliesCardsOnCache { get; }

	private Dictionary<string, BattleCard> EnemiesCardsStarted { get; }

	private Dictionary<string, BattleCard> AlliesCardsStarted { get; }

	private List<BattleCard> SpecialCards { get; }

	public IReadOnlyList<IBattleCard> GetAlliesCards => null;

	public IReadOnlyList<IBattleCard> GetEnemiesCards => null;

	public IBattleCard EnemyAltar => null;

	public IBattleCard AllyAltar => null;

	public int EnemyAltarStartFullHp => 0;

	public int EnemyAltarStartHp => 0;

	public int EnemyAltarHP => 0;

	public int AllyAltarHP => 0;

	public int AllyAltarStartHP => 0;

	public int AllyAltarResultHP => 0;

	public IConfigGuildBoss GuildBoss { get; set; }

	public IConfigGuildBossDifficulty GuildBossDifficulty { get; set; }

	public IBattleCard GuildBossCard => null;

	public long GuildBossDamage
	{
		get
		{
			return 0L;
		}
		private set
		{
		}
	}

	public long GuildBossStartDamage
	{
		get
		{
			return 0L;
		}
		private set
		{
		}
	}

	public bool IsDefeated
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public BattleLogicsFields(BattleLogics controller)
	{
	}

	public void Setup()
	{
	}

	public void Reset()
	{
	}

	public int GetCardsInDeckCount(ConfigEnums.BattleTeamType team)
	{
		return 0;
	}

	public int GetNotReadyCardsCount()
	{
		return 0;
	}

	public IReadOnlyList<IBattleCard> GetAllCardsOnDesk()
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GetCardsOnDesk(ConfigEnums.BattleTeamType team)
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GetCardsInDeck(ConfigEnums.BattleTeamType team)
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GetRemainingCard(ConfigEnums.BattleTeamType team)
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GetKilledCards(ConfigEnums.BattleTeamType team)
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GetCardsOnCache(ConfigEnums.BattleTeamType team)
	{
		return null;
	}

	public IReadOnlyDictionary<string, IBattleCard> GetCardsStarted(ConfigEnums.BattleTeamType team)
	{
		return null;
	}

	private IReadOnlyList<IBattleCard> GetCardNeighbors(IBattleCard battleCard, bool isSelfInclusive = true)
	{
		return null;
	}

	private List<IBattleCard> GetMirrorCards(List<IBattleCard> cards)
	{
		return null;
	}

	public int GetMaxPossibleAttackedCards(IBattleCard attackCard)
	{
		return 0;
	}

	public IReadOnlyList<IBattleCard> GetCardsByAttackPattern(IBattleCard attackCard, IBattleCard targetCard)
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GetCardsByAttackPattern(ConfigEnums.AttackPattern attackPattern, IBattleCard targetCard, int targetsCount)
	{
		return null;
	}

	private IReadOnlyList<IBattleCard> FindCardsByAttackPattern(ConfigEnums.AttackPattern attackPattern, IBattleCard card, int targetsCount)
	{
		return null;
	}

	private List<int> GetPositionOnDesk(List<BattleCardArray2D> cardsByPosition, IBattleCard card)
	{
		return null;
	}

	public ConfigEnums.BattleTeamType SwapTeam(ConfigEnums.BattleTeamType team)
	{
		return ConfigEnums.BattleTeamType.Ally;
	}

	public List<IBattleCard> GetTargets(IBattleCardAbilityBase ability, List<IBattleCard> targetsCard, bool isTrigger)
	{
		return null;
	}

	private void CheckTargetType(IBattleCardAbilityBase ability, List<IBattleCard> cards, List<IBattleCard>? targetsCard)
	{
	}

	private void CheckTargetFilterType(IBattleCardAbilityBase ability, ref List<IBattleCard> cards, List<IBattleCard>? targetsCard)
	{
	}

	private void CheckTargetTags(IBattleCardAbilityBase ability, List<IBattleCard> cards)
	{
	}

	private void CheckTargetPriorityMode(IBattleCardAbilityBase ability, List<IBattleCard> cards)
	{
	}

	private void ValidateCards(IBattleCardAbilityBase ability, List<IBattleCard> cards)
	{
	}

	private void RemoveAltars(List<IBattleCard> cards, IBattleCardAbilityBase ability)
	{
	}

	private void RemoveCardsByPriority(List<IBattleCard> cards, int abilityTargetCount, Func<IBattleCard, object> groupSelector, bool ascending)
	{
	}

	public void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team)
	{
	}

	private void AddCardsAllies(IReadOnlyList<IDeckCard> cards)
	{
	}

	private void AddCardsEnemies(IReadOnlyList<IDeckCard> cards)
	{
	}

	private List<BattleCard> CreateCards(IReadOnlyList<IDeckCard> cards)
	{
		return null;
	}

	public IReadOnlyList<IBattleCard> GenerateSpecialCards(IReadOnlyList<IDeckCard> cards)
	{
		return null;
	}

	public void DestroySpecialCard(IBattleCard card)
	{
	}

	private void CageModification(bool modification, IBattleCard card)
	{
	}

	public void GiveLeaderCard(ConfigEnums.BattleTeamType team)
	{
	}

	private void GiveLeaderCard(List<BattleCard> cardsInDeck, List<BattleCard> cardsOnDesk, ConfigEnums.BattleTeamType team)
	{
	}

	[AsyncStateMachine(typeof(_003CGiveCards_003Ed__84))]
	public UniTask<int> GiveCards(ConfigEnums.BattleTeamType team, int amount = -1)
	{
		return default;
	}

	public void HideAdResurrectCard()
	{
	}

	public bool TryPlaceAdResurrectCard(float delay)
	{
		return false;
	}

	public void CardResurrect(IBattleCard battleCard)
	{
	}

	[AsyncStateMachine(typeof(_003CGiveCards_003Ed__88))]
	private UniTask<int> GiveCards(List<BattleCard> cardsInDeck, List<BattleCard> cardsOnDesk, ConfigEnums.BattleTeamType team, int amount = -1)
	{
		return default;
	}

	public void ChangeControl(IBattleCard source, Vector3 sourcePosition, IBattleCard target, Vector3 targetPosition)
	{
	}

	public void ChangeControl(IBattleCard battleCard, Vector3 startPosition)
	{
	}

	private void ChangeTeam(IBattleCard baseCard, Vector3 startPosition, ConfigEnums.BattleTeamType teamType)
	{
	}

	[AsyncStateMachine(typeof(_003CSummoning_003Ed__92))]
	public UniTask Summoning(IBattleCardEffect effect, ConfigEnums.BattleTeamType teamType)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSummoningGuildBoss_003Ed__93))]
	private UniTask SummoningGuildBoss(int summonCount, IDeckCard cardData, BigNumber cardPower, RectTransform positionStart, IBattleCardEffect effect)
	{
		return default;
	}

	private void Summoning(int summonCount, IDeckCard cardData, BigNumber cardPower, RectTransform positionStart, IBattleCardEffect effect)
	{
	}

	private IReadOnlyList<BattleCard> CreateSummonCards(int summonCount, IDeckCard cardData, BigNumber cardPower, IBattleCardEffect effect)
	{
		return null;
	}

	private IDeckCard CreateSummonDeckCard(IDeckCard statsCard, IDeckCard skillsCard, ConfigEnums.BattleTeamType teamType, string cardName, string? skinId)
	{
		return null;
	}

	private IDeckCard CreateSummonDeckCardWithoutSkills(IDeckCard statsCard, ConfigEnums.BattleTeamType teamType, string cardName, string? skinId)
	{
		return null;
	}

	private bool TakeFreePosition(ConfigEnums.BattleTeamType team, BattleCard card, bool toLeaderSlot = false)
	{
		return false;
	}

	private bool TakeFreePosition(List<BattleCardArray2D> cardsByPosition, BattleCard card, bool toLeaderSlot, bool isDefault = true)
	{
		return false;
	}

	public void ClearPosition(IBattleCard card)
	{
	}

	private void ClearPosition(List<BattleCardArray2D> cardsByPosition, List<BattleCard> onDesk, List<BattleCard> onCache, IBattleCard card)
	{
	}

	public void ClearDeck(ConfigEnums.BattleTeamType team)
	{
	}

	public int GetFreePositionCount(ConfigEnums.BattleTeamType team)
	{
		return 0;
	}

	private int FindFreePositionCount(List<BattleCardArray2D> cardsByPosition)
	{
		return 0;
	}

	private List<BattleCardArray2D> GenerateArray(IReadOnlyList<IRectTransformArray> rectTransformArrays)
	{
		return null;
	}

	private void SetupGods()
	{
	}

	private void ResetGods()
	{
	}

	public void SetupGodsAfterVersus()
	{
	}

	public int GetAltarTakenDamage(ConfigEnums.BattleTeamType teamType)
	{
		return 0;
	}

	public int GetGodsAbilityStep(ConfigEnums.BattleTeamType teamType)
	{
		return 0;
	}

	public void ValidateGodsAbilityStepAlly()
	{
	}

	public void ResetGodsAbilityStep(ConfigEnums.BattleTeamType teamType, ConfigEnums.AbilityTriggerType triggerType)
	{
	}

	public int GetGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType)
	{
		return 0;
	}

	public void ChangeGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType, int amount)
	{
	}

	public bool IsGodsAbilityAvailable(ConfigEnums.BattleTeamType teamType)
	{
		return false;
	}

	public void TryAddGodsDamage(IBattleCard card, BigNumber damage, bool isRetaliate = false)
	{
	}

	public void HealAltar(ConfigEnums.BattleTeamType teamType, int heal)
	{
	}

	public void AllyAltarHPNull()
	{
	}

	private int ModifyAltarDamage(IBattleCard card, int damage)
	{
		return 0;
	}

	private IBattleCard GetAltar(ConfigEnums.BattleTeamType teamType)
	{
		return null;
	}

	private bool GodsTakeFreePosition(ConfigEnums.BattleTeamType team, BattleCard card)
	{
		return false;
	}

	private bool GodsTakeFreePosition(List<BattleCardArray2D> cardsByPosition, IReadOnlyList<IDeckCard> cardsPositions, BattleCard card)
	{
		return false;
	}

	private void GodsTakeAltarPosition(List<BattleCardArray2D> cardsByPosition, BattleCard card)
	{
	}

	private void GodsAddCardsAllies(IReadOnlyList<IDeckCard> cards)
	{
	}

	private void GodsAddCardsEnemies(IReadOnlyList<IDeckCard> cards)
	{
	}

	private void SetupGuildBoss()
	{
	}

	private void ResetGuildBoss()
	{
	}

	[AsyncStateMachine(typeof(_003CGiveCardGuildBoss_003Ed__182))]
	public UniTask<bool> GiveCardGuildBoss(IBattleCard battleCard, bool isForceOnDeskState = false)
	{
		return default;
	}

	private bool TakeFreePositionGuildBoss(BattleCard card)
	{
		return false;
	}

	public bool TryAddGuildBossDamage(IBattleCard card, BigNumber damage)
	{
		return false;
	}

	public int GetGuildBossAbilityStep()
	{
		return 0;
	}

	public int GetGuildBossAbilityCooldown()
	{
		return 0;
	}

	public bool IsCardSquare(IBattleCard card)
	{
		return false;
	}

	public IReadOnlyList<IBattleCard> GetGuildBossCards()
	{
		return null;
	}

	private IBattleCard? GetRandomGuildBossCard()
	{
		return null;
	}
}
