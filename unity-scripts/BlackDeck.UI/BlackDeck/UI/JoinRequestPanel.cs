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

public class JoinRequestPanel : BaseMessagePanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAcceptAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public JoinRequestPanel _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRejectAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public JoinRequestPanel _003C_003E4__this;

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
	private UserButton userButton;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text messageText;

	[SerializeField]
	private VerticalLayoutGroup verticalLayoutGroup;

	[SerializeField]
	private EffectGradientText nameGoldEffect;

	private IFeatureGuilds _featureGuilds;

	public override void OnCreate()
	{
	}

	public override void Setup(IBaseChatMessage chatMessage)
	{
	}

	public override void ResetElement()
	{
	}

	public override float GetHeight(IBaseChatMessage chatMessage)
	{
		return 0f;
	}

	public void OnAcceptTap()
	{
	}

	public void OnRejectTap()
	{
	}

	[AsyncStateMachine(typeof(_003CAcceptAsync_003Ed__12))]
	private UniTaskVoid AcceptAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRejectAsync_003Ed__13))]
	private UniTaskVoid RejectAsync(CancellationToken token)
	{
		return default;
	}
}
