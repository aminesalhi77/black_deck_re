namespace System.ComponentModel;

[Obsolete("This interface has been deprecated. Add a TypeDescriptionProvider to handle type TypeDescriptor.ComObjectType instead.  https://go.microsoft.com/fwlink/?linkid=14202")]
public interface IComNativeDescriptorHandler
{

	public AttributeCollection GetAttributes(object component) { }

	public string GetClassName(object component) { }

	public TypeConverter GetConverter(object component) { }

	public EventDescriptor GetDefaultEvent(object component) { }

	public PropertyDescriptor GetDefaultProperty(object component) { }

	public object GetEditor(object component, Type baseEditorType) { }

	public EventDescriptorCollection GetEvents(object component) { }

	public EventDescriptorCollection GetEvents(object component, Attribute[] attributes) { }

	public string GetName(object component) { }

	public PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes) { }

	public object GetPropertyValue(object component, string propertyName, ref bool success) { }

	public object GetPropertyValue(object component, int dispid, ref bool success) { }

}

