namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SubscriptionBonusLabel : BaseElement
{
	[Nullable(0)]
	internal struct Data
	{
		public bool isGoldenText; //Field offset: 0x0
		public string spriteName; //Field offset: 0x8
		public string text; //Field offset: 0x10

	}

	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text label; //Field offset: 0x38

	public TMP_Text Label
	{
		 get { } //Length: 8
	}

	public SubscriptionBonusLabel() { }

	public TMP_Text get_Label() { }

	public virtual void ResetElement() { }

	public void Setup(string spriteName, string text) { }

	public void Setup(Data data) { }

}

