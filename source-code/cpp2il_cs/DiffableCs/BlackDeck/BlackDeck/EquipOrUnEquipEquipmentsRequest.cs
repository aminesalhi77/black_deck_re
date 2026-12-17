namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class EquipOrUnEquipEquipmentsRequest : BaseRequest<EquipOrUnEquipEquipmentsRequest, EquipOrUnEquipEquipmentsRequestResult>
{
	public IReadOnlyDictionary<String, IReadOnlyList`1<UInt64>> EquipEquipments; //Field offset: 0x48
	public IReadOnlyDictionary<String, IReadOnlyList`1<UInt64>> UnEquipEquipments; //Field offset: 0x50
	public EquipUnEquipEquipmentEventSource Source; //Field offset: 0x58

	public EquipOrUnEquipEquipmentsRequest() { }

}

