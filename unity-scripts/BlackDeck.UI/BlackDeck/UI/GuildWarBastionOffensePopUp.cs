using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBastionOffensePopUp : GuildWarBastionBasePopUp
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetBastionInfoAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionOffensePopUp _003C_003E4__this;

		public CancellationToken token;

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
	[Space]
	private GameObject warEndsTimerPanel;

	[SerializeField]
	private TimerBarUI warEndsTimerBar;

	private IFeatureTimer _featureTimer;

	private readonly int _leftMinutesWarForShowPanel;

	private readonly List<NetworkGuildWarAction> _inFightActions;

	private CancellationTokenSource? _tokenSource;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	protected override void OnGuildWarsChanged()
	{
	}

	[AsyncStateMachine(typeof(_003CGetBastionInfoAsync_003Ed__11))]
	private UniTask GetBastionInfoAsync(CancellationToken token)
	{
		return default;
	}

	protected override void RefreshBastion()
	{
	}

	private void OnTimerUpdated()
	{
	}
}
