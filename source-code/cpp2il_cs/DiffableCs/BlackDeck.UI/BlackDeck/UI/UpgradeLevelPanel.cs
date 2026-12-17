namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeLevelPanel : BaseElement
{
	private const float AddExpTime = 1; //Field offset: 0x0
	[SerializeField]
	private CanvasGroup addExpSliderState; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup updateLevelState; //Field offset: 0x38
	[SerializeField]
	private TMP_Text craftedExpText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text updateLevelText; //Field offset: 0x48
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x50
	[SerializeField]
	private Slider progressSlider; //Field offset: 0x58
	[SerializeField]
	private Slider addExpSlider; //Field offset: 0x60
	[SerializeField]
	private TMP_Text progressText; //Field offset: 0x68
	[SerializeField]
	private Image fillBottom; //Field offset: 0x70
	[SerializeField]
	private Image fillUp; //Field offset: 0x78
	[SerializeField]
	private Color greenBottom; //Field offset: 0x80
	[SerializeField]
	private Color greenTop; //Field offset: 0x90
	[SerializeField]
	private Color yellowBottom; //Field offset: 0xA0
	[SerializeField]
	private Color yellowTop; //Field offset: 0xB0
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0xC0
	private IDeckCard _deckCard; //Field offset: 0xC8
	private bool _isMaxReached; //Field offset: 0xD0
	private float _sliderValue; //Field offset: 0xD4
	private int _addExpSpeed; //Field offset: 0xD8
	private int _targetExp; //Field offset: 0xDC
	private int _startExp; //Field offset: 0xE0
	private int _startLevel; //Field offset: 0xE4
	private int _currentExp; //Field offset: 0xE8
	private int _currentLevel; //Field offset: 0xEC
	private int _totalExp; //Field offset: 0xF0

	private bool IsMaxReached
	{
		private get { } //Length: 8
		private set { } //Length: 212
	}

	public int StartExp
	{
		 get { } //Length: 8
	}

	public int TotalExp
	{
		 get { } //Length: 8
	}

	public UpgradeLevelPanel() { }

	private bool get_IsMaxReached() { }

	public int get_StartExp() { }

	public int get_TotalExp() { }

	private int GetTotalExp(List<CardUI> selectedCards) { }

	private void OnCardSelected(SelectedPanel selectedPanel) { }

	private void OnExpAdded(int newExp) { }

	private int ProcessExpToLevel(int inExp, out int maxExp, out int inCurrentLevel) { }

	public virtual void ResetElement() { }

	public void ResetExp() { }

	private void set_IsMaxReached(bool value) { }

	private void SetLevel(int inLevel, bool isUpdate) { }

	public void Setup(IDeckCard deckCard, SelectedPanel selectedPanel) { }

	private void Update() { }

}

