namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class AdBubbleTimerReduce : MonoBehaviour
{
	[SerializeField]
	private TMP_Text label; //Field offset: 0x20
	[SerializeField]
	private DefaultButton button; //Field offset: 0x28
	[SerializeField]
	private GameObject enableState; //Field offset: 0x30
	[SerializeField]
	private GameObject disableState; //Field offset: 0x38
	[SerializeField]
	private RectTransform popUpRect; //Field offset: 0x40
	[SerializeField]
	private GameObject adTicketIcon; //Field offset: 0x48
	[SerializeField]
	private GameObject adIcon; //Field offset: 0x50
	[SerializeField]
	private UnityEvent onClick; //Field offset: 0x58
	private TimeSpan _reward; //Field offset: 0x60
	private bool _isAdTicket; //Field offset: 0x68

	public bool Enable
	{
		 get { } //Length: 28
		 set { } //Length: 72
	}

	public UnityEvent OnClick
	{
		 get { } //Length: 8
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 100
	}

	public bool Visible
	{
		 get { } //Length: 32
		 set { } //Length: 40
	}

	public AdBubbleTimerReduce() { }

	public bool get_Enable() { }

	public UnityEvent get_OnClick() { }

	public RectTransform get_RectTransform() { }

	public bool get_Visible() { }

	private void OnButtonClick() { }

	public void set_Enable(bool value) { }

	public void set_Visible(bool value) { }

	public void SetReward(TimeSpan reward, bool isAdTicket) { }

	public void SetReward(string reward, bool showAdTicketIcon, bool showAdIcon) { }

	private void Start() { }

}

