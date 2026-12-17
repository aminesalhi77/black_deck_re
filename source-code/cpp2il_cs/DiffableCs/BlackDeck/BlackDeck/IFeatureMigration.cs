namespace BlackDeck;

public interface IFeatureMigration : IFeature
{

	public bool IsNeedMigrate
	{
		 get { } //Length: 0
	}

	public bool get_IsNeedMigrate() { }

	[NullableContext(1)]
	public UniTask Migration(NetworkContext contextFrom, NetworkContext contextTo, CancellationToken token) { }

}

