namespace GooglePlayGames.BasicApi.SavedGame;

[NullableContext(1)]
public interface IConflictResolver
{

	public void ChooseMetadata(ISavedGameMetadata chosenMetadata) { }

	public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, Byte[] updatedData) { }

}

