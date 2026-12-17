using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Battle;

public class BattleLogicsUtils : IBattleLogicsUtils
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CFirstDelay_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogicsUtils _003C_003E4__this;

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
	private struct _003CSecondDelay_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogicsUtils _003C_003E4__this;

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

	public string SummonedTag => null;

	public string TransformedTag => null;

	public string HealthyTag => null;

	public string DamagedTag => null;

	public string SkipBossShieldCheckTag => null;

	public string SkipStealthCheckTag => null;

	public string SummonForAllyTag => null;

	public string SummonForEnemyTag => null;

	public string DyingTag => null;

	public string IgnoreBossShieldTag => null;

	public string PreserveOnReincarnateTag => null;

	public string ReincarnatingTag => null;

	public string GuildBossEnrageEffectTag => null;

	public int MinCriticalDamagePercent => 0;

	public BattleLogicsUtils(BattleLogics controller)
	{
	}

	[AsyncStateMachine(typeof(_003CFirstDelay_003Ed__16))]
	public UniTask<bool> FirstDelay()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSecondDelay_003Ed__17))]
	public UniTask<bool> SecondDelay()
	{
		return default;
	}

	public bool IsNeedRetaliate(IBattleCard attackCard, IBattleCard targetCard)
	{
		return false;
	}

	public bool IsNeedCombineEffect(ConfigEnums.AbilityType type)
	{
		return false;
	}

	public bool IsNeedDeliveryEffect(ConfigEnums.AbilityType type)
	{
		return false;
	}

	public (ConfigEnums.AttackPattern, int) GetAttackPatternAndTargetCount(IBattleCard attackCard)
	{
		return default;
	}

	public bool IsMatchesTag(List<string> where, string targetTag)
	{
		return false;
	}

	public bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags)
	{
		return false;
	}
}
