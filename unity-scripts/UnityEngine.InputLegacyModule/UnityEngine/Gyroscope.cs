using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Input/GetInput.h")]
public class Gyroscope
{
	private int m_GyroIndex;

	public Quaternion attitude => default;

	public bool enabled
	{
		set
		{
		}
	}

	internal Gyroscope(int index)
	{
	}

	[FreeFunction("GetAttitude")]
	private static Quaternion attitude_Internal(int idx)
	{
		return default;
	}

	[FreeFunction("SetGyroEnabled")]
	private static void setEnabled_Internal(int idx, bool enabled)
	{
	}

	private static void attitude_Internal_Injected(int idx, out Quaternion ret)
	{
		ret = default;
	}
}
