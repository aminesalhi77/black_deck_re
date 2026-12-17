using UnityEngine;

namespace BlackDeck.UI;

public abstract class PoolElement : BaseElement, IPoolElement
{
	[SerializeField]
	private string poolTag;

	[SerializeField]
	private string poolTagFallback;

	[SerializeField]
	private int poolCount;

	[SerializeField]
	private IPoolElement.LoadGroup group;

	[SerializeField]
	private IPoolElement.RemoteGroup remoteOption;

	public string PoolTag
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string PoolTagFallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int PoolCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public IPoolElement.LoadGroup Group
	{
		get
		{
			return IPoolElement.LoadGroup.OnCall;
		}
		set
		{
		}
	}

	public IPoolElement.RemoteGroup RemoteOption
	{
		get
		{
			return IPoolElement.RemoteGroup.None;
		}
		set
		{
		}
	}

	public Transform Transform => null;

	public virtual void OnReturnToPool()
	{
	}

	public virtual void OnGetInPool()
	{
	}
}
