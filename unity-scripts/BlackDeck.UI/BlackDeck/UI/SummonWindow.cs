using System;
using System.Collections;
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

namespace BlackDeck.UI;

public class SummonWindow : BaseWindowWithData<SummonWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnSummonAsync_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonWindow _003C_003E4__this;

		public IDataEventSummon eventData;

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
	private struct _003COnSummonChip3dAsync_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SummonWindow _003C_003E4__this;

		public IDataEventSummon eventData;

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

	[CompilerGenerated]
	private sealed class _003CUpdateFeaturedTabAfterSecond_003Ed__96 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummonWindow _003C_003E4__this;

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
		public _003CUpdateFeaturedTabAfterSecond_003Ed__96(int _003C_003E1__state)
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

	[Header("Unique")]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private TMP_Text label;

	[Space]
	[SerializeField]
	private TabsPanel tabsPanel;

	[SerializeField]
	private List<SummonTypeTab> tabs;

	[SerializeField]
	[Space]
	private TMP_Text infoText;

	[Space]
	[SerializeField]
	private CanvasGroup backgroundState;

	[SerializeField]
	private CanvasGroup shadowState;

	[SerializeField]
	private CanvasGroup summonUiCanvasGroup;

	[SerializeField]
	private CanvasGroup skipCanvasGroup;

	[SerializeField]
	private SummonOneCardResult summonOneCardResult;

	[SerializeField]
	private SummonTenCardsResult summonTenCardsResult;

	[SerializeField]
	private SummonGuaranteedCounterPanel summonGuaranteedCounterPanel;

	[SerializeField]
	private SummonSnapScroll summonSnapScroll;

	[SerializeField]
	private SummonButtonsPanel buttonsPanel;

	[Space]
	[SerializeField]
	private DownloadImage backImage;

	[SerializeField]
	private Material fxMaterial;

	[SerializeField]
	private GameObject fxParticle;

	[SerializeField]
	[Space]
	private GameObject findButtonState;

	[SerializeField]
	private DownloadImage findIcon;

	[Space]
	[SerializeField]
	private FeaturedContainer featuredContainer;

	[Header("Live Ops Fields")]
	[SerializeField]
	private SummonLiveOpsPanel summonLiveOpsPanel;

	[SerializeField]
	private SummonIncreasedChancesPanel summonIncreasedChancesPanel;

	[SerializeField]
	private SummonIncreasedChancesPanel summonIncreasedChancesFooterPanel;

	[SerializeField]
	[Header("Fragment Summon Fields")]
	private FragmentSummonPanel fragmentSummonPanel;

	[SerializeField]
	private SummonTypeTab fragmentSummonTab;

	[SerializeField]
	private GameObject fragmentLockedTabState;

	[SerializeField]
	private RectTransform fragmentTabRect;

	[Header("Live Ops Summon")]
	[SerializeField]
	private SummonTypeTab liveOpsSummonTab;

	[SerializeField]
	private TimerBarUI liveOpsSummonTimerBar;

	[SerializeField]
	private GameObject titleBackgroundState;

	[SerializeField]
	private GameObject specialTitleBackgroundState;

	[SerializeField]
	private DownloadImage specialTitleBackground;

	[SerializeField]
	private SummonTooltipPanel summonTooltipPanel;

	[SerializeField]
	private SummonTooltipPanel fragmentTooltipPanel;

	[SerializeField]
	private float summonUiFadeDuration;

	[SerializeField]
	private float skipFadeShowDuration;

	[SerializeField]
	private float skipFadeHideDuration;

	public static bool SummonComplete;

	public static string LastSummonType;

	private IFeatureAlerts _featureAlerts;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureSummon _featureSummon;

	private IFeatureTutorial _featureTutorial;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureResources _featureResources;

	private IFeaturePlayer _featurePlayer;

	private IFeatureMail _featureMail;

	private IFeatureRank _featureRank;

	private IConfigLiveOpsEvent _liveOpsEvent;

	private IUI _ui;

	private Sprite _defaultBackSprite;

	private Tweener _backColorTwiner;

	private Tweener _fxColorTwiner;

	private readonly float _changeColorDuration;

	private Tween _skipAnimation;

	private Tween _showBackgroundTween;

	private int _tabIndex;

	private bool _is3DChip;

	private bool _canPurchaseChipsViaGems;

	private bool _isMultiplierSummonLiveOps;

	private bool _isGuaranteedCardLiveOps;

	private string _idMultiplier;

	private IRankLock _fragmentLock;

	private bool _isAdRewardStartedState;

	private string _liveOpsLocalizationKey;

	private SummonCardsResultBase? _currentSummonResult;

	private CancellationTokenSource _summonChip3dAnimationTokenSource;

	private Summon3dChipWidget _summon3dChipWidget;

	private Coroutine? _updateTabCoroutine;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	private string CurrentSummonType => null;

	private bool IsFragment => false;

	private bool IsFeaturedLiveOpsSummon => false;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	public override void OnVisible()
	{
	}

	private void TimerUpdatedHandler()
	{
	}

	protected override void AfterOpen()
	{
	}

	private void OnFragmentSummon(IConfigCard cardConfig)
	{
	}

	private void OnTabSelected(TabInfo tabInfo)
	{
	}

	private void SetTooltipPanel(bool isFragment)
	{
	}

	private void UpdateBackColors(Color summonColor)
	{
	}

	private void UpdateSummonGuaranteedCounterPanel()
	{
	}

	private void UpdateInfoText()
	{
	}

	private void OnLiveOpsStatusChanged(string eventId)
	{
	}

	[IteratorStateMachine(typeof(_003CUpdateFeaturedTabAfterSecond_003Ed__96))]
	private IEnumerator UpdateFeaturedTabAfterSecond()
	{
		return null;
	}

	private void UpdateSummonPanels()
	{
	}

	private void SetupFindButton(string chipCurrency)
	{
	}

	private void UpdateButtons()
	{
	}

	private void OnSummon(IDataEventSummon eventData)
	{
	}

	[AsyncStateMachine(typeof(_003COnSummonAsync_003Ed__101))]
	private UniTask OnSummonAsync(IDataEventSummon eventData)
	{
		return default;
	}

	private void OnSummonGateAsync(IDataEventSummon eventData)
	{
	}

	[AsyncStateMachine(typeof(_003COnSummonChip3dAsync_003Ed__103))]
	private UniTask OnSummonChip3dAsync(IDataEventSummon eventData, CancellationToken token)
	{
		return default;
	}

	public void OnSkipTap()
	{
	}

	private void SetupSummonResult(IReadOnlyList<ISummonItem> summonItems, bool isHideButton)
	{
	}

	private void OnShowCardsResult()
	{
	}

	private void OnShowUIResult()
	{
	}

	private void OnBackResult()
	{
	}

	private void ShowSkip()
	{
	}

	private void HideSkip()
	{
	}

	private void UpdateAlerts(int index)
	{
	}

	public void OnTabTap(int index)
	{
	}

	public void OnTabTap(string summonType)
	{
	}

	public void OnInfoButtonClick()
	{
	}

	public void OnFindButtonClick()
	{
	}

	public void OnFragmentLockedTap()
	{
	}

	private void OnAdRewardsSummonShowed()
	{
	}

	private bool SetupLiveOpsSummonTab(SummonTypeTab tab)
	{
		return false;
	}

	private IEnumerable<IDataSummonCard> GetLiveOpsSummonCard(string summonType)
	{
		return null;
	}

	private void Summon3dChipWidgetShow()
	{
	}

	private void Summon3dChipWidgetHide(bool fast = false)
	{
	}
}
