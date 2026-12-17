namespace BlackDeck.Data;

public abstract class DataFeatureBase : IDataFeature
{
	protected IDataPlayer _player;

	protected IDataContext _context;

	internal virtual void OnInitialize(IDataContext context)
	{
	}
}
