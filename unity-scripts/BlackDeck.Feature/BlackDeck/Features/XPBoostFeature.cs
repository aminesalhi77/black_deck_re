using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class XPBoostFeature : FeatureBase, IXPBoostFeature, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUseBoost_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public XPBoostFeature _003C_003E4__this;

		public int amount;

		public CancellationToken token;

		private UniTask<UseTemporaryResourceRequest>.Awaiter _003C_003Eu__1;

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
	private Action<bool> m_OnStateChanged;

	private const int _activeBoostEndSoonTime = 12;

	private bool _isNeedResetShowTimer;

	private IFeatureTimer _featureTimer;

	private DataFeatureRank _dataFeatureRank;

	public bool IsActive { get; private set; }

	public bool IsBoostEndSoon => false;

	public bool IsNeedResetShowTimer => false;

	public event Action<bool> OnStateChanged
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

	public override void OnInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003CUseBoost_003Ed__16))]
	public UniTask UseBoost(int amount, CancellationToken token)
	{
		return default;
	}

	public string GetTimeLeft()
	{
		return null;
	}

	public void CheckToActivate()
	{
	}

	public void ResetShowPopUpCooldown(bool isNeedReset = true)
	{
	}

	public bool IsNeedShowPopUp(DataTypes.OfferDisplayArea displayArea)
	{
		return false;
	}

	private void UpdateState(bool newState)
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	private void CheckToDeactivate()
	{
	}

	private bool CheckBoostEndSoon()
	{
		return false;
	}

	private bool CheckShowPopUp()
	{
		return false;
	}
}
