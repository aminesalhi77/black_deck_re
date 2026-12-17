namespace UnityEngine.Rendering.UI;

[Nullable(0)]
[NullableContext(1)]
public class DebugUIHandlerObject : DebugUIHandlerWidget
{
	public Text nameLabel; //Field offset: 0x60
	public Text valueLabel; //Field offset: 0x68

	public DebugUIHandlerObject() { }

	public virtual void OnDeselection() { }

	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal virtual void SetWidget(Widget widget) { }

}

