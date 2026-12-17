using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class DataOperation : IDataOperation
{
	[JsonProperty("id")]
	private string _id;

	[JsonProperty("values")]
	private readonly Dictionary<string, long> values;

	public string Id => null;

	public IReadOnlyDictionary<string, long> Values => null;

	[JsonConstructor]
	public DataOperation()
	{
	}

	public DataOperation(string id)
	{
	}

	public void AddValue(string key, long value)
	{
	}
}
