using System;
using System.Collections.Generic;
using SRDebugger.UI.Controls;
using SRDebugger.UI.Controls.Data;

namespace SRDebugger.Internal;

public static class OptionControlFactory
{
	private struct OptionType(Type type, bool isReadyOnly)
	{
		public readonly Type Type = null;

		public readonly bool IsReadyOnly = false;

		public bool Equals(OptionType other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private static IList<DataBoundControl> _dataControlPrefabs;

	private static ActionControl _actionControlPrefab;

	private static readonly Dictionary<OptionType, DataBoundControl> TypeCache;

	public static bool CanCreateControl(OptionDefinition from)
	{
		return false;
	}

	public static OptionsControlBase CreateControl(OptionDefinition from, string categoryPrefix = null)
	{
		return null;
	}

	private static void PopulateDataControlPrefabs()
	{
	}

	private static ActionControl CreateActionControl(OptionDefinition from, string categoryPrefix = null)
	{
		return null;
	}

	private static DataBoundControl CreateDataControl(OptionDefinition from, string categoryPrefix = null)
	{
		return null;
	}

	private static DataBoundControl TryGetDataControlPrefab(OptionDefinition from)
	{
		return null;
	}
}
