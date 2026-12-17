using System;
using SRF.Helpers;

namespace SRDebugger;

public sealed class OptionDefinition
{
	public string Name { get; private set; }

	public string Category { get; private set; }

	public int SortPriority { get; private set; }

	public bool IsMethod => false;

	public bool IsProperty => false;

	public MethodReference Method { get; private set; }

	public PropertyReference Property { get; private set; }

	private OptionDefinition(string name, string category, int sortPriority)
	{
	}

	public OptionDefinition(string name, string category, int sortPriority, MethodReference method)
	{
	}

	public OptionDefinition(string name, string category, int sortPriority, PropertyReference property)
	{
	}

	public static OptionDefinition FromMethod(string name, Action callback, string category = "Default", int sortPriority = 0)
	{
		return null;
	}

	public static OptionDefinition Create<T>(string name, Func<T> getter, Action<T> setter = null, string category = "Default", int sortPriority = 0) where T : notnull
	{
		return null;
	}
}
