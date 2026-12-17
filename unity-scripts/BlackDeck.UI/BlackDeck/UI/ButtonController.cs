using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackDeck.UI;

[RequireComponent(typeof(CanvasRenderer))]
public abstract class ButtonController : Graphic, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private sealed class _003COnPressed_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ButtonController _003C_003E4__this;

		private float _003Cdelay_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003COnPressed_003Ed__43(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[Space]
	[SerializeField]
	private UnityEvent onClick;

	[SerializeField]
	private UnityEvent onPress;

	[SerializeField]
	private UnityEvent onPressed;

	[SerializeField]
	[Header("Pressed Options")]
	private bool isEqualPressedDelay;

	private bool _isPointerDown;

	private bool _longPressTriggered;

	private bool _longPressInvoke;

	private float _longTapPressBlockTime;

	private List<Graphic> _childrenGraphics;

	private IFeatureTutorial _featureTutorial;

	private IEnumerator _onPressedCoroutine;

	private IFeatureSentry? _featureSentry;

	private const float LONG_TAP_DELAY = 0.3f;

	private const float LONG_TAP_PRESSED_DELAY = 0.2f;

	private const float LONG_TAP_PRESSED_DELAY_DELTA = 0.015f;

	private const float LONG_TAP_PRESSED_DELAY_MIN = 0.03f;

	public bool IsEnable { get; private set; }

	public virtual bool IsIgnoreClick => false;

	public UnityEvent OnClick => null;

	public UnityEvent OnPress => null;

	public bool TapPressBlock { get; set; }

	public bool LongTapPressBlock { get; set; }

	public void SetEnable(bool enable)
	{
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
	}

	public virtual void OnPointerUp(PointerEventData eventData)
	{
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
	}

	protected override void Awake()
	{
	}

	private void Update()
	{
	}

	private bool StopPress()
	{
		return false;
	}

	private void StopPressedStopCoroutine()
	{
	}

	[IteratorStateMachine(typeof(_003COnPressed_003Ed__43))]
	private IEnumerator OnPressed()
	{
		return null;
	}

	private void SetChildrenRaycastTarget(bool value)
	{
	}

	private void GetChildrenGraphics()
	{
	}

	public void AddChildrenGraphics(Transform component)
	{
	}

	public void RemoveChildrenGraphics(Transform component)
	{
	}
}
