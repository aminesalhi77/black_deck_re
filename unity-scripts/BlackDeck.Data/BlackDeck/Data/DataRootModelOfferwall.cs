using System;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelOfferwall : DataRootModelBase, IDataModelOfferwall
{
	[JsonProperty("LastOpenPopupTime")]
	public string LastOpenPopupTime;

	[ProtoMember(1, Name = "LastOpenPopupTime")]
	[JsonIgnore]
	public string LastOpenPopupTimeProto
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
	string IDataModelOfferwall.LastOpenPopupTime => null;
}
