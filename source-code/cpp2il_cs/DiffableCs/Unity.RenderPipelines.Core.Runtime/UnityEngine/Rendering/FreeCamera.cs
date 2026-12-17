namespace UnityEngine.Rendering;

[Nullable(0)]
[NullableContext(1)]
public class FreeCamera : MonoBehaviour
{
	private const float k_MouseSensitivityMultiplier = 0.01; //Field offset: 0x0
	private static string kMouseX; //Field offset: 0x0
	private static string kMouseY; //Field offset: 0x8
	private static string kRightStickX; //Field offset: 0x10
	private static string kRightStickY; //Field offset: 0x18
	private static string kVertical; //Field offset: 0x20
	private static string kHorizontal; //Field offset: 0x28
	private static string kYAxis; //Field offset: 0x30
	private static string kSpeedAxis; //Field offset: 0x38
	public float m_LookSpeedController; //Field offset: 0x20
	public float m_LookSpeedMouse; //Field offset: 0x24
	public float m_MoveSpeed; //Field offset: 0x28
	public float m_MoveSpeedIncrement; //Field offset: 0x2C
	public float m_Turbo; //Field offset: 0x30
	private float inputRotateAxisX; //Field offset: 0x34
	private float inputRotateAxisY; //Field offset: 0x38
	private float inputChangeSpeed; //Field offset: 0x3C
	private float inputVertical; //Field offset: 0x40
	private float inputHorizontal; //Field offset: 0x44
	private float inputYAxis; //Field offset: 0x48
	private bool leftShiftBoost; //Field offset: 0x4C
	private bool leftShift; //Field offset: 0x4D
	private bool fire1; //Field offset: 0x4E

	private static FreeCamera() { }

	public FreeCamera() { }

	private void OnEnable() { }

	private void RegisterInputs() { }

	private void Update() { }

	private void UpdateInputs() { }

}

