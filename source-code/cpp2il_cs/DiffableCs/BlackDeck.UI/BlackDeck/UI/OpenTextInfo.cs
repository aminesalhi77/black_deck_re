namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(TextMeshProUGUI))]
public class OpenTextInfo : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private TextMeshProUGUI _text; //Field offset: 0x20
	private Canvas _canvas; //Field offset: 0x28
	private readonly Dictionary<String, Action> _links; //Field offset: 0x30

	public OpenTextInfo() { }

	public void AddLinkAction(string linkId, Action action) { }

	private void Awake() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public void RemoveLink(string linkId) { }

}

