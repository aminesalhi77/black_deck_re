namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DonationInfoItem : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text donationText; //Field offset: 0x50

	public DonationInfoItem() { }

	public virtual void ResetElement() { }

	public void Setup(string donationText) { }

}

