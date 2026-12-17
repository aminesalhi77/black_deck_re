namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildLevelFeatureItem : PoolElement
{
	[SerializeField]
	private GameObject shopSlotState; //Field offset: 0x50
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x58
	[SerializeField]
	[Space]
	private RectTransform buttonRect; //Field offset: 0x60
	[SerializeField]
	private GameObject collectedState; //Field offset: 0x68
	[SerializeField]
	private GameObject collectedMarkState; //Field offset: 0x70
	[SerializeField]
	[Space]
	protected ParticlePlay appendFx; //Field offset: 0x78
	private Sequence _startAnimation; //Field offset: 0x80

	public GuildLevelFeatureItem() { }

	[CompilerGenerated]
	private void <ShowAnimation>b__13_0() { }

	public virtual void ResetElement() { }

	public void SetCollectedMarkState(bool isCollected) { }

	public void SetCollectedState(bool isCollected) { }

	public void SetDescriptionText(string text) { }

	public void SetupShopSlot(bool isShowAnimation = false) { }

	private void ShowAnimation() { }

	public void ShowInfo() { }

}

