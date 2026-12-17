namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(2)]
public class LevelUpEquipmentRequest : BaseRequest<LevelUpEquipmentRequest, LevelUpEquipmentRequestResult>
{
	public ulong EquipmentId; //Field offset: 0x48
	public string CardId; //Field offset: 0x50

	public LevelUpEquipmentRequest() { }

}

