namespace BlackDeck;

public interface IEditorModule : IModule
{

	[NullableContext(1)]
	public void ResetLiveOpsLeaderboard(string liveOpsId) { }

}

