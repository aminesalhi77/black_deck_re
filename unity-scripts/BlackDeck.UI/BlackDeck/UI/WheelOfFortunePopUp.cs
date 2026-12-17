using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class WheelOfFortunePopUp : BaseWindowWithData<WheelOfFortunePopUpData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CChangeWheel_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelOfFortunePopUp _003C_003E4__this;

		private bool _003CisGoldState_003E5__2;

		private TaskAwaiter _003C_003Eu__1;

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
	private struct _003CSpinAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelOfFortunePopUp _003C_003E4__this;

		public CancellationToken token;

		private DataRequestWheelOfFortuneSpin _003Crequest_003E5__2;

		private UniTask<DataRequestWheelOfFortuneSpin>.Awaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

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
	private DownloadImage wheelBackSilverImage;

	[SerializeField]
	private DownloadImage wheelBackGoldImage;

	[SerializeField]
	private WheelOfFortuneReward[] rewards;

	[SerializeField]
	private Transform[] wheels;

	[SerializeField]
	private Transform[] staticOrientationObjects;

	[SerializeField]
	private Image winSector;

	[SerializeField]
	private TimerUI timer;

	[Space]
	[SerializeField]
	private float duration;

	[SerializeField]
	private int rpm;

	[SerializeField]
	private float changeDuration;

	[SerializeField]
	private AnimationCurve easing;

	[Space]
	[SerializeField]
	private GameObject[] silverItems;

	[SerializeField]
	private GameObject[] goldItems;

	[Space]
	[SerializeField]
	private Transform wheelContainer;

	[SerializeField]
	private CanvasGroup bottomContainer;

	[SerializeField]
	private Transform closeButtonTransform;

	[Space]
	[SerializeField]
	private TMP_Text title;

	[SerializeField]
	private TMP_Text subtitle;

	[SerializeField]
	private TMP_Text silverSpinButtonLabel;

	[SerializeField]
	private TMP_Text goldSpinButtonLabel;

	[SerializeField]
	private TMP_Text goldSpinButtonPrice;

	[SerializeField]
	private TMP_Text timerLabel;

	[SerializeField]
	[Space]
	private ParticleSystem[] fireworks;

	private WheelOfFortuneShineEffect _shineEffect;

	private bool _isGoldSate;

	private UniTask _spinTask;

	private IFeatureWheelOfFortune _featureWheelOfFortune;

	private IFeatureTutorial _featureTutorial;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void Spin()
	{
	}

	public void ShowInfoPopUp()
	{
	}

	[AsyncStateMachine(typeof(_003CSpinAsync_003Ed__37))]
	private UniTask SpinAsync(CancellationToken token)
	{
		return default;
	}

	private void SetupRewards(bool isGoldState)
	{
	}

	private Tween CreateSpinTween(Vector3 endValue)
	{
		return null;
	}

	public override void Hide(bool animated = true)
	{
	}

	private UniTask ShowReward(IReadOnlyList<IDataModelItem> items, CancellationToken token)
	{
		return default;
	}

	private void OnRefreshTimerHandler(TimeSpan time)
	{
	}

	[AsyncStateMachine(typeof(_003CChangeWheel_003Ed__43))]
	private UniTask ChangeWheel()
	{
		return default;
	}

	private void SetState(bool isGoldState)
	{
	}

	private bool IsGoldSate()
	{
		return false;
	}

	private Tween CreateHideTween()
	{
		return null;
	}

	private Tween CreateShowTween()
	{
		return null;
	}

	private Tween CreateSoundTween(float angle)
	{
		return null;
	}

	private void OnTweenUpdate()
	{
	}
}
