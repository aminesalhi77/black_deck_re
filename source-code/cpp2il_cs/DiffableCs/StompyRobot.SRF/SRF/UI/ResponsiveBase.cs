namespace SRF.UI;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public abstract class ResponsiveBase : SRMonoBehaviour
{
	private bool _queueRefresh; //Field offset: 0x30

	protected RectTransform RectTransform
	{
		 get { } //Length: 96
	}

	protected ResponsiveBase() { }

	[ContextMenu("Refresh")]
	private void DoRefresh() { }

	protected RectTransform get_RectTransform() { }

	protected void OnEnable() { }

	protected void OnRectTransformDimensionsChange() { }

	protected abstract void Refresh() { }

	protected void Update() { }

}

