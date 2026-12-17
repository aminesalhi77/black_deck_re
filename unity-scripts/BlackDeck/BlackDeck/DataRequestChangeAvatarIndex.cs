namespace BlackDeck;

public class DataRequestChangeAvatarIndex : BaseRequest<DataRequestChangeAvatarIndex, DataResultChangeAvatarIndex>
{
	public int AvatarIndex;

	public bool IsUserChanged;
}
