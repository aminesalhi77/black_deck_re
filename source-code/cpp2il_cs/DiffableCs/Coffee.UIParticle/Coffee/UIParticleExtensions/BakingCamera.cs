namespace Coffee.UIParticleExtensions;

[AddComponentMenu(null)]
[Nullable(0)]
[NullableContext(1)]
internal class BakingCamera : MonoBehaviour
{
	private static BakingCamera s_Instance; //Field offset: 0x0
	private static readonly Vector3 s_OrthoPosition; //Field offset: 0x8
	private static readonly Quaternion s_OrthoRotation; //Field offset: 0x14
	private Camera _camera; //Field offset: 0x20

	private static BakingCamera Instance
	{
		private get { } //Length: 228
	}

	private static BakingCamera() { }

	public BakingCamera() { }

	private void Awake() { }

	private static BakingCamera Create() { }

	private static BakingCamera get_Instance() { }

	public static Camera GetCamera(Canvas canvas) { }

}

