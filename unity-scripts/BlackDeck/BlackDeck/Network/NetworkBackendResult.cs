using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace BlackDeck.Network;

[Serializable]
public abstract class NetworkBackendResult : INetworkResult
{
	public string Key;

	[JsonProperty("Code")]
	private string CodeAsString;

	public string ErrorDescription;

	public long TimeClient;

	public long TimeServer;

	public string ServerVersion;

	[JsonIgnore]
	public NetworkCode Code { get; set; }

	[JsonIgnore]
	public bool IsOk => false;

	[OnDeserialized]
	internal void OnDeserializingMethod(StreamingContext context)
	{
	}

	[OnSerializing]
	internal void OnSerializingMethod(StreamingContext context)
	{
	}
}
