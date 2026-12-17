using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class UnitsBucket : IUnitsBucket
{
	[SerializeField]
	private int bucketShift;

	[SerializeField]
	private string cardId;

	public int BucketShift => 0;

	public string CardId => null;

	public UnitsBucket(int bucketShift, string cardId)
	{
	}
}
