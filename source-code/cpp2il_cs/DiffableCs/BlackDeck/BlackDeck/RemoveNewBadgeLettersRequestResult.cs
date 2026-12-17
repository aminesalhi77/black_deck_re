namespace BlackDeck;

public sealed class RemoveNewBadgeLettersRequestResult : BaseResult
{
	[Nullable(1)]
	public List<IDataModelLetter> NewBadgeChange; //Field offset: 0x18

	public RemoveNewBadgeLettersRequestResult() { }

}

