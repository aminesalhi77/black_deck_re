namespace BlackDeck.Tutorial;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestTutorialCheatComplete : BaseRequest<DataRequestTutorialCheatComplete, DataResultTutorialCheatComplete>
{
	public List<String> CompleteTutorials; //Field offset: 0x48
	public List<String> UnCompleteTutorials; //Field offset: 0x50

	public DataRequestTutorialCheatComplete() { }

}

