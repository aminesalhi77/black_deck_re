namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(2)]
public class EquipOrUnEquipEquipmentRequest : BaseRequest<EquipOrUnEquipEquipmentRequest, EquipOrUnEquipEquipmentRequestResult>
{
	public IReadOnlyList<UInt64> EquipEquipmentIds; //Field offset: 0x48
	public IReadOnlyList<UInt64> UnEquipEquipmentIds; //Field offset: 0x50
	[Nullable(1)]
	public string CardId; //Field offset: 0x58
	public bool IsDestroy; //Field offset: 0x60
	public bool IsAll; //Field offset: 0x61
	public EquipUnEquipEquipmentEventSource Source; //Field offset: 0x64

	public EquipOrUnEquipEquipmentRequest() { }

}

