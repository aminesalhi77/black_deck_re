namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGuildFragmentsHelp : BaseRequest<DataRequestGuildFragmentsHelp, DataResultGuildFragmentsHelp>
{
	public string MessageId; //Field offset: 0x48
	public string CardId; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildFragmentsHelp() { }

	public DataRequestGuildFragmentsHelp(string messageId, string cardId) { }

}

