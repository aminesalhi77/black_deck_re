namespace SRDebugger.UI.Controls.Data;

[Nullable(0)]
[NullableContext(1)]
public class StringControl : DataBoundControl
{
	[RequiredField]
	public InputField InputField; //Field offset: 0x68
	[RequiredField]
	public Text Title; //Field offset: 0x70

	public StringControl() { }

	public virtual bool CanBind(Type type, bool isReadOnly) { }

	protected virtual void OnBind(string propertyName, Type t) { }

	private void OnValueChanged(string newValue) { }

	protected virtual void OnValueUpdated(object newValue) { }

	protected virtual void Start() { }

}

