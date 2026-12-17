namespace UnityEngine.Localization.SmartFormat.Core.Formatting;

[Nullable(0)]
[NullableContext(1)]
public class FormatCache
{
	[CompilerGenerated]
	private Format <Format>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<String, Object> <CachedObjects>k__BackingField; //Field offset: 0x18
	public LocalizationTable Table; //Field offset: 0x20
	[CompilerGenerated]
	private IVariableGroup <LocalVariables>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly List<IVariableValueChanged> <VariableTriggers>k__BackingField; //Field offset: 0x30

	public Dictionary<String, Object> CachedObjects
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Format Format
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IVariableGroup LocalVariables
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<IVariableValueChanged> VariableTriggers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FormatCache() { }

	[CompilerGenerated]
	public Dictionary<String, Object> get_CachedObjects() { }

	[CompilerGenerated]
	public Format get_Format() { }

	[CompilerGenerated]
	public IVariableGroup get_LocalVariables() { }

	[CompilerGenerated]
	public List<IVariableValueChanged> get_VariableTriggers() { }

	[CompilerGenerated]
	public void set_Format(Format value) { }

	[CompilerGenerated]
	public void set_LocalVariables(IVariableGroup value) { }

}

