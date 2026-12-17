namespace System.ComponentModel;

public abstract class InstanceCreationEditor
{

	public override string Text
	{
		 get { } //Length: 64
	}

	protected InstanceCreationEditor() { }

	public abstract object CreateInstance(ITypeDescriptorContext context, Type instanceType) { }

	public override string get_Text() { }

}

