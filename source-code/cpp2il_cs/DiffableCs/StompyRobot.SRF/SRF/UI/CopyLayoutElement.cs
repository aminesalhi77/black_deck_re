namespace SRF.UI;

[AddComponentMenu("SRF/UI/Copy Layout Element")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class CopyLayoutElement : UIBehaviour, ILayoutElement
{
	public bool CopyMinHeight; //Field offset: 0x20
	public bool CopyMinWidth; //Field offset: 0x21
	public bool CopyPreferredHeight; //Field offset: 0x22
	public bool CopyPreferredWidth; //Field offset: 0x23
	[Nullable(1)]
	public RectTransform CopySource; //Field offset: 0x28
	public float PaddingMinHeight; //Field offset: 0x30
	public float PaddingMinWidth; //Field offset: 0x34
	public float PaddingPreferredHeight; //Field offset: 0x38
	public float PaddingPreferredWidth; //Field offset: 0x3C

	public override float flexibleHeight
	{
		 get { } //Length: 8
	}

	public override float flexibleWidth
	{
		 get { } //Length: 8
	}

	public override int layoutPriority
	{
		 get { } //Length: 8
	}

	public override float minHeight
	{
		 get { } //Length: 168
	}

	public override float minWidth
	{
		 get { } //Length: 168
	}

	public override float preferredHeight
	{
		 get { } //Length: 168
	}

	public override float preferredWidth
	{
		 get { } //Length: 168
	}

	public CopyLayoutElement() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public override int get_layoutPriority() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

}

