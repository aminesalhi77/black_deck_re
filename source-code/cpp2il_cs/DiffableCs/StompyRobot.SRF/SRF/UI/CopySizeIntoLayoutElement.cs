namespace SRF.UI;

[AddComponentMenu("SRF/UI/Copy Size Into Layout Element")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class CopySizeIntoLayoutElement : LayoutElement
{
	[Nullable(1)]
	public RectTransform CopySource; //Field offset: 0x40
	public float PaddingHeight; //Field offset: 0x48
	public float PaddingWidth; //Field offset: 0x4C
	public bool SetPreferredSize; //Field offset: 0x50
	public bool SetMinimumSize; //Field offset: 0x51

	public virtual int layoutPriority
	{
		 get { } //Length: 8
	}

	public virtual float minHeight
	{
		 get { } //Length: 176
	}

	public virtual float minWidth
	{
		 get { } //Length: 176
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 176
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 176
	}

	public CopySizeIntoLayoutElement() { }

	public virtual int get_layoutPriority() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

}

