namespace UnityEngine.Rendering.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DebugUIHandlerObjectList : DebugUIHandlerField<ObjectListField>
{
	private int m_Index; //Field offset: 0x88

	public DebugUIHandlerObjectList() { }

	public virtual void OnDecrement(bool fast) { }

	public virtual void OnIncrement(bool fast) { }

	internal virtual void SetWidget(Widget widget) { }

	public virtual void UpdateValueLabel() { }

}

