namespace SRF.UI;

[AddComponentMenu("SRF/UI/Copy Preferred Size")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class CopyPreferredSize : LayoutElement
{
	[Nullable(1)]
	public RectTransform CopySource; //Field offset: 0x40
	public float PaddingHeight; //Field offset: 0x48
	public float PaddingWidth; //Field offset: 0x4C

	public virtual int layoutPriority
	{
		 get { } //Length: 8
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 160
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 160
	}

	public CopyPreferredSize() { }

	public virtual int get_layoutPriority() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

}

