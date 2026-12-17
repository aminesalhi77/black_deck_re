namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGodsSummon : BaseRequest<DataRequestGodsSummon, DataResultGodsSummon>
{
	public int Amount; //Field offset: 0x48
	public ResourceType Resource; //Field offset: 0x4C
	public int Price; //Field offset: 0x50
	public List<String> TopPowerIds; //Field offset: 0x58
	public bool IsTutorial; //Field offset: 0x60
	public bool IsTest; //Field offset: 0x61

	public virtual string OperationId
	{
		 get { } //Length: 172
	}

	public DataRequestGodsSummon() { }

	public virtual string get_OperationId() { }

}

