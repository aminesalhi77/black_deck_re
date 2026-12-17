namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class ChangeMultiSelectIndexRequest : BaseRequest<ChangeMultiSelectIndexRequest, ChangeMultiSelectIndexRequestResult>
{
	public int MultiSelectAttackTypeIndex; //Field offset: 0x48
	public int MultiSelectFactionIndex; //Field offset: 0x4C

	public ChangeMultiSelectIndexRequest() { }

}

