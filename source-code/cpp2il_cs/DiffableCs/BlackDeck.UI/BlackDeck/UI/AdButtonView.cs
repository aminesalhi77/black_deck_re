namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AdButtonView : MonoBehaviour
{
	[SerializeField]
	private GameObject enableState; //Field offset: 0x20
	[SerializeField]
	private GameObject disableState; //Field offset: 0x28
	[SerializeField]
	private GameObject adIcon; //Field offset: 0x30
	[SerializeField]
	private GameObject adTicketIcon; //Field offset: 0x38

	public bool IsEnable
	{
		 get { } //Length: 28
	}

	public AdButtonView() { }

	public bool get_IsEnable() { }

	public void Setup(bool isEnable, bool isAdTicketAvailable) { }

}

