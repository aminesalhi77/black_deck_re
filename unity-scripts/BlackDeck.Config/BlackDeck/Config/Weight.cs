using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[Serializable]
public class Weight : IWeight
{
	[SerializeField]
	[FormerlySerializedAs("_type")]
	private string type;

	[FormerlySerializedAs("_value")]
	[SerializeField]
	private int weight;

	public string Type => null;

	public int Value => 0;

	public Weight()
	{
	}

	public Weight(string type, int value)
	{
	}
}
