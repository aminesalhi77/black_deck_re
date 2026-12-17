namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(2)]
internal class ResolvedMethod
{
	[CompilerGenerated]
	private MethodBase <MethodBase>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <DeclaringType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsAsync>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsLambda>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private ResolvedParameter <ReturnParameter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Int32> <Ordinal>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <GenericArguments>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Type[] <ResolvedGenericArguments>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private MethodBase <SubMethodBase>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <SubMethod>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private EnumerableIList<ResolvedParameter> <Parameters>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private EnumerableIList<ResolvedParameter> <SubMethodParameters>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private int <RecurseCount>k__BackingField; //Field offset: 0x70

	public Type DeclaringType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string GenericArguments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsAsync
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsLambda
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public MethodBase MethodBase
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> Ordinal
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public EnumerableIList<ResolvedParameter> Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public internal int RecurseCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Type[] ResolvedGenericArguments
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ResolvedParameter ReturnParameter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string SubMethod
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MethodBase SubMethodBase
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public EnumerableIList<ResolvedParameter> SubMethodParameters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public ResolvedMethod() { }

	[NullableContext(1)]
	public StringBuilder Append(StringBuilder builder, bool fullName) { }

	[NullableContext(1)]
	public StringBuilder Append(StringBuilder builder) { }

	[NullableContext(1)]
	private StringBuilder AppendDeclaringTypeName(StringBuilder builder, bool fullName = true) { }

	[CompilerGenerated]
	public Type get_DeclaringType() { }

	[CompilerGenerated]
	public string get_GenericArguments() { }

	[CompilerGenerated]
	public bool get_IsAsync() { }

	[CompilerGenerated]
	public bool get_IsLambda() { }

	[CompilerGenerated]
	public MethodBase get_MethodBase() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Ordinal() { }

	[CompilerGenerated]
	public EnumerableIList<ResolvedParameter> get_Parameters() { }

	[CompilerGenerated]
	public int get_RecurseCount() { }

	[CompilerGenerated]
	public ResolvedParameter get_ReturnParameter() { }

	[CompilerGenerated]
	public string get_SubMethod() { }

	[CompilerGenerated]
	public MethodBase get_SubMethodBase() { }

	[CompilerGenerated]
	public EnumerableIList<ResolvedParameter> get_SubMethodParameters() { }

	[NullableContext(1)]
	internal bool IsSequentialEquivalent(ResolvedMethod obj) { }

	[CompilerGenerated]
	public void set_DeclaringType(Type value) { }

	[CompilerGenerated]
	public void set_GenericArguments(string value) { }

	[CompilerGenerated]
	public void set_IsAsync(bool value) { }

	[CompilerGenerated]
	public void set_IsLambda(bool value) { }

	[CompilerGenerated]
	public void set_MethodBase(MethodBase value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Ordinal(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_Parameters(EnumerableIList<ResolvedParameter> value) { }

	[CompilerGenerated]
	internal void set_RecurseCount(int value) { }

	[CompilerGenerated]
	public void set_ResolvedGenericArguments(Type[] value) { }

	[CompilerGenerated]
	public void set_ReturnParameter(ResolvedParameter value) { }

	[CompilerGenerated]
	public void set_SubMethod(string value) { }

	[CompilerGenerated]
	public void set_SubMethodBase(MethodBase value) { }

	[CompilerGenerated]
	public void set_SubMethodParameters(EnumerableIList<ResolvedParameter> value) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

