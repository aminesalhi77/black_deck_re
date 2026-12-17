using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public abstract class SheetScheme
{
	private readonly Dictionary<string, int> _propertyIndex;

	public string SheetName { get; }

	public Type ObjectType { get; }

	public Dictionary<string, int> PropertyIndex => null;

	public Vector2Int? Size { get; set; }

	public int Offest { get; set; }

	internal SheetScheme(Type objectType, string sheetName)
	{
	}

	internal void SetPropertyIndex(string fieldName, int index, int line)
	{
	}

	internal void AddLine(int line)
	{
	}
}
public class SheetScheme<T> : SheetScheme
{
	public SheetScheme(string sheetName)
		: base(null, null)
	{
	}
}
