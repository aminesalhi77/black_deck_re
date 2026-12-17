using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Analytics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardInfoPopUp : BaseWindow, ICardInfoPopUp, ISubWindow, IAnalyticsWindow
{
	[Serializable]
	public class ViewModeSettings
	{
		public CardInfoViewMode mode;

		public float height;

		public float verticalOffset;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAutoEquipAndSkillsUpdateDelay_003Ed__91 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public CardInfoPopUp _003C_003E4__this;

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
	private static Action<IDeckCard> m_OnEquip;

	[CompilerGenerated]
	private static Action<IDeckCard> m_OnUnEquip;

	[CompilerGenerated]
	private static Action<IDeckCard> m_OnLevelUp;

	[CompilerGenerated]
	private static Action<IDeckCard> m_OnEvolve;

	[CompilerGenerated]
	private static Action<IDeckCard> m_OnAscension;

	[SerializeField]
	[Header("Unique")]
	private CardInfoPanelDynamicGrid cardInfoPanelDynamicGrid;

	[SerializeField]
	private GodsCardInfoPanelDynamicGrid godsCardInfoPanelDynamicGrid;

	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private GameObject equipState;

	[SerializeField]
	private GameObject unEquipState;

	[SerializeField]
	private GameObject equipUnEquipButtonState;

	[SerializeField]
	private GameObject actionPanelState;

	[SerializeField]
	private GameObject cardsBGState;

	[SerializeField]
	private GameObject godsBGState;

	[SerializeField]
	private GameObject bottomLineBlackState;

	[SerializeField]
	private GameObject godsNotCollectedState;

	[SerializeField]
	private CardUpgradeButtonsPanel upgradeButtonsPanel;

	[SerializeField]
	private RectTransform closeButtonRect;

	[SerializeField]
	private PageHorizontalEffectScroll scroll;

	[SerializeField]
	private RectTransform contentRectTransform;

	[SerializeField]
	private ViewModeSettings[] settings;

	[SerializeField]
	[Space]
	private FragmentSummonButtonsPanel fragmentSummonButtonsPanel;

	[SerializeField]
	private BattleCardEffectInfoPanel battleCardEffectInfoPanel;

	[SerializeField]
	private GameObject fragmentPanelState;

	[SerializeField]
	private FragmentSummonTransitionPanel fragmentTransitionPanel;

	[SerializeField]
	private TMP_Text godsNotCollectedText;

	[Space]
	[SerializeField]
	private GameObject codexTabsState;

	[SerializeField]
	private GameObject levelCapTabState;

	[SerializeField]
	private TabsPanel codexTabsPanel;

	[SerializeField]
	private GameObject tabInfoState;

	[SerializeField]
	private TMP_Text tabInfotext;

	private IFeatureDecks _featureDecks;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureFoil _featureFoil;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureTutorial _featureTutorial;

	private IFeatureSummon _featureSummon;

	private IDeckCard _deckCard;

	private CardInfoViewMode _viewMode;

	private bool _isGods;

	private bool _inDeckBuilder;

	private List<IDeckCard> _cards;

	private int _currentPage;

	private bool _isCardCollections;

	private bool _isShowReward;

	private bool _isAfterOpen;

	private bool _isSupportGods;

	private const float ButtonAnimTime = 0.1f;

	private Tween _buttonsAnimation;

	private Tween _closeButtonAnimation;

	private float _targetButtonScaleY;

	private bool _checkEquipHero;

	private bool _checkUnEquipHero;

	private IReadOnlyList<string> _checkEquipTags;

	private bool _isTopPanelNotNull;

	private ConfigEnums.CardInfoPage _tabPage;

	private const float MaxButtonScaleY = 1f;

	private int _lastUpdatePage;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public IDeckCard DeckCard => null;

	public CardInfoViewMode ViewMode => CardInfoViewMode.None;

	public IBattleCard BattleCardData => null;

	IReadOnlyDictionary<string, object> IAnalyticsWindow.ScreenShowAnalytics => null;

	public static event Action<IDeckCard> OnEquip
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<IDeckCard> OnUnEquip
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<IDeckCard> OnLevelUp
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<IDeckCard> OnEvolve
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<IDeckCard> OnAscension
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(IBattleCard battleCard, CardInfoViewMode viewMode, int altarHealth)
	{
	}

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode, bool inDeckBuilder = false, List<IDeckCard> cards = null, ConfigEnums.CardInfoPage tabPage = ConfigEnums.CardInfoPage.Start, bool checkEquipHero = false, IReadOnlyList<string> checkEquipTags = null, bool checkUnEquipHero = true)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void Reset()
	{
	}

	protected void SetShowReward(bool value)
	{
	}

	public override void OnBack()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void AfterClose()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public void ShowReward()
	{
	}

	private void OnCardDestroyed(string id)
	{
	}

	[AsyncStateMachine(typeof(_003CAutoEquipAndSkillsUpdateDelay_003Ed__91))]
	private UniTaskVoid AutoEquipAndSkillsUpdateDelay(CancellationToken token)
	{
		return default;
	}

	private void RefreshTopPanel()
	{
	}

	private void UpdateAutoEquipAndSkills()
	{
	}

	private void ResetButtonsAnimation()
	{
	}

	private void OnPageChanged(int page)
	{
	}

	private void SetCurrentPage(int page)
	{
	}

	private void UpdateCardVisualState()
	{
	}

	private void OnScrollChangeStart()
	{
	}

	private void OnScrollChangeEnd()
	{
	}

	public void OnEquipTap()
	{
	}

	public void OnUnEquipTap()
	{
	}

	public void OnLevelUpTap()
	{
	}

	public void OnEvolveTap()
	{
	}

	public void OnAscensionTap()
	{
	}

	public void OnPromoteTap()
	{
	}

	public void OnMakeFoilTap()
	{
	}

	public void OnFragmentSummonTap()
	{
	}

	public void OnGodsGetTap()
	{
	}

	public void OnGoFragmentSummonTap()
	{
	}

	public void OnTraitTap()
	{
	}

	private void UpdateCardData()
	{
	}

	private void Refresh()
	{
	}

	private List<IDeckCard> GetCurrentDeckCards()
	{
		return null;
	}

	private DeckBuilderWindow GetTopDeckBuilder()
	{
		return null;
	}

	private void OnCodexTabSelected(TabInfo tabInfo)
	{
	}

	public static void OnEquipInvoke(IDeckCard deckCard)
	{
	}
}
