namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
public class InstallerTypeAttribute : Attribute
{
	private string _typeName; //Field offset: 0x10

	public override Type InstallerType
	{
		 get { } //Length: 136
	}

	public InstallerTypeAttribute(Type installerType) { }

	public InstallerTypeAttribute(string typeName) { }

	public virtual bool Equals(object obj) { }

	public override Type get_InstallerType() { }

	public virtual int GetHashCode() { }

}

