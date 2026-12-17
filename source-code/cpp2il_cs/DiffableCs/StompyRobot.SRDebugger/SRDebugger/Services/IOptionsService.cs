namespace SRDebugger.Services;

[NullableContext(1)]
public interface IOptionsService
{

	public event EventHandler OptionsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public ICollection<OptionDefinition> Options
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OptionsUpdated(EventHandler value) { }

	public void AddContainer(object obj) { }

	public void AddContainer(IOptionContainer optionContainer) { }

	public ICollection<OptionDefinition> get_Options() { }

	[CompilerGenerated]
	public void remove_OptionsUpdated(EventHandler value) { }

	public void RemoveContainer(object obj) { }

	public void RemoveContainer(IOptionContainer optionContainer) { }

	[Obsolete("Use IOptionsService.AddContainer instead.")]
	public void Scan(object obj) { }

}

