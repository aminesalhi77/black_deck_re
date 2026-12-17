namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public class PropertyTabAttribute : Attribute
{
	private Type[] _tabClasses; //Field offset: 0x10
	private String[] _tabClassNames; //Field offset: 0x18
	[CompilerGenerated]
	private PropertyTabScope[] <TabScopes>k__BackingField; //Field offset: 0x20

	public Type[] TabClasses
	{
		 get { } //Length: 800
	}

	protected String[] TabClassNames
	{
		 get { } //Length: 116
	}

	public private PropertyTabScope[] TabScopes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PropertyTabAttribute() { }

	public PropertyTabAttribute(Type tabClass) { }

	public PropertyTabAttribute(string tabClassName) { }

	public PropertyTabAttribute(Type tabClass, PropertyTabScope tabScope) { }

	public PropertyTabAttribute(string tabClassName, PropertyTabScope tabScope) { }

	public virtual bool Equals(object other) { }

	public bool Equals(PropertyTabAttribute other) { }

	public Type[] get_TabClasses() { }

	protected String[] get_TabClassNames() { }

	[CompilerGenerated]
	public PropertyTabScope[] get_TabScopes() { }

	public virtual int GetHashCode() { }

	protected void InitializeArrays(String[] tabClassNames, PropertyTabScope[] tabScopes) { }

	protected void InitializeArrays(Type[] tabClasses, PropertyTabScope[] tabScopes) { }

	private void InitializeArrays(String[] tabClassNames, Type[] tabClasses, PropertyTabScope[] tabScopes) { }

	[CompilerGenerated]
	private void set_TabScopes(PropertyTabScope[] value) { }

}

