namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WheelOfFortuneWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform wheel; //Field offset: 0x20
	[SerializeField]
	private RectTransform wingRight; //Field offset: 0x28
	[SerializeField]
	private RectTransform wingLeft; //Field offset: 0x30
	[SerializeField]
	private Image winSector; //Field offset: 0x38
	private IFeatureWheelOfFortune _featureWheelOfFortune; //Field offset: 0x40
	private IFeaturePlayer _featurePlayer; //Field offset: 0x48
	private Tween _tween; //Field offset: 0x50
	public Action OnUpdate; //Field offset: 0x58

	public WheelOfFortuneWidget() { }

	private Tween CreateTween() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPlayerRankChangedHandler(int rank) { }

	public void ShowWheelOfFortune() { }

	public void Start() { }

}

