namespace BlackDeck;

[NullableContext(1)]
public interface IPoolElement
{
	[NullableContext(0)]
	internal enum LoadGroup
	{
		OnCall = 0,
		OnStart = 1,
	}

	[NullableContext(0)]
	internal enum RemoteGroup
	{
		None = 0,
		Static = 1,
		Dynamic = 2,
	}


	public LoadGroup Group
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int PoolCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string PoolTag
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string PoolTagFallback
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public RemoteGroup RemoteOption
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Transform Transform
	{
		 get { } //Length: 0
	}

	public LoadGroup get_Group() { }

	public int get_PoolCount() { }

	public string get_PoolTag() { }

	public string get_PoolTagFallback() { }

	public RemoteGroup get_RemoteOption() { }

	public Transform get_Transform() { }

	public void OnGetInPool() { }

	public void OnReturnToPool() { }

	public void set_Group(LoadGroup value) { }

	public void set_PoolCount(int value) { }

	public void set_PoolTag(string value) { }

	public void set_PoolTagFallback(string value) { }

	public void set_RemoteOption(RemoteGroup value) { }

}

