using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardUIUpgradeAfterBattle : PoolElement
{
	[SerializeField]
	private TMP_Text addExpText;

	[SerializeField]
	private TMP_Text maxLevelText;

	[SerializeField]
	private StarsPanel starsPanel;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private ExpProgressPanel levelProgressSlider;

	[SerializeField]
	private TMP_Text levelUpText;

	[SerializeField]
	private ParticlePlay levelUpFX;

	[SerializeField]
	[Space]
	private CardFakeUI card;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private GameObject damageState;

	[SerializeField]
	private Slider damageSlider;

	[SerializeField]
	private TMP_Text damageText;

	private ICardLevelProgress _cardLevelProgress;

	private IDeckCard _deckCard;

	private bool _isSetUp;

	private int _cardRank;

	private int _maxLevel;

	private Sequence _sequence;

	public void Setup(IDeckCard deckCard, ICardLevelProgress cardProgress, int damageMax, bool isShowDamage)
	{
	}

	public override void ResetElement()
	{
	}

	public void PlayAddExpAnimations(float delay)
	{
	}

	private void AddLevelUpFX(Sequence parentSequence)
	{
	}

	private void SetMaxLevelState()
	{
	}

	public void OnTap()
	{
	}
}
