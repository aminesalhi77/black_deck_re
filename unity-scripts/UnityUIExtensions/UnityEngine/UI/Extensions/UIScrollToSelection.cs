using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UIScrollToSelection")]
[RequireComponent(typeof(ScrollRect))]
public class UIScrollToSelection : MonoBehaviour
{
	[Flags]
	public enum Axis
	{
		NONE = 0,
		HORIZONTAL = 1,
		VERTICAL = 0x10,
		ANY = HORIZONTAL | VERTICAL
	}

	[Flags]
	public enum MouseButton
	{
		NONE = 0,
		LEFT = 1,
		RIGHT = 0x10,
		MIDDLE = 0x100,
		ANY = LEFT | RIGHT | MIDDLE
	}

	public enum ScrollMethod
	{
		MOVE_TOWARDS = 0,
		LERP = 1
	}

	[CompilerGenerated]
	private sealed class _003CScrollToPosition_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIScrollToSelection _003C_003E4__this;

		public Vector2 targetPosition;

		public float speed;

		private Vector2 _003CcurrentPosition2D_003E5__2;

		private float _003ChorizontalSpeed_003E5__3;

		private float _003CverticalSpeed_003E5__4;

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
		public _003CScrollToPosition_003Ed__40(int _003C_003E1__state)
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

	[SerializeField]
	[Header("[ References ]")]
	[Tooltip("View (boundaries/mask) rect transform. Used to check if automatic scroll to selection is required.")]
	private RectTransform viewportRectTransform;

	[SerializeField]
	[Tooltip("Scroll rect used to reach selected element.")]
	private ScrollRect targetScrollRect;

	[Header("[ Scrolling ]")]
	[SerializeField]
	[Tooltip("Allow automatic scrolling only on these axes.")]
	private Axis scrollAxes;

	[SerializeField]
	[Tooltip("MOVE_TOWARDS: stiff movement, LERP: smoothed out movement")]
	private ScrollMethod usedScrollMethod;

	[SerializeField]
	private float scrollSpeed;

	[SerializeField]
	[Tooltip("Scroll speed used when element to select is out of \"JumpOffsetThreshold\" range")]
	[Space(5f)]
	private float endOfListJumpScrollSpeed;

	[Tooltip("If next element to scroll to is located over this screen percentage, use \"EndOfListJumpScrollSpeed\" to reach this element faster.")]
	[Range(0f, 1f)]
	[SerializeField]
	private float jumpOffsetThreshold;

	[Header("[ Input ]")]
	[SerializeField]
	private MouseButton cancelScrollMouseButtons;

	[SerializeField]
	private KeyCode[] cancelScrollKeys;

	private Vector3[] viewRectCorners;

	private Vector3[] selectedElementCorners;

	private RectTransform scrollRectContentTransform;

	private GameObject lastCheckedSelection;

	private Coroutine animationCoroutine;

	public RectTransform ViewRectTransform
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ScrollRect TargetScrollRect
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Axis ScrollAxes => Axis.NONE;

	public ScrollMethod UsedScrollMethod => ScrollMethod.MOVE_TOWARDS;

	public float ScrollSpeed => 0f;

	public float EndOfListJumpScrollSpeed => 0f;

	public float JumpOffsetThreshold => 0f;

	public MouseButton CancelScrollMouseButtons => MouseButton.NONE;

	public KeyCode[] CancelScrollKeys => null;

	protected void Awake()
	{
	}

	protected void LateUpdate()
	{
	}

	protected void Reset()
	{
	}

	private void ValidateReferences()
	{
	}

	private void TryToScrollToSelection()
	{
	}

	private void ScrollToSelection(GameObject selection)
	{
	}

	[IteratorStateMachine(typeof(_003CScrollToPosition_003Ed__40))]
	private IEnumerator ScrollToPosition(Vector2 targetPosition, float speed)
	{
		return null;
	}

	private bool CheckIfScrollInterrupted()
	{
		return false;
	}

	private float MoveTowardsValue(float from, float to, float delta, ScrollMethod method)
	{
		return 0f;
	}
}
