using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildDonation : DataModelBase, IDataModelGuildsDonation
{
	[JsonProperty("userName")]
	internal string userName;

	[JsonProperty("count")]
	internal int count;

	string IDataModelGuildsDonation.UserName => null;

	int IDataModelGuildsDonation.Count => 0;

	[ProtoMember(1, Name = "userName")]
	[JsonIgnore]
	public string UserNameProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "count")]
	public int CountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelGuildDonation()
	{
	}

	public DataModelGuildDonation(string name, int count)
	{
	}
}
