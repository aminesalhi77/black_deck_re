namespace Crosstales.Common.Util;

[DisallowMultipleComponent]
public class RandomRotator : MonoBehaviour
{
	[Tooltip("Use intervals to change the rotation (default: true).")]
	public bool UseInterval; //Field offset: 0x20
	[Tooltip("Random change interval between min (= x) and max (= y) in seconds (default: x = 10, y = 20).")]
	public Vector2 ChangeInterval; //Field offset: 0x24
	[Tooltip("Minimum rotation speed per axis (default: 5 for all axis).")]
	public Vector3 SpeedMin; //Field offset: 0x2C
	[Tooltip("Minimum rotation speed per axis (default: 15 for all axis).")]
	public Vector3 SpeedMax; //Field offset: 0x38
	[Tooltip("Set the object to a random rotation at Start (default: false).")]
	public bool RandomRotationAtStart; //Field offset: 0x44
	[Tooltip("Random change interval per axis (default: true).")]
	public bool RandomChangeIntervalPerAxis; //Field offset: 0x45
	[Tooltip("Random direction per axis (default: true).")]
	public bool RandomDirectionPerAxis; //Field offset: 0x46
	[Nullable(1)]
	private Transform tf; //Field offset: 0x48
	private Vector3 speed; //Field offset: 0x50
	private float elapsedTime; //Field offset: 0x5C
	private float changeTime; //Field offset: 0x60
	private Vector3 elapsedTimeAxis; //Field offset: 0x64
	private Vector3 changeTimeAxis; //Field offset: 0x70

	public RandomRotator() { }

	private void Start() { }

	private void Update() { }

}

