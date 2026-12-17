namespace SRF.Helpers;

[Nullable(0)]
[NullableContext(1)]
public sealed class PropertyReference
{
	[CompilerGenerated]
	private sealed class <>c__23
	{
		[Nullable(0)]
		public static readonly <>c__23<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Attribute, Boolean> <>9__23_0; //Field offset: 0x0

		private static <>c__23`1() { }

		public <>c__23`1() { }

		[NullableContext(0)]
		internal bool <GetAttribute>b__23_0(Attribute p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public object target; //Field offset: 0x10
		[Nullable(0)]
		public PropertyInfo property; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal object <.ctor>b__0() { }

		internal void <.ctor>b__1(object v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public Action<T> setter; //Field offset: 0x0
		[Nullable(0)]
		public Func<T> getter; //Field offset: 0x0

		public <>c__DisplayClass9_0`1() { }

		internal void <FromLambda>b__0(object o) { }

		internal object <FromLambda>b__1() { }

	}

	[CanBeNull]
	private readonly PropertyInfo _property; //Field offset: 0x10
	[CanBeNull]
	private readonly object _target; //Field offset: 0x18
	[CanBeNull]
	private readonly Attribute[] _attributes; //Field offset: 0x20
	[CanBeNull]
	private readonly Func<Object> _getter; //Field offset: 0x28
	[CanBeNull]
	private readonly Action<Object> _setter; //Field offset: 0x30
	[CanBeNull]
	private List<PropertyValueChangedHandler> _valueChangedListeners; //Field offset: 0x38
	[CompilerGenerated]
	private Type <PropertyType>k__BackingField; //Field offset: 0x40

	public event PropertyValueChangedHandler ValueChanged
	{
		 add { } //Length: 584
		 remove { } //Length: 420
	}

	public bool CanRead
	{
		 get { } //Length: 16
	}

	public bool CanWrite
	{
		 get { } //Length: 16
	}

	public private Type PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PropertyReference(object target, PropertyInfo property) { }

	public PropertyReference(Type type, Func<Object> getter = null, Action<Object> setter = null, Attribute[] attributes = null) { }

	public void add_ValueChanged(PropertyValueChangedHandler value) { }

	public static PropertyReference FromLambda(Func<T> getter, Action<T> setter = null, Attribute[] attributes) { }

	public bool get_CanRead() { }

	public bool get_CanWrite() { }

	[CompilerGenerated]
	public Type get_PropertyType() { }

	public T GetAttribute() { }

	public object GetValue() { }

	public void NotifyValueChanged() { }

	private void OnTargetPropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public void remove_ValueChanged(PropertyValueChangedHandler value) { }

	[CompilerGenerated]
	private void set_PropertyType(Type value) { }

	public void SetValue(object value) { }

	public virtual string ToString() { }

}

