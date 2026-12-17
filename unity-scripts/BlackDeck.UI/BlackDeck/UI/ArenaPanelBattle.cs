using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

internal sealed class ArenaPanelBattle : ArenaPanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRefreshArenaFinish_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ArenaPanelBattle _003C_003E4__this;

		public CancellationToken token;

		private int _003Ci_003E5__2;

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
	private struct _003CRefreshArenaStart_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArenaPanelBattle _003C_003E4__this;

		public CancellationToken token;

		public string refreshType;

		public Action action;

		private int _003Ci_003E5__2;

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

	private readonly List<ArenaEnemyBattleElement> _enemiesElements;

	[SerializeField]
	private Transform content;

	[SerializeField]
	private ArenaProgressPanel arenaProgressPanel;

	[SerializeField]
	private TMP_Text progressResetTimeText;

	[SerializeField]
	private DefaultButton refreshButton;

	[SerializeField]
	private GameObject refreshPaidBackState;

	[SerializeField]
	private GameObject refreshPaidState;

	[SerializeField]
	private GameObject refreshFreeState;

	[SerializeField]
	private TMP_Text refreshPriceText;

	[SerializeField]
	private GameObject refreshButtonLoader;

	[SerializeField]
	private TimerBarUI timerFreeRefresh;

	[SerializeField]
	private ArenaLeagueIcon currentLeagueIcon;

	[SerializeField]
	private ArenaLeagueIcon nextLeagueIcon;

	[SerializeField]
	private GameObject nextLeagueState;

	[SerializeField]
	private Slider progressBar;

	[SerializeField]
	private TMP_Text progressText;

	[SerializeField]
	private DownloadImage alertIcon;

	private IFeatureArena _featureArena;

	private IFeatureTimer _featureTimer;

	private IFeatureAlerts _featureAlerts;

	private IFeatureTutorial _featureTutorial;

	private bool _isRefresh;

	public override void OnCreate()
	{
	}

	public override void OnOpen(ITabInfoPayload payload)
	{
	}

	public override void ResetElement()
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	public void OnPressRefresh()
	{
	}

	[AsyncStateMachine(typeof(_003CRefreshArenaStart_003Ed__27))]
	private UniTask RefreshArenaStart(Action action, string refreshType, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshArenaFinish_003Ed__28))]
	private UniTaskVoid RefreshArenaFinish(CancellationToken token)
	{
		return default;
	}

	public override void OnRefresh()
	{
	}

	private void UpdateAlertState()
	{
	}
}
