namespace SRF.UI;

[AddComponentMenu("SRF/UI/Scroll To Bottom Behaviour")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class ScrollToBottomBehaviour : MonoBehaviour
{
	[SerializeField]
	private ScrollRect _scrollRect; //Field offset: 0x20
	[SerializeField]
	private CanvasGroup _canvasGroup; //Field offset: 0x28
	[SerializeField]
	private bool _scrollToTop; //Field offset: 0x30

	public ScrollToBottomBehaviour() { }

	private void OnEnable() { }

	private void OnScrollRectValueChanged(Vector2 position) { }

	private void Refresh() { }

	private void SetVisible(bool truth) { }

	public void Start() { }

	public void Trigger() { }

}

