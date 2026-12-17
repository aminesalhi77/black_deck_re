using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Battle;

public class BattleCardState : IBattleCardState
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass246_0
	{
		public BattleCardState _003C_003E4__this;

		public IConfigAbilityTransformation transformationConfig;

		public List<IBattleCardEffect> inheritEffect;

		public List<IBattleCardEffect> damageEffects;

		internal bool _003CTransformationAsync_003Eb__5()
		{
			return false;
		}

		internal bool _003CTransformationAsync_003Eb__6()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass247_0
	{
		public BattleCardState _003C_003E4__this;

		public IBattleCardEffect effect;

		public ConfigEnums.BattleTeamType teamType;

		internal bool _003CSummoningAsync_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CChangeControlAsync_003Ed__249 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

		public IBattleCardEffect effect;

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
	private struct _003CDead_003Ed__238 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

		public bool delay;

		public bool exile;

		public bool shakeUI;

		public bool stealth;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CDying_003Ed__237 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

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

	[CompilerGenerated]
	private sealed class _003CGetAllTags_003Ed__143 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public BattleCardState _003C_003E4__this;

		private IEnumerator<string> _003C_003E7__wrap1;

		private List<IBattleCardEffect>.Enumerator _003C_003E7__wrap2;

		private List<string>.Enumerator _003C_003E7__wrap3;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllTags_003Ed__143(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		private void _003C_003Em__Finally3()
		{
		}

		private void _003C_003Em__Finally4()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGodRestart_003Ed__193 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

		public bool delay;

		public bool exile;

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
	private struct _003CSecondWind_003Ed__236 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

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
	private struct _003CSummoningAsync_003Ed__247 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

		public IBattleCardEffect effect;

		private _003C_003Ec__DisplayClass247_0 _003C_003E8__1;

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
	private struct _003CTransformationAsync_003Ed__246 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardState _003C_003E4__this;

		private _003C_003Ec__DisplayClass246_0 _003C_003E8__1;

		public IBattleCardEffect effect;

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

	private IBattleCard Card { get; }

	public BigNumber DeckPower { get; private set; }

	public ConfigEnums.BattleCardStateType StateType { get; private set; }

	public ConfigEnums.AttackTypes AttackTypeModified => ConfigEnums.AttackTypes.Melee;

	public BigNumber StrengthStart
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public BigNumber StrengthMax
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public BigNumber StrengthCurrent
	{
		get
		{
			return default;
		}
		private set
		{
		}
	}

	public BigNumber ReceivedDamage { get; private set; }

	public BigNumber CausedDamage { get; private set; }

	private bool InAction => false;

	public bool IsReady => false;

	public bool IsDead => false;

	public bool IsCanAttack => false;

	public bool HasBossShield => false;

	public bool HasBossShieldEffect => false;

	public bool HasPhaseOut => false;

	public bool HasGodPhaseOut => false;

	public bool HasShield => false;

	public bool HasPiercing => false;

	public bool HasFocus => false;

	public bool HasTrample => false;

	public bool HasRogueDagger => false;

	public bool IsPriorityTarget => false;

	public bool HasStealth => false;

	public bool IsCanBeResurrected => false;

	public IConfigAbilityModifyAttackPattern ModifyAttackEffect => null;

	private float RangedMultiplier => 0f;

	private float DamageMultiplier => 0f;

	public BigNumber StrengthModified => default;

	public BigNumber TakenDamage => default;

	public BigNumber BuffPower => default;

	public bool IsEvasion => false;

	public BigNumber Evasion => default;

	public bool IsVisualEffectsInProgress => false;

	public bool IsSummonInProgress => false;

	public bool IsRogueMark => false;

	public IBattleCard LastAttackedCard { get; set; }

	public IBattleCard LastAttackingCard { get; set; }

	public IBattleCard LastAttackedTarget { get; set; }

	public IReadOnlyList<IBattleCardEffect> TransformativeEffects => null;

	public IReadOnlyList<IBattleCardEffect> SuppressedEffects => null;

	public int ResurrectTurnUi { get; private set; }

	public BattleCardState(BattleCard card)
	{
	}

	public IReadOnlyList<IBattleCardEffect> GetEffects()
	{
		return null;
	}

	public IReadOnlyList<IBattleCardEffect> GetEffectByType(ConfigEnums.AbilityType type)
	{
		return null;
	}

	private IReadOnlyList<IBattleCardEffect> GetBestEffectByType(ConfigEnums.AbilityType type)
	{
		return null;
	}

	private IReadOnlyList<IBattleCardEffect> GetBestResurrectEffects()
	{
		return null;
	}

	private bool ContainsEffect(IBattleCardEffect targetEffect)
	{
		return false;
	}

	private ConfigEnums.BattleCardEffectBoostType ModifyValueCheck(IBattleCardAbilityBase ability)
	{
		return ConfigEnums.BattleCardEffectBoostType.None;
	}

	private ConfigEnums.BattleCardEffectBoostType ModifyDurationCheck(IBattleCardAbilityBase ability)
	{
		return ConfigEnums.BattleCardEffectBoostType.None;
	}

	public ConfigEnums.BattleCardEffectBoostType IsAbilityHaveModifier(IBattleCardAbilityBase ability)
	{
		return ConfigEnums.BattleCardEffectBoostType.None;
	}

	public IReadOnlyList<IBattleCardAbilityBase> GetAbilities()
	{
		return null;
	}

	public IReadOnlyList<IBattleCardAbilityBase> GetAbilitiesByType(ConfigEnums.AbilityType type)
	{
		return null;
	}

	private IReadOnlyList<IBattleCardAbilityBase> GetWorkingAbilities(List<BattleCardAbilityBase> abilities)
	{
		return null;
	}

	private void DispelEffects(IBattleCardEffect dispelEffect)
	{
	}

	private void DispelEffects(List<IBattleCardEffect> effects, IBattleCardEffect dispelEffect, IConfigAbilityDispel config)
	{
	}

	private void AddEffect(IBattleCardEffect effect)
	{
	}

	private void RemoveEffect(IBattleCardEffect effect)
	{
	}

	private void RemoveEffect(List<IBattleCardEffect> effects, IBattleCardEffect effect)
	{
	}

	private void RemoveEffects()
	{
	}

	public void SetStateType(ConfigEnums.BattleCardStateType state, bool waitCounter = false, bool force = false)
	{
	}

	public void ForceWaitCounterApply(int count = 1)
	{
	}

	public bool IsActiveStealthFX()
	{
		return false;
	}

	private bool IsRemoveOnDeath(IBattleCardEffect effect)
	{
		return false;
	}

	private bool IsRemoveOnTransformation(IBattleCardEffect effect)
	{
		return false;
	}

	private bool IsElementAbilityModifier(ConfigEnums.BattleCardEffectBoostType targetBoostType)
	{
		return false;
	}

	private IEnumerable<IBattleCardAbilityBase> GetElementAbilities()
	{
		return null;
	}

	public bool IsWorkingAbility(IBattleCardAbilityBase ability)
	{
		return false;
	}

	public BigNumber MaxHeal(BigNumber value)
	{
		return default;
	}

	public BigNumber MaxDamage(BigNumber value)
	{
		return default;
	}

	public BigNumber GetBalance(BigNumber damage, BigNumber oppositeMinHp)
	{
		return default;
	}

	private double CheckRogueDaggersBalance(IBattleCard? target, double attackBalance)
	{
		return 0.0;
	}

	public void AddReceivedDamage(BigNumber damage)
	{
	}

	public void AddCausedDamage(BigNumber damage)
	{
	}

	private void PrepareEvasionAbility()
	{
	}

	public BigNumber GetStatsValue(ConfigEnums.AbilityStatsType statsType, bool startValue = false)
	{
		return default;
	}

	public void SetupBalance(BigNumber balance)
	{
	}

	public void Setup(BigNumber powerStart, BigNumber powerMax)
	{
	}

	public void Setup(IBattleCardState state)
	{
	}

	public void Setup(IConfigCard config, BigNumber deckPower, BigNumber strengthStart, BigNumber causedDamage = default(BigNumber))
	{
	}

	private void AddAbility(IAbilitiesObjects abilities)
	{
	}

	public void AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source)
	{
	}

	public IBattleCardAbilityBase AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source, IBattleCardEffect effectDistribute)
	{
		return null;
	}

	public void ClearAbility()
	{
	}

	private BattleCardAbilityBase GenerateAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source)
	{
		return null;
	}

	private void ApplyModifier(IStageCardsConfig config)
	{
	}

	public List<string> GetTags()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetAllTags_003Ed__143))]
	private IEnumerable<string> GetAllTags()
	{
		return null;
	}

	public bool TryGetDistributedAbility(IBattleCardEffect effect, out IBattleCardAbilityBase ability)
	{
		ability = null;
		return false;
	}

	public void EffectTurnCompleted(ConfigEnums.AbilityDurationType durationType)
	{
	}

	public void EffectSuppressTurnCompleted(ConfigEnums.AbilityDurationType durationType)
	{
	}

	public void TurnCompleted()
	{
	}

	public void CheckResurrect()
	{
	}

	public void CheckPhaseOut(ConfigEnums.AbilityPhaseOutType phaseOutType)
	{
	}

	public void UpdateCardState(bool executeTrigger = false)
	{
	}

	private void UpdateStatusEffect()
	{
	}

	public void AddTransformativeEffect(IBattleCardEffect effect)
	{
	}

	[AsyncStateMachine(typeof(_003CGodRestart_003Ed__193))]
	private UniTask GodRestart(bool delay, bool exile)
	{
		return default;
	}

	private bool CheckIsDead()
	{
		return false;
	}

	public IBattleCardDamageInfo AddEffects(List<IBattleCardEffect> effects)
	{
		return null;
	}

	public void AddEffect(IBattleCardEffect effect, out bool isBlock)
	{
		isBlock = default;
	}

	private bool SupportParryCheck(IBattleCardEffect damageEffect)
	{
		return false;
	}

	private bool TankArmorCheck(IBattleCardEffect effect, bool isCritical)
	{
		return false;
	}

	private BigNumber CalculateCriticalDamagePercent(IBattleCardEffect effect)
	{
		return default;
	}

	private void ShieldTriggered(bool isPenetrated)
	{
	}

	private bool EffectIsBlocked(IBattleCardEffect effect)
	{
		return false;
	}

	public BigNumber ApplyEffect(IBattleCardEffect effect, bool triggerInvoke = true)
	{
		return default;
	}

	private void SupportSpellCastFx(IBattleCardEffect effect, Action callback, Action animationCallBack)
	{
	}

	private void SupportBuff(IBattleCardEffect effect)
	{
	}

	private void SupportPurify(IBattleCardEffect effect)
	{
	}

	private void SupportParry(IBattleCardEffect effect)
	{
	}

	private void VisualEffectCallback()
	{
	}

	private void UpdateEffects(BigNumber targetPower)
	{
	}

	private void RemoveDistributeAbility(IBattleCardEffect effect)
	{
	}

	private void CheckLimitEffectValue(BigNumber targetPower)
	{
	}

	private bool IsLimitEffectValueReached(IBattleCardEffect newEffect)
	{
		return false;
	}

	private void CheckPhaseOutEffect()
	{
	}

	private bool CheckShockableEffect(IBattleCardEffect effect)
	{
		return false;
	}

	private void UpdateEffects(List<IBattleCardEffect> add, List<IBattleCardEffect> remove, IBattleCardEffect effect, BigNumber targetPower, bool fxRevers)
	{
	}

	private void ResetEqualizer(IBattleCardEffect effect, BigNumber targetPower)
	{
	}

	private bool ResurrectionAvailable()
	{
		return false;
	}

	private IBattleCardEffect? GetResurrectEffect()
	{
		return null;
	}

	private bool NeedToUpdateUI(IReadOnlyList<IBattleCardAbilityBase> abilities, IReadOnlyList<IBattleCardEffect> effects)
	{
		return false;
	}

	public void UpdateUI()
	{
	}

	private void ChangeStateFX(bool state, ConfigEnums.CardCanvasEffectsType fx)
	{
	}

	public void UseAbilityFX()
	{
	}

	public void EnableRogueMark(bool isEnabled)
	{
	}

	public bool IsSecondWindAvailable()
	{
		return false;
	}

	private void PlayFX(IBattleCardEffect effect, BigNumber targetPower)
	{
	}

	private void PlayInversedFX(IBattleCardEffect effect, BigNumber targetPower)
	{
	}

	private void Destroy(IBattleCardEffect effect)
	{
	}

	[AsyncStateMachine(typeof(_003CSecondWind_003Ed__236))]
	private UniTask SecondWind()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDying_003Ed__237))]
	private UniTask Dying()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDead_003Ed__238))]
	public UniTask Dead(bool delay = true, bool exile = false, bool stealth = false, bool shakeUI = true)
	{
		return default;
	}

	private void Resurrect()
	{
	}

	private void PhaseOutStart(IBattleCardEffect phaseOutEffect)
	{
	}

	private void PhaseOutStartCallback()
	{
	}

	private void PhaseOutEnd(IBattleCardEffect phaseOutEffect)
	{
	}

	private void PauseEffects(List<IBattleCardEffect> effects, bool isPause)
	{
	}

	private void ChargeAltar(IBattleCardEffect effect)
	{
	}

	private void Transformation(IBattleCardEffect effect)
	{
	}

	[AsyncStateMachine(typeof(_003CTransformationAsync_003Ed__246))]
	private UniTask TransformationAsync(IBattleCardEffect effect)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSummoningAsync_003Ed__247))]
	private UniTask SummoningAsync(IBattleCardEffect effect)
	{
		return default;
	}

	private void ChangeControl(IBattleCardEffect effect)
	{
	}

	[AsyncStateMachine(typeof(_003CChangeControlAsync_003Ed__249))]
	private UniTask ChangeControlAsync(IBattleCardEffect effect, CancellationToken token)
	{
		return default;
	}

	private void SetStatus(ConfigEnums.AbilityType statusType)
	{
	}

	private void ResetStatus()
	{
	}

	private bool RemoveStatusEffects(List<IBattleCardEffect> effects)
	{
		return false;
	}
}
