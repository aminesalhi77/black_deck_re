namespace SRDebugger.UI.Controls.Data;

[Nullable(0)]
[NullableContext(1)]
public class ReadOnlyControl : DataBoundControl
{
	[RequiredField]
	public Text ValueText; //Field offset: 0x68
	[RequiredField]
	public Text Title; //Field offset: 0x70

	public ReadOnlyControl() { }

	public virtual bool CanBind(Type type, bool isReadOnly) { }

	protected virtual void OnBind(string propertyName, Type t) { }

	protected virtual void OnValueUpdated(object newValue) { }

	protected virtual void Start() { }

}

