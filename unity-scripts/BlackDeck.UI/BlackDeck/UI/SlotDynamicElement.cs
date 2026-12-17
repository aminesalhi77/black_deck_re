namespace BlackDeck.UI;

public class SlotDynamicElement : DynamicElement<SetItemSlot, IDataModelEquipment>
{
	private bool _isSelectState;

	private bool _isSoftFilterState;

	private bool _isCheckState;

	public bool IsSelectState => false;

	public bool IsSoftFilterState => false;

	public bool IsCheckState => false;

	protected override void OnSetupView(SetItemSlot slot)
	{
	}

	protected override void OnResetView(SetItemSlot slot)
	{
	}

	public void SetSelectState(bool isSelectState)
	{
	}

	public void SetSoftFilterState(bool isSoftFilterState)
	{
	}

	public void SetCheckState(bool isCheckState)
	{
	}
}
