namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SafeAreaController : MonoBehaviour
{
	private static List<RectTransform> _orderedSafeAreaList; //Field offset: 0x0
	private RectTransform _panel; //Field offset: 0x20
	private CanvasScaler _canvasScaler; //Field offset: 0x28
	private Rect _lastSafeArea; //Field offset: 0x30

	[Nullable(2)]
	public static RectTransform TopMostSafeArea
	{
		[NullableContext(2)]
		 get { } //Length: 200
	}

	private static SafeAreaController() { }

	public SafeAreaController() { }

	private void ApplySafeArea(Rect rect) { }

	private void ApplySafeAreaAnchor(Rect rect) { }

	private void ApplySafeAreaScale(Rect rect) { }

	private void Awake() { }

	[NullableContext(2)]
	public static RectTransform get_TopMostSafeArea() { }

	private Rect GetSafeArea() { }

	private bool Initialization() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Refresh() { }

}

