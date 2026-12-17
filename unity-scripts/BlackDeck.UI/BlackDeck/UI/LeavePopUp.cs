using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LeavePopUp : BaseWindowWithData<UserInfoWindowData>, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLeaveAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public LeavePopUp _003C_003E4__this;

		public CancellationToken token;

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

	[SerializeField]
	protected TMP_Text descriptionText;

	private IFeatureGuilds _featureGuilds;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override bool IsDataCanBeNull => false;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public void OnLeaveTap()
	{
	}

	[AsyncStateMachine(typeof(_003CLeaveAsync_003Ed__9))]
	private UniTaskVoid LeaveAsync(CancellationToken token)
	{
		return default;
	}
}
