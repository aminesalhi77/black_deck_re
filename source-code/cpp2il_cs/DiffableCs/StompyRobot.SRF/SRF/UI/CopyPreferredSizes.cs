namespace SRF.UI;

[AddComponentMenu("SRF/UI/Copy Preferred Size (Multiple)")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class CopyPreferredSizes : LayoutElement
{
	internal class CopySource
	{
		[Nullable(1)]
		public RectTransform Rect; //Field offset: 0x10
		public float PaddingHeight; //Field offset: 0x18
		public float PaddingWidth; //Field offset: 0x1C

		public CopySource() { }

	}

	internal enum Operations
	{
		Max = 0,
		Min = 1,
	}

	[Nullable(1)]
	public CopySource[] CopySources; //Field offset: 0x40
	public Operations Operation; //Field offset: 0x48

	public virtual int layoutPriority
	{
		 get { } //Length: 8
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 408
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 408
	}

	public CopyPreferredSizes() { }

	public virtual int get_layoutPriority() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

}

