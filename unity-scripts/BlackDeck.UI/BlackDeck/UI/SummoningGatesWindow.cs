using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class SummoningGatesWindow : BaseWindowWithData<SummoningGatesWindowData>
{
	[CompilerGenerated]
	private sealed class _003CAnimationGate_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummoningGatesWindow _003C_003E4__this;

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
		public _003CAnimationGate_003Ed__34(int _003C_003E1__state)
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
	private sealed class _003CAnimationGateClose_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummoningGatesWindow _003C_003E4__this;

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
		public _003CAnimationGateClose_003Ed__39(int _003C_003E1__state)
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
	private sealed class _003CAnimationGateFast_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummoningGatesWindow _003C_003E4__this;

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
		public _003CAnimationGateFast_003Ed__35(int _003C_003E1__state)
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
	private sealed class _003CAnimationGateFinish_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummoningGatesWindow _003C_003E4__this;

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
		public _003CAnimationGateFinish_003Ed__37(int _003C_003E1__state)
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
	private sealed class _003CAnimationGateFinishFast_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummoningGatesWindow _003C_003E4__this;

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
		public _003CAnimationGateFinishFast_003Ed__38(int _003C_003E1__state)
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
	private sealed class _003CAnimationGateFull_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummoningGatesWindow _003C_003E4__this;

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
		public _003CAnimationGateFull_003Ed__36(int _003C_003E1__state)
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
	[Header("Unique")]
	private GameObject antiTapPanel;

	[Space]
	[SerializeField]
	protected RectTransform cardRoot;

	[SerializeField]
	[Space]
	private CanvasGroup skipButtonCanvas;

	[SerializeField]
	[Space]
	private ParticlePlay staticFX;

	[SerializeField]
	private ParticlePlay spawnFX;

	[SerializeField]
	private ParticlePlay explosionFX;

	private IFeatureTutorial _featureTutorial;

	protected int _count;

	private int _startCount;

	private bool _start;

	private bool _close;

	private IEnumerator _animationGate;

	private IEnumerator _animationGateFast;

	private IEnumerator _animationGateFull;

	private IEnumerator _animationGateFinish;

	private IEnumerator _animationGateFinishFast;

	private IEnumerator _animationGateClose;

	protected SummonCardBaseUI _card;

	private AudioSource _audioSource;

	private Tween _skipBtnTween;

	private bool _skipAvailable;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected ISummonItem CurrentItem => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected virtual void SetupOnCreate()
	{
	}

	private void SetupOnOpen()
	{
	}

	private void StartAnimation()
	{
	}

	private void AnimationFinish()
	{
	}

	private void AnimationClose()
	{
	}

	[IteratorStateMachine(typeof(_003CAnimationGate_003Ed__34))]
	private IEnumerator AnimationGate()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAnimationGateFast_003Ed__35))]
	private IEnumerator AnimationGateFast()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAnimationGateFull_003Ed__36))]
	private IEnumerator AnimationGateFull()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAnimationGateFinish_003Ed__37))]
	private IEnumerator AnimationGateFinish()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAnimationGateFinishFast_003Ed__38))]
	private IEnumerator AnimationGateFinishFast()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CAnimationGateClose_003Ed__39))]
	private IEnumerator AnimationGateClose()
	{
		return null;
	}

	private void AnimationGateCloseFast()
	{
	}

	protected virtual void ShowSummoningResult()
	{
	}

	protected virtual void ShowCard()
	{
	}

	protected virtual void HideCard(bool fast = false)
	{
	}

	public void OnScreenClick()
	{
	}

	public void OnSkipClick()
	{
	}

	private void StartCoroutine(ref IEnumerator saveRoutine, IEnumerator targetRoutine)
	{
	}

	private void StopCoroutine(ref IEnumerator routine)
	{
	}
}
