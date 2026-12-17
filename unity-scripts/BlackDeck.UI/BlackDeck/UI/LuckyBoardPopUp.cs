using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LuckyBoardPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSpin_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LuckyBoardPopUp _003C_003E4__this;

		public CancellationToken token;

		private int _003CrewardId_003E5__2;

		private UniTask<int>.Awaiter _003C_003Eu__1;

		private int _003CwinSlotId_003E5__3;

		private TaskAwaiter _003C_003Eu__2;

		private UniTask<BlackDeck.Data.DataRequestLuckyBoardSpinResult>.Awaiter _003C_003Eu__3;

		private UniTask.Awaiter _003C_003Eu__4;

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

	private readonly List<int> _winSlotsId;

	[Space]
	[SerializeField]
	private TMP_Text title;

	[SerializeField]
	private TMP_Text spinButtonLabel;

	[SerializeField]
	private TMP_Text chanceTitle;

	[SerializeField]
	private TMP_Text chanceLabel;

	[SerializeField]
	private TMP_Text skipButtonLabel;

	[Space]
	[SerializeField]
	private CanvasGroup bottomCanvasGroup;

	[SerializeField]
	private RectTransform spinButtonRect;

	[SerializeField]
	private GameObject skipButton;

	[SerializeField]
	private ParticleSystem fxUp;

	[SerializeField]
	private Image lightUp;

	[Space]
	[SerializeField]
	private LuckyBoardSlot[] slots;

	[SerializeField]
	private Image[] pointsGlow;

	[SerializeField]
	[Space]
	private ParticleSystem[] fireworks;

	private bool _isTouchAvailable;

	private IFeatureLuckyBoard _featureLuckyBoard;

	private IFeatureAdRewards _featureAdRewards;

	private List<int> _randomIds;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnSpinClick()
	{
	}

	public void OnSkipClick()
	{
	}

	public override void OnBack()
	{
	}

	[AsyncStateMachine(typeof(_003CSpin_003Ed__26))]
	public UniTask Spin(CancellationToken token)
	{
		return default;
	}

	private Tween CreatePointsTween(int winSlotId)
	{
		return null;
	}

	private Tween CreateSpinTween(int winSlotId)
	{
		return null;
	}

	private void UpdateBord()
	{
	}

	private UniTask ShowReward(IReadOnlyList<IDataModelItem> items, CancellationToken token)
	{
		return default;
	}

	public string GetSpinLabel()
	{
		return null;
	}

	private void SetChanceLabel(float value)
	{
	}

	private void SetChanceLabel(string localizationKey, Color color)
	{
	}

	private void SetChanceColor(Color color)
	{
	}
}
