namespace SRDebugger.Services;

[NullableContext(1)]
public interface IPinnedUIService
{

	public event Action<OptionDefinition, Boolean> OptionPinStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<RectTransform> OptionsCanvasCreated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsProfilerPinned
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OptionPinStateChanged(Action<OptionDefinition, Boolean> value) { }

	[CompilerGenerated]
	public void add_OptionsCanvasCreated(Action<RectTransform> value) { }

	public bool get_IsProfilerPinned() { }

	public bool HasPinned(OptionDefinition option) { }

	public void Pin(OptionDefinition option, int order = -1) { }

	[CompilerGenerated]
	public void remove_OptionPinStateChanged(Action<OptionDefinition, Boolean> value) { }

	[CompilerGenerated]
	public void remove_OptionsCanvasCreated(Action<RectTransform> value) { }

	public void set_IsProfilerPinned(bool value) { }

	public void Unpin(OptionDefinition option) { }

	public void UnpinAll() { }

}

