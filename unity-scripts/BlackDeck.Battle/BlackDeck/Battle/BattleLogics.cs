using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using CodeStage.AntiCheat.ObscuredTypes;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Battle;

public class BattleLogics : IBattleLogics
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass194_0
	{
		public bool isAnimation;

		public BattleLogics _003C_003E4__this;

		public IBattleCard target;

		public Func<bool> _003C_003E9__3;

		internal bool _003CExecuteRogueDaggers_003Eb__3()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass218_0
	{
		public BattleLogics _003C_003E4__this;

		public bool isAnimationInProgress;

		public bool isShake;

		internal bool _003CExecuteTriggerTurnGuildBoss_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAdResurrect_003Ed__201 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IBattleCard card;

		public BattleLogics _003C_003E4__this;

		public RectTransform rectTransform;

		private string _003CdeliveryKey_003E5__2;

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
	private struct _003CBattleBegin_003Ed__179 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private IFeatureTutorialStage _003Cactive_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CBattleBeginGiveCards_003Ed__180 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private int _003CaddCount_003E5__2;

		private UniTask<int>.Awaiter _003C_003Eu__2;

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
	private struct _003CBattleBeginGiveCardsGuildBoss_003Ed__213 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private UniTask<int>.Awaiter _003C_003Eu__1;

		private int _003CaddCount_003E5__2;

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
	private struct _003CCheckLeaderIsAlive_003Ed__199 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public ConfigEnums.BattleTeamType teamType;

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
	private struct _003CDelay_003Ed__176 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public int millisecondsDelay;

		public bool ignoreTimeScale;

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
	private struct _003CExecuteAfterAltarActivationTrigger_003Ed__211 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public ConfigEnums.BattleTeamType teamType;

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
	private struct _003CExecuteRogueDaggers_003Ed__194 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private _003C_003Ec__DisplayClass194_0 _003C_003E8__1;

		private IEnumerator<IBattleCard> _003C_003E7__wrap1;

		private IBattleCard _003Ccard_003E5__3;

		private List<IBattleCardEffect> _003Ceffects_003E5__4;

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
	private struct _003CExecuteTriggerTurnGodsAlly_003Ed__210 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public IBattleCard targetCard;

		private IBattleCard _003Ccard_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecuteTriggerTurnGodsEnemy_003Ed__209 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private IBattleCard _003Ccard_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecuteTriggerTurnGuildBoss_003Ed__218 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private _003C_003Ec__DisplayClass218_0 _003C_003E8__1;

		private IBattleCard _003Ccard_003E5__2;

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
	private struct _003CGiveCardGuildBoss_003Ed__216 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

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
	private struct _003CGiveCards_003Ed__205 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public ConfigEnums.BattleTeamType team;

		public int amount;

		private IEnumerator<IBattleCard> _003C_003E7__wrap1;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<(bool, int)>.Awaiter _003C_003Eu__2;

		private UniTask<int>.Awaiter _003C_003Eu__3;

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
	private struct _003CGiveCardsGods_003Ed__212 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, int)> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public ConfigEnums.BattleTeamType team;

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
	private struct _003CGiveCardsGuildBoss_003Ed__214 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, int)> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public ConfigEnums.BattleTeamType team;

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
	private struct _003CIsLeadersAlive_003Ed__198 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private bool _003CisFirstLeaderAlive_003E5__2;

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
	private struct _003CKillAllCards_003Ed__202 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public ConfigEnums.BattleTeamType teamType;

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
	private struct _003CLeaveGame_003Ed__200 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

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
	private struct _003CNextTurn_003Ed__168 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcessGuildBoss_003Ed__215 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public int amount;

		private int _003Ccount_003E5__2;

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
	private struct _003CStartMove_003Ed__183 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public IBattleCard attackCard;

		public IBattleCard targetCard;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<int>.Awaiter _003C_003Eu__3;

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
	private struct _003CTransferTurn_003Ed__169 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private int _003CbattleStage_003E5__2;

		private IEnumerator<IBattleCard> _003C_003E7__wrap2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTryContinueFight_003Ed__184 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<int>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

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
	private struct _003CWait_003Ed__175 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public bool delay;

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
	private struct _003CWaitDeliveryEffectInProgress_003Ed__174 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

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
	private struct _003CWaitForEndOfFrame_003Ed__178 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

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
	private struct _003CWaitForMoveStarted_003Ed__170 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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
	private struct _003CWaitForRedealCards_003Ed__181 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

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
	private struct _003CWaitWhile_003Ed__177 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleLogics _003C_003E4__this;

		public Func<bool> predicate;

		private UniTask.Awaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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

	private IBattleCard? _allyRogueTarget;

	private IBattleCard? _enemyRogueTarget;

	public CancellationTokenSource CancellationToken { get; private set; }

	public bool IsPauseMove { get; set; }

	public bool StopEveryTurn { get; set; }

	public IBattleLogicsAI AI => null;

	public IBattleLogicsFields Fields => null;

	public IBattleLogicsDelivery Delivery => null;

	public IBattleLogicsTrigger Trigger => null;

	public IBattleLogicsUtils Utils => null;

	public IBattleLogicsAutoplay Autoplay => null;

	public IBattleLogs BattleLogs => null;

	public IFeatureApplication FeatureApplication { get; }

	public IFeatureCampaign FeatureCampaign { get; }

	public IFeatureDungeons FeatureDungeons { get; }

	public IFeatureTutorial FeatureTutorial { get; }

	public IFeatureAdRewards FeatureAdRewards { get; }

	public IFeatureAutoGrinding FeatureAutoGrinding { get; }

	public IFeatureBattle FeatureBattle { get; }

	public IFeatureTower FeatureTower { get; }

	public IFeatureCardCollection FeatureCardCollection { get; }

	public IFeatureCardInfo FeatureCardInfo { get; }

	public IFeaturePreBattleWindows FeaturePreBattleWindows { get; }

	public ConfigEnums.GameMode GameMode => ConfigEnums.GameMode.None;

	public int BattleCardID => 0;

	public int TargetStage => 0;

	public bool GameStarted
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int GameFinished
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int TurnNumber
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int TurnNumberAutoplay
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int AllTurnNumber => 0;

	public int AllyTurnNumber
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public bool IsLeave
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public Dictionary<string, float> DeliveryEffectsInProgress { get; private set; }

	public bool MoveAvailable
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool StaticTriggerRepeat
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int DeadCardInProgress
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ConfigEnums.BattleTeamType CurrentTeamTurnFirst { get; private set; }

	public ConfigEnums.BattleTeamType CurrentTeamTurnSecond { get; private set; }

	public IReadOnlyList<IBattleCard> StartCardsAlly { get; private set; }

	public IReadOnlyList<IBattleCard> StartCardsEnemy { get; private set; }

	public bool IsBothTeamControl { get; private set; }

	public bool IsAttackAnimation
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool BlockGiveCardsAlly
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool BlockGiveCardsEnemy
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public event Action OnTurnStarted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	~BattleLogics()
	{
	}

	public void StartBattle(bool randomTeamFirst = false)
	{
	}

	public void Reset(bool isDisposeReset = false)
	{
	}

	private bool BlockGiveCardsByTeam(ConfigEnums.BattleTeamType teamType)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CNextTurn_003Ed__168))]
	private UniTask<bool> NextTurn()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTransferTurn_003Ed__169))]
	private UniTask TransferTurn()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForMoveStarted_003Ed__170))]
	private UniTask WaitForMoveStarted()
	{
		return default;
	}

	private bool InProgress()
	{
		return false;
	}

	public bool InProgressGivesCards()
	{
		return false;
	}

	public bool InProgressBaseAttack()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CWaitDeliveryEffectInProgress_003Ed__174))]
	public UniTask<bool> WaitDeliveryEffectInProgress()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWait_003Ed__175))]
	public UniTask<bool> Wait(bool delay = true)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDelay_003Ed__176))]
	public UniTask<bool> Delay(int millisecondsDelay, bool ignoreTimeScale = false)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitWhile_003Ed__177))]
	public UniTask<bool> WaitWhile(Func<bool> predicate)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForEndOfFrame_003Ed__178))]
	public UniTask<bool> WaitForEndOfFrame()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CBattleBegin_003Ed__179))]
	private UniTask BattleBegin()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CBattleBeginGiveCards_003Ed__180))]
	private UniTask BattleBeginGiveCards()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForRedealCards_003Ed__181))]
	private UniTask WaitForRedealCards()
	{
		return default;
	}

	public void StartMove(IBattleMoveResult move)
	{
	}

	[AsyncStateMachine(typeof(_003CStartMove_003Ed__183))]
	public UniTaskVoid StartMove(IBattleCard attackCard, IBattleCard targetCard)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CTryContinueFight_003Ed__184))]
	public UniTaskVoid TryContinueFight()
	{
		return default;
	}

	public bool IsGodsRestart()
	{
		return false;
	}

	private void CalculateMageLuck(IBattleCard card)
	{
	}

	private bool IsMageLuck()
	{
		return false;
	}

	private IBattleCard GetRogueDaggerTarget(IReadOnlyList<IBattleCard> cards)
	{
		return null;
	}

	public bool IsValidRogueDaggerTarget(IBattleCard? card)
	{
		return false;
	}

	private void ValidateRogueTarget(ConfigEnums.BattleTeamType teamType, IReadOnlyList<IBattleCard> cards)
	{
	}

	private void UpdateRogueDaggers(IBattleCard? targetCard = null)
	{
	}

	private void SetRogueDaggerTarget(IReadOnlyList<IBattleCard> cards, IBattleCard? targetCard)
	{
	}

	private void ResetRogueTargets()
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteRogueDaggers_003Ed__194))]
	private UniTask ExecuteRogueDaggers()
	{
		return default;
	}

	private bool CheckGameIsEnd()
	{
		return false;
	}

	private bool CheckGameIsWin()
	{
		return false;
	}

	private bool CheckGameIsLose()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CIsLeadersAlive_003Ed__198))]
	private UniTask<bool> IsLeadersAlive()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCheckLeaderIsAlive_003Ed__199))]
	private UniTask<bool> CheckLeaderIsAlive(ConfigEnums.BattleTeamType teamType)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLeaveGame_003Ed__200))]
	public UniTaskVoid LeaveGame()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAdResurrect_003Ed__201))]
	public UniTask AdResurrect(IBattleCard card, RectTransform rectTransform)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CKillAllCards_003Ed__202))]
	private UniTask<bool> KillAllCards(ConfigEnums.BattleTeamType teamType)
	{
		return default;
	}

	private bool CheckContinueTurn(ConfigEnums.BattleTeamType team)
	{
		return false;
	}

	private bool CheckSkipTurn(ConfigEnums.BattleTeamType team)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CGiveCards_003Ed__205))]
	private UniTask<int> GiveCards(ConfigEnums.BattleTeamType team, int amount = -1)
	{
		return default;
	}

	private IEnumerable<IBattleCard> GetSummonInProgressCards()
	{
		return null;
	}

	private bool IsVisualEffectsInProgress()
	{
		return false;
	}

	private void GodsAllyMoveStarted()
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteTriggerTurnGodsEnemy_003Ed__209))]
	private UniTask ExecuteTriggerTurnGodsEnemy()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CExecuteTriggerTurnGodsAlly_003Ed__210))]
	public UniTask ExecuteTriggerTurnGodsAlly(IBattleCard targetCard)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CExecuteAfterAltarActivationTrigger_003Ed__211))]
	private UniTask ExecuteAfterAltarActivationTrigger(ConfigEnums.BattleTeamType teamType)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGiveCardsGods_003Ed__212))]
	private UniTask<(bool, int)> GiveCardsGods(ConfigEnums.BattleTeamType team, int amount)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CBattleBeginGiveCardsGuildBoss_003Ed__213))]
	private UniTask<bool> BattleBeginGiveCardsGuildBoss()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGiveCardsGuildBoss_003Ed__214))]
	private UniTask<(bool, int)> GiveCardsGuildBoss(ConfigEnums.BattleTeamType team, int amount)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProcessGuildBoss_003Ed__215))]
	private UniTask<int> ProcessGuildBoss(int amount = -1)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGiveCardGuildBoss_003Ed__216))]
	private UniTask GiveCardGuildBoss()
	{
		return default;
	}

	private void TurnCompletedGuildBoss()
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteTriggerTurnGuildBoss_003Ed__218))]
	private UniTask ExecuteTriggerTurnGuildBoss()
	{
		return default;
	}
}
