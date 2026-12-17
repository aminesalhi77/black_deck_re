namespace SRDebugger.UI.Controls.Data;

[Nullable(0)]
[NullableContext(1)]
public class BoolControl : DataBoundControl
{
	[RequiredField]
	public Text Title; //Field offset: 0x68
	[RequiredField]
	public Toggle Toggle; //Field offset: 0x70

	public BoolControl() { }

	public virtual bool CanBind(Type type, bool isReadOnly) { }

	protected virtual void OnBind(string propertyName, Type t) { }

	protected virtual void OnValueUpdated(object newValue) { }

	protected virtual void Start() { }

	private void ToggleOnValueChanged(bool isOn) { }

}

