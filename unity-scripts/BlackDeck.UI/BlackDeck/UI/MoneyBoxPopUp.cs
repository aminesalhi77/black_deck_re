using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class MoneyBoxPopUp : AnimationBaseWindow<MoneyBoxPopUpData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CWaitUntilClosed_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoneyBoxPopUp _003C_003E4__this;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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
	private RectTransform moneyBoxTarget;

	[SerializeField]
	private RectTransform moneyBoxTransform;

	[SerializeField]
	private MoneyBoxProgressBar progressBar;

	[SerializeField]
	private CanvasGroup progressBarCanvasGroup;

	[SerializeField]
	private CanvasGroup moneyBoxCanvasGroup;

	private Tween _tween;

	private bool _isOpen;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	[AsyncStateMachine(typeof(_003CWaitUntilClosed_003Ed__9))]
	public UniTask WaitUntilClosed()
	{
		return default;
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void PlayAnimation()
	{
	}

	protected override void AfterOpen()
	{
	}

	private void Wait()
	{
	}

	private void StartHide()
	{
	}

	public void Skip()
	{
	}

	protected override void AnimationHide(bool animated = true)
	{
	}

	private Tween CreateProgressTween(float duration)
	{
		return null;
	}
}
