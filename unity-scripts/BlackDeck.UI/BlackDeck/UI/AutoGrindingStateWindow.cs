using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class AutoGrindingStateWindow : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTryStartGrinding_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public AutoGrindingStateWindow _003C_003E4__this;

		public CancellationToken token;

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
	private struct _003CWaitTimer_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public AutoGrindingStateWindow _003C_003E4__this;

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

	public const string Localization = "Windows.AutoGrinding.Status.";

	[SerializeField]
	[Space]
	private TMP_Text infoText;

	[SerializeField]
	private TMP_Text winsText;

	[SerializeField]
	private TMP_Text losesText;

	[SerializeField]
	private TMP_Text timerText;

	[Space]
	[SerializeField]
	private SwapStateButton button;

	[SerializeField]
	private string winsLosesFormat;

	private IFeatureAutoGrinding _featureAutoGrinding;

	private bool _isOpen;

	private int _continueTime;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CWaitTimer_003Ed__16))]
	private UniTaskVoid WaitTimer(CancellationToken token)
	{
		return default;
	}

	private void UpdateTimer()
	{
	}

	[AsyncStateMachine(typeof(_003CTryStartGrinding_003Ed__18))]
	private UniTaskVoid TryStartGrinding(CancellationToken token)
	{
		return default;
	}
}
