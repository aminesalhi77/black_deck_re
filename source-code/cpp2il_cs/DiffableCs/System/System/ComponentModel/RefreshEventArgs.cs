namespace System.ComponentModel;

public class RefreshEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly object <ComponentChanged>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type <TypeChanged>k__BackingField; //Field offset: 0x18

	public object ComponentChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type TypeChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RefreshEventArgs(object componentChanged) { }

	public RefreshEventArgs(Type typeChanged) { }

	[CompilerGenerated]
	public object get_ComponentChanged() { }

	[CompilerGenerated]
	public Type get_TypeChanged() { }

}

