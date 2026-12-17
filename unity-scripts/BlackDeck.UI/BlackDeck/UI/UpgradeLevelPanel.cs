using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class UpgradeLevelPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup addExpSliderState;

	[SerializeField]
	private CanvasGroup updateLevelState;

	[SerializeField]
	private TMP_Text craftedExpText;

	[SerializeField]
	private TMP_Text updateLevelText;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private Slider progressSlider;

	[SerializeField]
	private Slider addExpSlider;

	[SerializeField]
	private TMP_Text progressText;

	[SerializeField]
	private Image fillBottom;

	[SerializeField]
	private Image fillUp;

	[SerializeField]
	private Color greenBottom;

	[SerializeField]
	private Color greenTop;

	[SerializeField]
	private Color yellowBottom;

	[SerializeField]
	private Color yellowTop;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private IDeckCard _deckCard;

	private bool _isMaxReached;

	private float _sliderValue;

	private int _addExpSpeed;

	private int _targetExp;

	private int _startExp;

	private int _startLevel;

	private int _currentExp;

	private int _currentLevel;

	private int _totalExp;

	private const float AddExpTime = 1f;

	private bool IsMaxReached
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int StartExp => 0;

	public int TotalExp => 0;

	public void Setup(IDeckCard deckCard, SelectedPanel selectedPanel)
	{
	}

	public override void ResetElement()
	{
	}

	public void ResetExp()
	{
	}

	private void SetLevel(int inLevel, bool isUpdate)
	{
	}

	private void Update()
	{
	}

	private int ProcessExpToLevel(int inExp, out int maxExp, out int inCurrentLevel)
	{
		maxExp = default;
		inCurrentLevel = default;
		return 0;
	}

	private int GetTotalExp(List<CardUI> selectedCards)
	{
		return 0;
	}

	private void OnExpAdded(int newExp)
	{
	}

	private void OnCardSelected(SelectedPanel selectedPanel)
	{
	}
}
