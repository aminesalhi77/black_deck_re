using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureAutoBattle : FeatureBase, IFeatureAutoBattle, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartBattle_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ILogAutoBattle> _003C_003Et__builder;

		public FeatureAutoBattle _003C_003E4__this;

		public bool isUi;

		private LogAutoBattle _003Clog_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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

	private IFeatureBattle _battle;

	private IFeatureApplication _featureApplication;

	private IFeatureCardCollection _featureCardCollection;

	public override void OnInitialized()
	{
	}

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, IEnumerable<IDataModelCard> playerCards, IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty)
	{
		return default;
	}

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IEnumerable<IDataModelCard> enemyCards)
	{
		return default;
	}

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IReadOnlyList<IDeckCard> enemyCards)
	{
		return default;
	}

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IReadOnlyList<IDeckCard> playerCards, IReadOnlyList<IDeckCard> enemyCards)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__8))]
	public UniTask<ILogAutoBattle> StartBattle(bool isUi = false)
	{
		return default;
	}

	private IReadOnlyList<IDeckCard> CreateDeckCard(IEnumerable<IDataModelCard> modelCards, ConfigEnums.BattleTeamType teamType)
	{
		return null;
	}
}
