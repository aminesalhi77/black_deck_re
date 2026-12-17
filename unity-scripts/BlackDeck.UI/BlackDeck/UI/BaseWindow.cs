using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class BaseWindow : PoolElement, IBaseWindow, IPoolElement, ICleanNameProvider
{
	private class CanvasOrder
	{
		public Canvas canvas;

		public int order;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnDisableCanvases_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public BaseWindow _003C_003E4__this;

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

	[Header("General")]
	[SerializeField]
	protected RectTransform mainRect;

	[SerializeField]
	protected RectTransform popupRect;

	[SerializeField]
	protected Graphic backPanel;

	protected Canvas Canvas;

	protected CanvasScaler CanvasScaler;

	protected Camera MainCamera;

	private GameObject _gameObject;

	private Transform _transform;

	private RectTransform _rectTransform;

	private List<CanvasOrder> _canvases;

	private GraphicRaycaster _graphicRaycaster;

	private readonly Color _backPanelColorOn;

	private readonly Color _backPanelColorOff;

	protected bool NoUseTimeScale;

	private bool _isCanvasEnable;

	private bool _isAntiTapPanel;

	private Tween _fadeTween;

	private Tween _scaleTween;

	private Tween _timerTween;

	private DateTime _openWindowTime;

	private bool _isHideEnable;

	private readonly Vector3 _startAnimationScale;

	private readonly Color32 _startAnimationColorBackPanel;

	protected const float BackFadeEndValue = 0.85f;

	public TimeSpan WindowLiveTime { get; private set; }

	public bool Visible { get; private set; }

	public string Name => null;

	public abstract ConfigEnums.WindowType WindowType { get; }

	protected virtual ConfigEnums.SoundName SoundShow => ConfigEnums.SoundName.MusicGame;

	protected virtual ConfigEnums.SoundName SoundClose => ConfigEnums.SoundName.MusicGame;

	public override void OnCreate()
	{
	}

	public virtual void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}

	public virtual void AddData(WindowData data)
	{
	}

	public virtual void Hide(bool animated = true)
	{
	}

	private void HideWindow(bool animated = true)
	{
	}

	public void FastHide()
	{
	}

	protected virtual void OnOpen()
	{
	}

	public virtual void OnVisible()
	{
	}

	public virtual void OnBack()
	{
	}

	protected virtual void AfterOpen()
	{
	}

	protected virtual void OnClose()
	{
	}

	protected virtual void AfterClose()
	{
	}

	protected virtual void ResetWindow()
	{
	}

	protected virtual void AnimationShow(bool animated = true)
	{
	}

	protected virtual void AnimationHide(bool animated = true)
	{
	}

	protected void StopFadeAnimation()
	{
	}

	private void StopAnimations()
	{
	}

	public virtual void SetOrderCanvases(int order)
	{
	}

	public virtual void EnableCanvases()
	{
	}

	public virtual void DisableCanvases()
	{
	}

	public void SetParent(Transform parent, bool worldPositionStays = false)
	{
	}

	public void SetAsLastSibling()
	{
	}

	public void DisableFadeAnimation()
	{
	}

	[AsyncStateMachine(typeof(_003COnDisableCanvases_003Ed__63))]
	private UniTaskVoid OnDisableCanvases(CancellationToken token)
	{
		return default;
	}

	private void SetBaseFields()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void UpdateMainRectSize()
	{
	}
}
