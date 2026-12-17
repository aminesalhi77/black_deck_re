namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False, Inherited = False)]
public sealed class LicenseProviderAttribute : Attribute
{
	public static readonly LicenseProviderAttribute Default; //Field offset: 0x0
	private Type _licenseProviderType; //Field offset: 0x10
	private string _licenseProviderName; //Field offset: 0x18

	public Type LicenseProvider
	{
		 get { } //Length: 216
	}

	public virtual object TypeId
	{
		 get { } //Length: 188
	}

	private static LicenseProviderAttribute() { }

	public LicenseProviderAttribute() { }

	public LicenseProviderAttribute(string typeName) { }

	public LicenseProviderAttribute(Type type) { }

	public virtual bool Equals(object value) { }

	public Type get_LicenseProvider() { }

	public virtual object get_TypeId() { }

	public virtual int GetHashCode() { }

}

