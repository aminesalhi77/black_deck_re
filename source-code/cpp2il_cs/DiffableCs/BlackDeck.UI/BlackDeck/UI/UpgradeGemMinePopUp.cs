namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeGemMinePopUp : BaseWindow
{
	private const ResourceType ResType = 2; //Field offset: 0x0
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x118
	[SerializeField]
	private TMP_Text speedText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text capacityText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text buttonText; //Field offset: 0x130
	[SerializeField]
	private string statFormat; //Field offset: 0x138
	private IFeatureGemMine _featureGemMine; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public UpgradeGemMinePopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	public void OnUpgradeTap() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void UpdateInfo() { }

	private void UpdatePrice() { }

}

