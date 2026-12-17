using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TutorialWindow : BaseWindow, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCleanupAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TutorialWindow _003C_003E4__this;

		public CancellationToken token;

		private List<(bool, TutorialItem)> _003Citems_003E5__2;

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
	private struct _003CSetup_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TutorialWindow _003C_003E4__this;

		public IConfigTutorialStep step;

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
	protected Graphic backPanel2;

	private const float _ANIMATION_DURATION = 0.25f;

	private readonly List<(bool, TutorialItem)> _items;

	private readonly List<PoolElement> _elements;

	private IConfigTutorialStep _step;

	private bool _isOpened;

	private Tween _fadeTween;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public bool IsAnimated { get; private set; }

	public override void OnCreate()
	{
	}

	public override void OnBack()
	{
	}

	private void Cleanup()
	{
	}

	[AsyncStateMachine(typeof(_003CCleanupAsync_003Ed__15))]
	private UniTask CleanupAsync(CancellationToken token)
	{
		return default;
	}

	public void RemoveCanvases()
	{
	}

	private List<TutorialItem> GetItems(Camera cam)
	{
		return null;
	}

	protected override void AnimationShow(bool animated = true)
	{
	}

	protected override void AnimationHide(bool animated = true)
	{
	}

	private bool HasItems(IReadOnlyList<TutorialItem> uiItems, IReadOnlyList<IConfigTutorialItem> configItems)
	{
		return false;
	}

	public bool IsNeedSetup(IConfigTutorialStep step)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CSetup_003Ed__23))]
	public UniTask Setup(IConfigTutorialStep step, CancellationToken token)
	{
		return default;
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}
}
