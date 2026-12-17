namespace SRDebugger;

[Nullable(0)]
[NullableContext(1)]
public sealed class DynamicOptionContainer : IOptionContainer
{
	private readonly List<OptionDefinition> _options; //Field offset: 0x10
	private readonly IList<OptionDefinition> _optionsReadOnly; //Field offset: 0x18
	[CompilerGenerated]
	private Action<OptionDefinition> OptionAdded; //Field offset: 0x20
	[CompilerGenerated]
	private Action<OptionDefinition> OptionRemoved; //Field offset: 0x28

	public override event Action<OptionDefinition> OptionAdded
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<OptionDefinition> OptionRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override bool IsDynamic
	{
		 get { } //Length: 8
	}

	public IList<OptionDefinition> Options
	{
		 get { } //Length: 8
	}

	public DynamicOptionContainer() { }

	[CompilerGenerated]
	public override void add_OptionAdded(Action<OptionDefinition> value) { }

	[CompilerGenerated]
	public override void add_OptionRemoved(Action<OptionDefinition> value) { }

	public void AddOption(OptionDefinition option) { }

	public override bool get_IsDynamic() { }

	public IList<OptionDefinition> get_Options() { }

	[CompilerGenerated]
	public override void remove_OptionAdded(Action<OptionDefinition> value) { }

	[CompilerGenerated]
	public override void remove_OptionRemoved(Action<OptionDefinition> value) { }

	public bool RemoveOption(OptionDefinition option) { }

	private override IEnumerable<OptionDefinition> SRDebugger.IOptionContainer.GetOptions() { }

}

