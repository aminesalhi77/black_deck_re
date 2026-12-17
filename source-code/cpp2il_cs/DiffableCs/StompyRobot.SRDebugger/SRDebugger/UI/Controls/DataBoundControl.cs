namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public abstract class DataBoundControl : OptionsControlBase
{
	private bool _hasStarted; //Field offset: 0x48
	private bool _isReadOnly; //Field offset: 0x49
	private object _prevValue; //Field offset: 0x50
	private PropertyReference _prop; //Field offset: 0x58
	[CompilerGenerated]
	private string <PropertyName>k__BackingField; //Field offset: 0x60

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public PropertyReference Property
	{
		 get { } //Length: 8
	}

	public private string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected DataBoundControl() { }

	public void Bind(string propertyName, PropertyReference prop) { }

	public abstract bool CanBind(Type type, bool isReadOnly) { }

	public bool get_IsReadOnly() { }

	public PropertyReference get_Property() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	protected override void OnBind(string propertyName, Type t) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnValueChanged(PropertyReference property) { }

	protected abstract void OnValueUpdated(object newValue) { }

	public virtual void Refresh() { }

	[CompilerGenerated]
	private void set_PropertyName(string value) { }

	protected virtual void Start() { }

	protected void UpdateValue(object newValue) { }

}

