namespace Crosstales.Common.Util;

[DisallowMultipleComponent]
public class RandomScaler : MonoBehaviour
{
	[Tooltip("Use intervals to change the scale (default: true).")]
	public bool UseInterval; //Field offset: 0x20
	[Tooltip("Random change interval between min (= x) and max (= y) in seconds (default: x = 10, y = 20).")]
	public Vector2 ChangeInterval; //Field offset: 0x24
	[Tooltip("Minimum rotation speed per axis (default: 5 for all axis).")]
	public Vector3 ScaleMin; //Field offset: 0x2C
	[Tooltip("Maximum scale per axis (default: 0.1 for all axis).")]
	public Vector3 ScaleMax; //Field offset: 0x38
	[Tooltip("Uniform scaling for all axis (x-axis values will be used, default: true).")]
	public bool Uniform; //Field offset: 0x44
	[Tooltip("Set the object to a random scale at Start (default: false).")]
	public bool RandomScaleAtStart; //Field offset: 0x45
	[Nullable(1)]
	private Transform tf; //Field offset: 0x48
	private Vector3 startScale; //Field offset: 0x50
	private Vector3 endScale; //Field offset: 0x5C
	private float elapsedTime; //Field offset: 0x68
	private float changeTime; //Field offset: 0x6C
	private float lerpTime; //Field offset: 0x70

	public RandomScaler() { }

	private void Start() { }

	private void Update() { }

}

