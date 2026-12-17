using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[StaticAccessor("GizmoBindings", StaticAccessorType.DoubleColon)]
[NativeHeader("Runtime/Export/Gizmos/Gizmos.bindings.h")]
public sealed class Gizmos
{
	public static Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[NativeThrows]
	public static void DrawLine(Vector3 from, Vector3 to)
	{
	}

	[NativeThrows]
	public static void DrawWireSphere(Vector3 center, float radius)
	{
	}

	[NativeThrows]
	public static void DrawSphere(Vector3 center, float radius)
	{
	}

	private static void DrawLine_Injected(ref Vector3 from, ref Vector3 to)
	{
	}

	private static void DrawWireSphere_Injected(ref Vector3 center, float radius)
	{
	}

	private static void DrawSphere_Injected(ref Vector3 center, float radius)
	{
	}

	[SpecialName]
	private static void get_color_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void set_color_Injected(ref Color value)
	{
	}
}
