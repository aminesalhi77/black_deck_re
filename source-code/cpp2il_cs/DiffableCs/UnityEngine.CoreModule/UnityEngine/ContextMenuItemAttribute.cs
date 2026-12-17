namespace UnityEngine;

[AttributeUsage(AttributeTargets::Field (256), Inherited = True, AllowMultiple = True)]
public class ContextMenuItemAttribute : PropertyAttribute
{
	public readonly string name; //Field offset: 0x10
	public readonly string function; //Field offset: 0x18

	public ContextMenuItemAttribute(string name, string function) { }

}

