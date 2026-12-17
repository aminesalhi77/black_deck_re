namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerFloorLine : PoolElement
{
	private const int DotCount = 15; //Field offset: 0x0
	[SerializeField]
	private RectTransform mainRect; //Field offset: 0x50
	[SerializeField]
	private LayoutElement layoutElement; //Field offset: 0x58
	[SerializeField]
	[Space]
	private List<GameObject> buttonStates; //Field offset: 0x60
	[SerializeField]
	private TMP_Text floorNumber; //Field offset: 0x68
	[SerializeField]
	[Space]
	private RectTransform dotsRoot; //Field offset: 0x70
	[SerializeField]
	[Space]
	private GameObject startPos; //Field offset: 0x78
	[SerializeField]
	[Space]
	private GameItem reward; //Field offset: 0x80
	[SerializeField]
	private GameObject doneIcon; //Field offset: 0x88
	[SerializeField]
	[Space]
	private TowerTimer timer; //Field offset: 0x90
	[SerializeField]
	[Space]
	private RectTransform currentButtonRect; //Field offset: 0x98
	[SerializeField]
	private Image currentButtonLight; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private AdBubbleTimerReduce adRewardBubble; //Field offset: 0xA8
	private readonly List<TowerDot> _towerDots; //Field offset: 0xB0
	private int _towerFloor; //Field offset: 0xB8
	private IFeatureTower _featureTower; //Field offset: 0xC0
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0xC8
	private Tween _currentButtonScaleTween; //Field offset: 0xD0
	private Tween _currentButtonLightTween; //Field offset: 0xD8
	private UniTask _adTowerStaminaTask; //Field offset: 0xE0

	public TowerFloorLine() { }

	[CompilerGenerated]
	private void <OnAdRewardClicked>b__29_0(bool isSuccess) { }

	private void ClearDots() { }

	private void DataEventResourceChangedHandler(IEventBase eventBase) { }

	private TowerButtonState GetState() { }

	public void OnAdRewardClicked() { }

	public void OnLevelClicked() { }

	private void OnRefreshTimerHandler(TimeSpan value) { }

	public virtual void OnReturnToPool() { }

	public void OnRewardClicked(RectTransform rectTransform) { }

	private void PlayCurrentAnimation() { }

	public virtual void ResetElement() { }

	public void SetAnchor(Vector2 value) { }

	public void Setup(int floorNum, IFeatureTower featureTower, bool fake = false) { }

	private void SetupDots(TowerButtonState state, int dotCount, bool fake = false) { }

	private void StopCurrentAnimation() { }

	private void UpdateReward(TowerButtonState state) { }

	private void UpdateTimer(TowerButtonState state) { }

}

