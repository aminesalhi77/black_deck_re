namespace System.ComponentModel;

public abstract class ComponentEditor
{

	protected ComponentEditor() { }

	public abstract bool EditComponent(ITypeDescriptorContext context, object component) { }

	public bool EditComponent(object component) { }

}

