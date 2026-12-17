using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SayKitInternal;

public class UISayKitToast : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFade_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float startAlpha;

		public float fadeDuration;

		public float endAlpha;

		public CanvasGroup cGroup;

		private float _003CstartTime_003E5__2;

		private float _003Calpha_003E5__3;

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
		public _003CFade_003Ed__9(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CFadeInOut_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UISayKitToast _003C_003E4__this;

		public float fadeDuration;

		public float toastDuration;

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
		public _003CFadeInOut_003Ed__8(int _003C_003E1__state)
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
	private CanvasGroup uiCanvasGroup;

	[SerializeField]
	private VerticalLayoutGroup uiContentVerticalLayoutGroup;

	[SerializeField]
	private Image uiImage;

	[SerializeField]
	private Text uiText;

	[Range(0.1f, 0.8f)]
	[SerializeField]
	private float fadeDuration;

	private const int MaxTextLength = 300;

	private void Awake()
	{
	}

	public void Show(string text, float duration, Color color, ToastPosition position)
	{
	}

	[IteratorStateMachine(typeof(_003CFadeInOut_003Ed__8))]
	private IEnumerator FadeInOut(float toastDuration, float fadeDuration)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFade_003Ed__9))]
	private IEnumerator Fade(CanvasGroup cGroup, float startAlpha, float endAlpha, float fadeDuration)
	{
		return null;
	}

	public void Dismiss()
	{
	}

	private void OnDestroy()
	{
	}
}
