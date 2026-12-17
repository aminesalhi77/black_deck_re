namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
public static class OptionControlFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public OptionDefinition from; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <TryGetDataControlPrefab>b__0(DataBoundControl p) { }

	}

	[Nullable(0)]
	private struct OptionType
	{
		public readonly Type Type; //Field offset: 0x0
		public readonly bool IsReadyOnly; //Field offset: 0x8

		public OptionType(Type type, bool isReadyOnly) { }

		public bool Equals(OptionType other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

	}

	private static IList<DataBoundControl> _dataControlPrefabs; //Field offset: 0x0
	private static ActionControl _actionControlPrefab; //Field offset: 0x8
	private static readonly Dictionary<OptionType, DataBoundControl> TypeCache; //Field offset: 0x10

	private static OptionControlFactory() { }

	public static bool CanCreateControl(OptionDefinition from) { }

	private static ActionControl CreateActionControl(OptionDefinition from, string categoryPrefix = null) { }

	public static OptionsControlBase CreateControl(OptionDefinition from, string categoryPrefix = null) { }

	private static DataBoundControl CreateDataControl(OptionDefinition from, string categoryPrefix = null) { }

	private static void PopulateDataControlPrefabs() { }

	private static DataBoundControl TryGetDataControlPrefab(OptionDefinition from) { }

}

