namespace BlackDeck;

public class LevelUpEquipmentRequest : BaseRequest<LevelUpEquipmentRequest, LevelUpEquipmentRequestResult>
{
	public ulong EquipmentId;

	public string? CardId;
}
