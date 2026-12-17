using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Modules/Physics2D/AnchoredJoint2D.h")]
public class AnchoredJoint2D : Joint2D
{
	public Vector2 connectedAnchor => default;

	[SpecialName]
	private void get_connectedAnchor_Injected(out Vector2 ret)
	{
		ret = default;
	}
}
