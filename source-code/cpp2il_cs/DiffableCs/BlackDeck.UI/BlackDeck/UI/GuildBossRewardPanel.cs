namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossRewardPanel : BaseElement
{
	[SerializeField]
	private TMP_Text packageNameText; //Field offset: 0x30
	[SerializeField]
	private DownloadImage packageIcon; //Field offset: 0x38
	[SerializeField]
	private DownloadImage packageAdditionalIcon; //Field offset: 0x40
	[SerializeField]
	private GameObject normalState; //Field offset: 0x48
	[SerializeField]
	private GameObject activeState; //Field offset: 0x50
	private IFeaturePackage _featurePackage; //Field offset: 0x58
	private string _packageId; //Field offset: 0x60

	public GuildBossRewardPanel() { }

	public virtual void OnCreate() { }

	public void OnInfoTap() { }

	public virtual void ResetElement() { }

	public void SetActiveState(bool isActive) { }

	public void Setup(string packageId) { }

}

