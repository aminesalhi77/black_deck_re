namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AdIcon : MonoBehaviour
{
	[SerializeField]
	private GameObject adIcon; //Field offset: 0x20
	[SerializeField]
	private GameObject adTicketIcon; //Field offset: 0x28

	public AdIcon() { }

	private void OnEnable() { }

}

