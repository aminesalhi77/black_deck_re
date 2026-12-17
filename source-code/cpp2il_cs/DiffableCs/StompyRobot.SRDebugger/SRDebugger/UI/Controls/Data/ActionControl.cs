namespace SRDebugger.UI.Controls.Data;

[Nullable(0)]
[NullableContext(1)]
public class ActionControl : OptionsControlBase
{
	private MethodReference _method; //Field offset: 0x48
	[RequiredField]
	public Button Button; //Field offset: 0x50
	[RequiredField]
	public Text Title; //Field offset: 0x58

	public MethodReference Method
	{
		 get { } //Length: 8
	}

	public ActionControl() { }

	private void ButtonOnClick() { }

	public MethodReference get_Method() { }

	public void SetMethod(string methodName, MethodReference method) { }

	protected virtual void Start() { }

}

