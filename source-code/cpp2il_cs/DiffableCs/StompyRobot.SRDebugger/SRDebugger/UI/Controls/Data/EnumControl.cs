namespace SRDebugger.UI.Controls.Data;

[Nullable(0)]
[NullableContext(1)]
public class EnumControl : DataBoundControl
{
	private object _lastValue; //Field offset: 0x68
	private String[] _names; //Field offset: 0x70
	private Array _values; //Field offset: 0x78
	[RequiredField]
	public LayoutElement ContentLayoutElement; //Field offset: 0x80
	public GameObject[] DisableOnReadOnly; //Field offset: 0x88
	[RequiredField]
	public SRSpinner Spinner; //Field offset: 0x90
	[RequiredField]
	public Text Title; //Field offset: 0x98
	[RequiredField]
	public Text Value; //Field offset: 0xA0

	public EnumControl() { }

	public virtual bool CanBind(Type type, bool isReadOnly) { }

	public void GoToNext() { }

	public void GoToPrevious() { }

	protected virtual void OnBind(string propertyName, Type t) { }

	protected virtual void OnValueUpdated(object newValue) { }

	private void SetIndex(int i) { }

	protected virtual void Start() { }

}

