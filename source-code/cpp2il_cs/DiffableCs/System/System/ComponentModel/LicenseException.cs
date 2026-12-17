namespace System.ComponentModel;

public class LicenseException : SystemException
{
	private Type type; //Field offset: 0x90
	private object instance; //Field offset: 0x98

	public Type LicensedType
	{
		 get { } //Length: 8
	}

	public LicenseException(Type type) { }

	public LicenseException(Type type, object instance) { }

	public LicenseException(Type type, object instance, string message) { }

	public LicenseException(Type type, object instance, string message, Exception innerException) { }

	protected LicenseException(SerializationInfo info, StreamingContext context) { }

	public Type get_LicensedType() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

