namespace UnityEngine.Rendering.UI;

[Nullable(0)]
[NullableContext(1)]
public class DebugUIHandlerVBox : DebugUIHandlerWidget
{
	private DebugUIHandlerContainer m_Container; //Field offset: 0x60

	public DebugUIHandlerVBox() { }

	public virtual DebugUIHandlerWidget Next() { }

	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	internal virtual void SetWidget(Widget widget) { }

}

