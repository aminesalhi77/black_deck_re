namespace SRDebugger;

[NullableContext(1)]
public interface IOptionContainer
{

	public event Action<OptionDefinition> OptionAdded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<OptionDefinition> OptionRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsDynamic
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OptionAdded(Action<OptionDefinition> value) { }

	[CompilerGenerated]
	public void add_OptionRemoved(Action<OptionDefinition> value) { }

	public bool get_IsDynamic() { }

	public IEnumerable<OptionDefinition> GetOptions() { }

	[CompilerGenerated]
	public void remove_OptionAdded(Action<OptionDefinition> value) { }

	[CompilerGenerated]
	public void remove_OptionRemoved(Action<OptionDefinition> value) { }

}

