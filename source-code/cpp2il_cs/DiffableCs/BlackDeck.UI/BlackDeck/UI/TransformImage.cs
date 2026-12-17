namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransformImage
{
	[SerializeField]
	private RectTransform rect; //Field offset: 0x10
	[SerializeField]
	private bool scaleX; //Field offset: 0x18
	[SerializeField]
	private bool scaleY; //Field offset: 0x19
	[SerializeField]
	private float coefficient; //Field offset: 0x1C
	[CompilerGenerated]
	private float <StartScaleX>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <StartScaleY>k__BackingField; //Field offset: 0x24

	public float Coefficient
	{
		 get { } //Length: 8
	}

	public RectTransform Rect
	{
		 get { } //Length: 8
	}

	public bool ScaleX
	{
		 get { } //Length: 8
	}

	public bool ScaleY
	{
		 get { } //Length: 8
	}

	public float StartScaleX
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float StartScaleY
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TransformImage() { }

	public float get_Coefficient() { }

	public RectTransform get_Rect() { }

	public bool get_ScaleX() { }

	public bool get_ScaleY() { }

	[CompilerGenerated]
	public float get_StartScaleX() { }

	[CompilerGenerated]
	public float get_StartScaleY() { }

	[CompilerGenerated]
	public void set_StartScaleX(float value) { }

	[CompilerGenerated]
	public void set_StartScaleY(float value) { }

}

