namespace SRDebugger.UI.Other;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class FloatOverElement : UIBehaviour, ILayoutSelfController, ILayoutController
{
	[Nullable(1)]
	public RectTransform CopyFrom; //Field offset: 0x20
	private DrivenRectTransformTracker _tracker; //Field offset: 0x28

	public FloatOverElement() { }

	private void Copy() { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

}

