using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelIAP : DataRootModelBase, IDataModelIAP
{
	[JsonProperty("Purchases")]
	public List<DataPurchase> Purchases;

	[JsonIgnore]
	[ProtoMember(1, Name = "Purchases")]
	public List<DataPurchase> PurchasesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IDataPurchase GetLastPurchase(string productId)
	{
		return null;
	}

	internal void ClearPurchaseLoot(string productId)
	{
	}
}
