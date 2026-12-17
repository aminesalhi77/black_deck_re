namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI ScrollTo Selection XY")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(ScrollRect))]
public class UIScrollToSelectionXY : MonoBehaviour
{
	public float scrollSpeed; //Field offset: 0x20
	[SerializeField]
	private RectTransform layoutListGroup; //Field offset: 0x28
	private RectTransform targetScrollObject; //Field offset: 0x30
	private bool scrollToSelection; //Field offset: 0x38
	private RectTransform scrollWindow; //Field offset: 0x40
	private ScrollRect targetScrollRect; //Field offset: 0x48

	public UIScrollToSelectionXY() { }

	private void ScrollRectToLevelSelection() { }

	private void Start() { }

	private void Update() { }

}

