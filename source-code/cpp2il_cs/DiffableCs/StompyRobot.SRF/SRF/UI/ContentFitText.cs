namespace SRF.UI;

[AddComponentMenu("SRF/UI/Content Fit Text")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class ContentFitText : UIBehaviour, ILayoutElement
{
	[Nullable(1)]
	public SRText CopySource; //Field offset: 0x20
	public Vector2 Padding; //Field offset: 0x28

	public override float flexibleHeight
	{
		 get { } //Length: 144
	}

	public override float flexibleWidth
	{
		 get { } //Length: 144
	}

	public override int layoutPriority
	{
		 get { } //Length: 8
	}

	public override float minHeight
	{
		 get { } //Length: 144
	}

	public override float minWidth
	{
		 get { } //Length: 144
	}

	public override float preferredHeight
	{
		 get { } //Length: 144
	}

	public override float preferredWidth
	{
		 get { } //Length: 144
	}

	public ContentFitText() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	[NullableContext(1)]
	private void CopySourceOnLayoutDirty(SRText srText) { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public override int get_layoutPriority() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

	protected virtual void OnBeforeTransformParentChanged() { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnTransformParentChanged() { }

	protected void SetDirty() { }

}

