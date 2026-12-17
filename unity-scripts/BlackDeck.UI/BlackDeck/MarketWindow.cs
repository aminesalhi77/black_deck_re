using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public class MarketWindow : BaseWindow, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLootRefreshFinish_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MarketWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__2;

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
	private struct _003CLootRefreshStart_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarketWindow _003C_003E4__this;

		public CancellationToken token;

		public Action action;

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

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private TimerBarUI timerRefresh;

	[SerializeField]
	private Transform contentRoot;

	[SerializeField]
	private ScrollRect scroll;

	[SerializeField]
	[Space]
	private DefaultButton refreshButton;

	[SerializeField]
	private TMP_Text refreshButtonText;

	[SerializeField]
	private GameObject refreshButtonLoader;

	private readonly List<MarketSlotElement> _slots;

	private bool _isRefresh;

	private IFeatureResources _featureResources;

	private IFeatureMarket _featureMarket;

	private IFeatureAlerts _featureAlerts;

	private IFeatureTimer _featureTimer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	private void UpdateRefreshText()
	{
	}

	private void LootRefreshLoot()
	{
	}

	private void OnLootRefresh()
	{
	}

	[AsyncStateMachine(typeof(_003CLootRefreshStart_003Ed__22))]
	private UniTask LootRefreshStart(Action action, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLootRefreshFinish_003Ed__23))]
	private UniTaskVoid LootRefreshFinish(CancellationToken token)
	{
		return default;
	}

	protected override void OnClose()
	{
	}

	private void UpdateTimer()
	{
	}

	private void ResourceCountChanged()
	{
	}

	public void OnPressRefresh()
	{
	}
}
