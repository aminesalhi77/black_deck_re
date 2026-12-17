using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SelectCardFragmentPopUp : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestFragmentsHelpAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SelectCardFragmentPopUp _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollDelay_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public SelectCardFragmentPopUp _003C_003E4__this;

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

	[Space]
	[SerializeField]
	private RectTransform scrollContentRect;

	[SerializeField]
	private RectTransform scrollRect;

	[SerializeField]
	private RectTransform scrollTopArrowRect;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private GridLayoutGroup gridLayoutGroup;

	[SerializeField]
	[Space]
	private CanvasGroup descriptionPanelCanvasGroup;

	[SerializeField]
	private TMP_Text descriptionText;

	[Space]
	[SerializeField]
	private CanvasGroup legendarySundayPanelCanvasGroup;

	[SerializeField]
	private TMP_Text legendarySundayDescriptionText;

	[SerializeField]
	private TMP_Text legendarySundayTimerText;

	[SerializeField]
	private ScaleAnim legendarySundayIconGlowAnimation;

	[Space]
	[SerializeField]
	private GameObject noItemsPanel;

	[Space]
	[SerializeField]
	private SwapStateButton cardSortButton;

	[SerializeField]
	private CardsSortSwitcherPopUp cardsSortSwitcherPopUp;

	[SerializeField]
	[Space]
	private FilterStateButton filterStateButton;

	[SerializeField]
	private FilterSparringPitCardPopUp filterPopUp;

	private IConfig _config;

	private ILocalization _localization;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureGuilds _featureGuilds;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureTimer _featureTimer;

	private IFeatureRank _featureRank;

	private CardFragmentItem _selectedItem;

	private readonly List<CardFragmentItem> _cardFragmentItems;

	private DataTypes.CardsSortType _cardsSortType;

	private CardFilter _cardFilter;

	private readonly string _fragmentShardFormat;

	private readonly string _cardSpriteFormat;

	private int _rareLimit;

	private int _epicLimit;

	private int _legendaryLimit;

	private readonly float _baseScrollOffsetTop;

	private readonly float _legendarySundayScrollOffsetTop;

	private readonly int _defaultGridTopPadding;

	private readonly int _legendarySundayGridTopPadding;

	private readonly float _baseTopArrowOffsetY;

	private readonly float _legendarySundayTopArrowOffsetY;

	private readonly string _localizeKey;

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

	public void OnSortTap()
	{
	}

	public void OnFilterTap()
	{
	}

	public void OnConfirmRequestTap()
	{
	}

	private void Setup()
	{
	}

	private void OnTimerUpdated()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestFragmentsHelpAsync_003Ed__49))]
	private UniTaskVoid RequestFragmentsHelpAsync(CancellationToken token)
	{
		return default;
	}

	private void DataEventGuildLegendarySundayChangedHandler(IEventBase eventBase)
	{
	}

	private void OnFilterChanged(CardFilter cardFilter)
	{
	}

	private void OnCardTypeChanged(ConfigEnums.CardTypes cardType)
	{
	}

	private void OnFilterPopUpClose()
	{
	}

	private void OnSortSwitcherChanged(int sortTypeValue)
	{
	}

	private void OnSortSwitcherPopUpClose()
	{
	}

	private void SortItems()
	{
	}

	private int SortComparison(CardFragmentItem item1, CardFragmentItem item2)
	{
		return 0;
	}

	private void UpdateCardSortButton()
	{
	}

	private void UpdateFilterButton()
	{
	}

	private void ApplyFilters()
	{
	}

	[AsyncStateMachine(typeof(_003CScrollDelay_003Ed__61))]
	private UniTask ScrollDelay(CancellationToken token)
	{
		return default;
	}

	private void OnCardFragmentSelected(CardFragmentItem selectedItem)
	{
	}
}
