namespace UnityEngine;

public struct LazyLoadReference
{
	[SerializeField]
	private int m_InstanceID; //Field offset: 0x0

	public T asset
	{
		 get { } //Length: 196
		 set { } //Length: 240
	}

	public T get_asset() { }

	public void set_asset(T value) { }

}

