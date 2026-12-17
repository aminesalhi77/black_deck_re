namespace GooglePlayGames.BasicApi.SavedGame;

public sealed class ConflictCallback : MulticastDelegate
{

	public ConflictCallback(object object, IntPtr method) { }

	[NullableContext(1)]
	public override IAsyncResult BeginInvoke(IConflictResolver resolver, ISavedGameMetadata original, Byte[] originalData, ISavedGameMetadata unmerged, Byte[] unmergedData, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(IConflictResolver resolver, ISavedGameMetadata original, Byte[] originalData, ISavedGameMetadata unmerged, Byte[] unmergedData) { }

}

