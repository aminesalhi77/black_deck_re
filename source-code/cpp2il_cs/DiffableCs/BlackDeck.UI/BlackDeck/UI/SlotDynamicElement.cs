namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SlotDynamicElement : DynamicElement<SetItemSlot, IDataModelEquipment>
{
	private bool _isSelectState; //Field offset: 0x3C
	private bool _isSoftFilterState; //Field offset: 0x3D
	private bool _isCheckState; //Field offset: 0x3E

	public bool IsCheckState
	{
		 get { } //Length: 104
	}

	public bool IsSelectState
	{
		 get { } //Length: 104
	}

	public bool IsSoftFilterState
	{
		 get { } //Length: 104
	}

	public SlotDynamicElement() { }

	public bool get_IsCheckState() { }

	public bool get_IsSelectState() { }

	public bool get_IsSoftFilterState() { }

	protected virtual void OnResetView(SetItemSlot slot) { }

	protected virtual void OnSetupView(SetItemSlot slot) { }

	public void SetCheckState(bool isCheckState) { }

	public void SetSelectState(bool isSelectState) { }

	public void SetSoftFilterState(bool isSoftFilterState) { }

}

