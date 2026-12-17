using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class LoadingScroll : EffectScroll
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public LoadingScroll _003C_003E4__this;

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
	private float loadingDelta;

	[CompilerGenerated]
	private Action m_OnLoadingPrev;

	[CompilerGenerated]
	private Action m_OnLoadingNext;

	private bool _isReady;

	private bool _isWait;

	public bool IsWaitLoadingPrev { private get; set; }

	public bool IsWaitLoadingNext { private get; set; }

	public bool DirtyLoadingPrev { private get; set; }

	public bool DirtyLoadingNext { private get; set; }

	public event Action OnLoadingPrev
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

	public event Action OnLoadingNext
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

	public void Setup()
	{
	}

	public void ResetElement()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__27))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	protected override void LateUpdate()
	{
	}

	private void CheckLastElement(float size, float normalizedPosition, int index)
	{
	}
}
