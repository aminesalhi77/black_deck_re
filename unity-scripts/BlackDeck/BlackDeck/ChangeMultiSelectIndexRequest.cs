namespace BlackDeck;

public class ChangeMultiSelectIndexRequest : BaseRequest<ChangeMultiSelectIndexRequest, ChangeMultiSelectIndexRequestResult>
{
	public int MultiSelectAttackTypeIndex;

	public int MultiSelectFactionIndex;
}
