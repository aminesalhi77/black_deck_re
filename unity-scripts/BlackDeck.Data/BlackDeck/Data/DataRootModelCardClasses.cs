using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelCardClasses : DataRootModelBase, IDataModelCardClasses
{
	[JsonProperty("CardClasses")]
	internal List<DataModelCardClass> cardClasses;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCardClass> CardClasses => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "cardClasses")]
	public List<DataModelCardClass> cardClassesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int GetCardClassLevel(ConfigEnums.CardClassType classType)
	{
		return 0;
	}

	[JsonConstructor]
	public DataRootModelCardClasses()
	{
	}
}
