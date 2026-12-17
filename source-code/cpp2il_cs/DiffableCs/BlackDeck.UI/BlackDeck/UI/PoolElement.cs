namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class PoolElement : BaseElement, IPoolElement
{
	[SerializeField]
	private string poolTag; //Field offset: 0x30
	[SerializeField]
	private string poolTagFallback; //Field offset: 0x38
	[SerializeField]
	private int poolCount; //Field offset: 0x40
	[SerializeField]
	private LoadGroup group; //Field offset: 0x44
	[SerializeField]
	private RemoteGroup remoteOption; //Field offset: 0x48

	public override LoadGroup Group
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override int PoolCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string PoolTag
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string PoolTagFallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override RemoteGroup RemoteOption
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override Transform Transform
	{
		 get { } //Length: 8
	}

	protected PoolElement() { }

	public override LoadGroup get_Group() { }

	public override int get_PoolCount() { }

	public override string get_PoolTag() { }

	public override string get_PoolTagFallback() { }

	public override RemoteGroup get_RemoteOption() { }

	public override Transform get_Transform() { }

	public override void OnGetInPool() { }

	public override void OnReturnToPool() { }

	public override void set_Group(LoadGroup value) { }

	public override void set_PoolCount(int value) { }

	public override void set_PoolTag(string value) { }

	public override void set_PoolTagFallback(string value) { }

	public override void set_RemoteOption(RemoteGroup value) { }

}

