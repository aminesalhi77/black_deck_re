namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeSlotPopUp : BaseWindow
{
	private const ResourceType ResType = 2; //Field offset: 0x0
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x118
	[SerializeField]
	private TMP_Text speedText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text upgradePriceText; //Field offset: 0x128
	[SerializeField]
	private string statFormat; //Field offset: 0x130
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x138
	private int _slotIndex; //Field offset: 0x140
	private UniTask _upgradeSlot; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public UpgradeSlotPopUp() { }

	public virtual WindowType get_WindowType() { }

	private void OnResourceChanged(IEventBase eventBase) { }

	public void OnUpgradeTap() { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	public void Setup(int slotIndex) { }

	private void UpdateInfo() { }

	private void UpdatePrice() { }

}

