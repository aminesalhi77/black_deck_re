using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class SummoningResultWindow : BaseWindow, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public SummoningResultWindow _003C_003E4__this;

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

	[Header("Unique")]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private RectTransform scrollContentRect;

	[SerializeField]
	private EffectScroll scrollRect;

	[SerializeField]
	[Space]
	private RectTransform adsBtn;

	[SerializeField]
	private GameObject adsEnableStateBtn;

	[SerializeField]
	private GameObject adsDisableStateBtn;

	[SerializeField]
	private GameObject adSkipTicketIcon;

	[SerializeField]
	private GameObject adRewardIcon;

	[SerializeField]
	private GameObject summonBtn;

	private readonly List<SummonCardUI> _summonCards;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureSummon _featureSummon;

	private IReadOnlyList<ISummonItem> _summonItems;

	private bool _isAdRewardAvailable;

	private bool _isClickEnabled;

	private bool _isWaitAdShowed;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void Setup(IReadOnlyList<ISummonItem> summonItems)
	{
	}

	public void AdsClick()
	{
	}

	public void SummonClick()
	{
	}

	public override void EnableCanvases()
	{
	}

	public override void DisableCanvases()
	{
	}

	private void SetupSummonAdsBtn()
	{
	}

	private void OnSummon(IDataEventSummon data)
	{
	}

	private void OnAdVideoAfterShowed(bool isShowed)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__31))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	private void Hide(bool animated, bool isCheckLootOverflow)
	{
	}
}
