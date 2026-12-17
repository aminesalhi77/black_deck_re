namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public class RandomColor : MonoBehaviour
{
	private static readonly int colorID; //Field offset: 0x0
	[Tooltip("Use intervals to change the color (default: true).")]
	public bool UseInterval; //Field offset: 0x20
	[Tooltip("Random change interval between min (= x) and max (= y) in seconds (default: x = 5, y = 10).")]
	public Vector2 ChangeInterval; //Field offset: 0x24
	[Tooltip("Random hue range between min (= x) and max (= y) (default: x = 0, y = 1).")]
	public Vector2 HueRange; //Field offset: 0x2C
	[Tooltip("Random saturation range between min (= x) and max (= y) (default: x = 1, y = 1).")]
	public Vector2 SaturationRange; //Field offset: 0x34
	[Tooltip("Random value range between min (= x) and max (= y) (default: x = 1, y = 1).")]
	public Vector2 ValueRange; //Field offset: 0x3C
	[Tooltip("Random alpha range between min (= x) and max (= y) (default: x = 1, y = 1).")]
	public Vector2 AlphaRange; //Field offset: 0x44
	[Tooltip("Use gray scale colors (default: false).")]
	public bool GrayScale; //Field offset: 0x4C
	[Tooltip("Modify the color of a material instead of the Renderer (default: not set, optional).")]
	public Material Material; //Field offset: 0x50
	[Tooltip("Set the object to a random color at Start (default: false).")]
	public bool RandomColorAtStart; //Field offset: 0x58
	private float elapsedTime; //Field offset: 0x5C
	private float changeTime; //Field offset: 0x60
	private Renderer currentRenderer; //Field offset: 0x68
	private Color32 startColor; //Field offset: 0x70
	private Color32 endColor; //Field offset: 0x74
	private float lerpProgress; //Field offset: 0x78
	private bool existsMaterial; //Field offset: 0x7C

	private static RandomColor() { }

	public RandomColor() { }

	private void Start() { }

	private void Update() { }

}

