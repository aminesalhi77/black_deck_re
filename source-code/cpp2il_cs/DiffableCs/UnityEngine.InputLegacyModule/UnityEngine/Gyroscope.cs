namespace UnityEngine;

[NativeHeader("Runtime/Input/GetInput.h")]
public class Gyroscope
{
	private int m_GyroIndex; //Field offset: 0x10

	public Quaternion attitude
	{
		 get { } //Length: 8
	}

	public bool enabled
	{
		 set { } //Length: 68
	}

	internal Gyroscope(int index) { }

	[FreeFunction("GetAttitude")]
	private static Quaternion attitude_Internal(int idx) { }

	private static void attitude_Internal_Injected(int idx, out Quaternion ret) { }

	public Quaternion get_attitude() { }

	public void set_enabled(bool value) { }

	[FreeFunction("SetGyroEnabled")]
	private static void setEnabled_Internal(int idx, bool enabled) { }

}

