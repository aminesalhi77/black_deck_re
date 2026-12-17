using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Modules/Physics/Collider.h")]
[RequiredByNativeCode]
[RequireComponent(typeof(Transform))]
public class Collider : Component
{
	public bool enabled => false;

	public Vector3 ClosestPoint(Vector3 position)
	{
		return default;
	}

	private void ClosestPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}
}
