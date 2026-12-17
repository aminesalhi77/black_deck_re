namespace BlackDeck;

[NullableContext(1)]
public interface ISeasonPlayerDataModel
{

	public IReadOnlyList<IDataModelLiveOps> GetActiveSeasonEvents() { }

}

