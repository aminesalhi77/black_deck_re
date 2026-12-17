namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SellEquipmentsRequest : BaseRequest<SellEquipmentsRequest, DataSellEquipmentsRequestResult>
{
	public List<UInt64> EquipmentIds; //Field offset: 0x48

	public virtual string OperationId
	{
		 get { } //Length: 460
	}

	public SellEquipmentsRequest() { }

	public virtual string get_OperationId() { }

}

