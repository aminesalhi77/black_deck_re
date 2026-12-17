using UnityEngine;

namespace BlackDeck;

public class SpriteNameAttribute : PropertyAttribute
{
	public enum IconsType
	{
		Ability = 0,
		Tribe = 1
	}

	public string Filter { get; }

	public SpriteNameAttribute()
	{
	}

	public SpriteNameAttribute(IconsType type)
	{
	}

	private string GetFilter(IconsType type)
	{
		return null;
	}
}
