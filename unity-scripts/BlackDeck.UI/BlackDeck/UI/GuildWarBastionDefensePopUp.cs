using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBastionDefensePopUp : GuildWarBastionBasePopUp
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetBastionInfoAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionDefensePopUp _003C_003E4__this;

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

	[SerializeField]
	[Space]
	private TopPanel topPanel;

	private IFeatureTimer _featureTimer;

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

	[AsyncStateMachine(typeof(_003CGetBastionInfoAsync_003Ed__8))]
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
