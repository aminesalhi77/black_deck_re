using UnityEngine;

namespace Coffee.UIParticleExtensions;

[AddComponentMenu(null)]
internal class BakingCamera : MonoBehaviour
{
	private static BakingCamera s_Instance;

	private static readonly Vector3 s_OrthoPosition;

	private static readonly Quaternion s_OrthoRotation;

	private Camera _camera;

	private static BakingCamera Instance => null;

	private static BakingCamera Create()
	{
		return null;
	}

	private void Awake()
	{
	}

	public static Camera GetCamera(Canvas canvas)
	{
		return null;
	}
}
