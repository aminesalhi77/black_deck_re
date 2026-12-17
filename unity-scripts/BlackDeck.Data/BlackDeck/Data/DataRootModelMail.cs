using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelMail : DataRootModelBase
{
	[JsonProperty("Letters")]
	internal List<DataModelLetter> Letters;

	[ProtoMember(1, Name = "Letters")]
	[JsonIgnore]
	public List<DataModelLetter> LettersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
