namespace System.ComponentModel;

[ComVisible(True)]
public abstract class MemberDescriptor
{
	private string name; //Field offset: 0x10
	private string displayName; //Field offset: 0x18
	private int nameHash; //Field offset: 0x20
	private AttributeCollection attributeCollection; //Field offset: 0x28
	private Attribute[] attributes; //Field offset: 0x30
	private Attribute[] originalAttributes; //Field offset: 0x38
	private bool attributesFiltered; //Field offset: 0x40
	private bool attributesFilled; //Field offset: 0x41
	private int metadataVersion; //Field offset: 0x44
	private string category; //Field offset: 0x48
	private string description; //Field offset: 0x50
	private object lockCookie; //Field offset: 0x58

	protected override Attribute[] AttributeArray
	{
		 get { } //Length: 32
		 set { } //Length: 244
	}

	public override AttributeCollection Attributes
	{
		 get { } //Length: 256
	}

	public override string Category
	{
		 get { } //Length: 276
	}

	public override string Description
	{
		 get { } //Length: 280
	}

	public override bool DesignTimeOnly
	{
		 get { } //Length: 244
	}

	public override string DisplayName
	{
		 get { } //Length: 296
	}

	public override bool IsBrowsable
	{
		 get { } //Length: 224
	}

	public override string Name
	{
		 get { } //Length: 80
	}

	protected override int NameHashCode
	{
		 get { } //Length: 8
	}

	protected MemberDescriptor(string name) { }

	protected MemberDescriptor(string name, Attribute[] attributes) { }

	protected MemberDescriptor(MemberDescriptor descr) { }

	protected MemberDescriptor(MemberDescriptor oldMemberDescriptor, Attribute[] newAttributes) { }

	private void CheckAttributesValid() { }

	protected override AttributeCollection CreateAttributeCollection() { }

	public virtual bool Equals(object obj) { }

	protected override void FillAttributes(IList attributeList) { }

	private void FilterAttributesIfNeeded() { }

	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType, bool publicOnly) { }

	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType) { }

	protected override Attribute[] get_AttributeArray() { }

	public override AttributeCollection get_Attributes() { }

	public override string get_Category() { }

	public override string get_Description() { }

	public override bool get_DesignTimeOnly() { }

	public override string get_DisplayName() { }

	public override bool get_IsBrowsable() { }

	public override string get_Name() { }

	protected override int get_NameHashCode() { }

	public virtual int GetHashCode() { }

	protected override object GetInvocationTarget(Type type, object instance) { }

	[Obsolete("This method has been deprecated. Use GetInvocationTarget instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
	protected static object GetInvokee(Type componentClass, object component) { }

	protected static ISite GetSite(object component) { }

	protected override void set_AttributeArray(Attribute[] value) { }

}

