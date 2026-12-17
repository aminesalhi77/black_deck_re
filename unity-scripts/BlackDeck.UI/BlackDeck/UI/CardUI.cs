using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardUI : PoolElement
{
	[Serializable]
	public class CardDisabledStateGameObject
	{
		public CardDisabledState state;

		public GameObject stateObject;
	}

	[CompilerGenerated]
	private sealed class _003CShake_003Ed__170 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CardUI _003C_003E4__this;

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
		public _003CShake_003Ed__170(int _003C_003E1__state)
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
	private static Action<CardUI> m_OnCardTap;

	[CompilerGenerated]
	private static Action<CardUI> m_OnCardUnselectTap;

	private const float FadeDuration = 0.3f;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private StarsPanel starsPanel;

	[Space]
	[SerializeField]
	private TMP_Text levelText;

	[Space]
	[SerializeField]
	protected CardFakeUI cardFakeUI;

	[Space]
	[SerializeField]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private FractionIcon fractionIcon;

	[SerializeField]
	private UnitTypeIcon unitTypeIcon;

	[SerializeField]
	private CardHpBar cardHpBar;

	[SerializeField]
	private ArtifactsPictogram artifactsPictogram;

	[SerializeField]
	[Space]
	private GameObject cardActiveState;

	[SerializeField]
	private GameObject cardInactiveState;

	[SerializeField]
	private GameObject starsState;

	[SerializeField]
	private GameObject levelTextState;

	[SerializeField]
	protected GameObject powerState;

	[SerializeField]
	protected GameObject attackTypeState;

	[SerializeField]
	private GameObject rarityFrameState;

	[SerializeField]
	private GameObject usedInDecksState;

	[SerializeField]
	private GameObject usedInDecksNumbersState;

	[SerializeField]
	private GameObject selectedState;

	[SerializeField]
	protected GameObject newLabelState;

	[SerializeField]
	private GameObject fractionState;

	[SerializeField]
	private GameObject unitTypeState;

	[SerializeField]
	private GameObject foilState;

	[SerializeField]
	private GameObject classState;

	[Space]
	[SerializeField]
	private GameObject cardSkinsState;

	[SerializeField]
	private TMP_Text cardSkinsCountText;

	[Space]
	[SerializeField]
	private GameObject traitState;

	[SerializeField]
	private FoilCardIcon foilCardIcon;

	[SerializeField]
	private DownloadImage classIcon;

	[SerializeField]
	private TraitIcon traitIcon;

	[SerializeField]
	private GameObject artifactsPictogramState;

	[SerializeField]
	private GameObject countState;

	[SerializeField]
	private GameObject unselectButtonState;

	[SerializeField]
	private GameObject deadState;

	[Space]
	[SerializeField]
	private TMP_Text usedInDecksText;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private EmptyCard emptyCard;

	[SerializeField]
	[Space]
	private Image deckImage;

	[SerializeField]
	private Sprite deckNormalSprite;

	[SerializeField]
	private Sprite deckActiveSprite;

	[SerializeField]
	private DownloadImage disabledOtherFactionIcon;

	[SerializeField]
	private DownloadImage alreadyAttackedIcon;

	[SerializeField]
	protected GameObject disabledState;

	[SerializeField]
	private TutorialCardDeckBuilderItem tutorialItem;

	[SerializeField]
	private CardDisabledStateGameObject[] disabledStates;

	protected IFeatureCardCollection FeatureCardCollection;

	protected IFeatureGods FeatureGods;

	private IFeatureDecks _featureDecks;

	private IFeatureCardTraits _featureCardTraits;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureRank _featureRank;

	private IAbilityCard _abilityCard;

	private IEvolveCard _evolveCard;

	private IExpCard _expCard;

	private IResourceItem _resourceItem;

	private bool _isGods;

	private bool _isUsedEquipState;

	private bool _isOnlyVisibleState;

	private bool _isShakePlay;

	private Tween _shakeTween;

	private Tween _canvasGroupTween;

	private bool _isCollection;

	private bool _isUnitTypeState;

	private string _tutorialOverrideId;

	private int _selectDeckNumber;

	public ICardBase CardBase { get; private set; }

	public IDeckCard? DeckCard { get; private set; }

	public bool IsSelectedState => false;

	public bool IsUsedInDecksState { get; private set; }

	public bool IsUsedInDecksNumbersState { get; private set; }

	public bool IsHideState { get; private set; }

	public CardDisabledState DisabledState { get; private set; }

	public string DisabledOtherFaction { get; private set; }

	public bool IsDeckCard => false;

	public int Index { get; private set; }

	public string DeckName { get; set; }

	public List<string> UsedInDecksNumbers { get; set; }

	public bool IsCollection => false;

	public int SelectDeckNumber => 0;

	public IResourceItem ResourceItem => null;

	public IEvolveCard EvolveCard => null;

	public string TutorialOverrideId => null;

	public static event Action<CardUI> OnCardTap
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

	public static event Action<CardUI> OnCardUnselectTap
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

	public void SetIndex(int index)
	{
	}

	public override void OnCreate()
	{
	}

	public virtual void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false)
	{
	}

	public override void ResetElement()
	{
	}

	private void TryUnsubscribe()
	{
	}

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck)
	{
	}

	private void OnGodsCardChanged(IDeckCard deckCard)
	{
	}

	protected virtual void UpdateDataDeckCard()
	{
	}

	private void UpdateAbilityCard()
	{
	}

	private void UpdateEvolveCard()
	{
	}

	private void UpdateExpCard()
	{
	}

	private void UpdateResourceItem()
	{
	}

	public void CardTap()
	{
	}

	public void OnPressedTap()
	{
	}

	public void OnUnselectTap()
	{
	}

	public void SetSelectedState(bool isSelectedState)
	{
	}

	public void OpenInfoPopUp(CardInfoViewMode viewMode, bool inDeckBuilder = false, List<IDeckCard> cards = null, bool checkEquipHero = false, IReadOnlyList<string> checkEquipTags = null, bool checkUnEquipHero = true)
	{
	}

	public void AnimPlay()
	{
	}

	protected virtual void SetCardSprite(string? id)
	{
	}

	public string GetFullCardId()
	{
		return null;
	}

	public void SetHide(bool isHide)
	{
	}

	public void SetHideState(bool isHideState)
	{
	}

	public void OnEquipTap()
	{
	}

	private void AddToDeck(string deckId = null)
	{
	}

	private void RemovedFromDeck(string deckId = null)
	{
	}

	private bool IsUsedInAnyDeck()
	{
		return false;
	}

	public void AddRemoveUsedInDeck(bool isAdd, string deckId = null)
	{
	}

	public void UpdateUsedInDecks(bool isVisibleNumbers = true)
	{
	}

	public void ResetUsedInDeck(bool isResetVisible = true)
	{
	}

	public void SetUsedInDecksState(bool isUsedInDecksState)
	{
	}

	public void SetUsedInDecksNumbersState(bool isUsedInDecksNumbersState)
	{
	}

	public void SetUsedEquipState(bool isUsedEquipState)
	{
	}

	public virtual void SetDisabledState(CardDisabledState state)
	{
	}

	public void SetOnlyVisibleState(bool isVisible = true)
	{
	}

	public void SetEmptyCardBackground(int starCount)
	{
	}

	public void SetSelectDeckNumber(int selectDeckNumber)
	{
	}

	public bool IsEmpty()
	{
		return false;
	}

	public void UpdateCardData()
	{
	}

	public void SetLevelText(string text)
	{
	}

	private void UpdateButton()
	{
	}

	private void StartShake()
	{
	}

	private void StopAnimations()
	{
	}

	[IteratorStateMachine(typeof(_003CShake_003Ed__170))]
	private IEnumerator Shake()
	{
		return null;
	}

	private void ShakeAnim()
	{
	}

	protected virtual void DisabledStateSetActive(bool isActive)
	{
	}

	public void SetTutorialOverrideId(string tutorialOverrideId)
	{
	}

	public void SetDisabledOtherFaction(string disabledOtherFaction)
	{
	}
}
