namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelMail : DataRootModelBase
{
	[JsonProperty("Letters")]
	internal List<DataModelLetter> Letters; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Letters")]
	public List<DataModelLetter> LettersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelMail() { }

	public List<DataModelLetter> get_LettersProto() { }

	public void set_LettersProto(List<DataModelLetter> value) { }

}

