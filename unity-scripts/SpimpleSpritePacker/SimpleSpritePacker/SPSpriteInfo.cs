using System;
using UnityEngine;

namespace SimpleSpritePacker;

[Serializable]
public class SPSpriteInfo : IComparable<SPSpriteInfo>
{
	public UnityEngine.Object source;

	public long dateTime;

	public Sprite targetSprite;

	public string name => null;

	public Vector2 sizeForComparison => default;

	public int CompareTo(SPSpriteInfo other)
	{
		return 0;
	}
}
