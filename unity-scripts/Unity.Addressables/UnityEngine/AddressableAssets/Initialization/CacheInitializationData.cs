using System;
using UnityEngine.Serialization;

namespace UnityEngine.AddressableAssets.Initialization;

[Serializable]
public class CacheInitializationData
{
	[SerializeField]
	[FormerlySerializedAs("m_compressionEnabled")]
	private bool m_CompressionEnabled;

	[SerializeField]
	[FormerlySerializedAs("m_cacheDirectoryOverride")]
	private string m_CacheDirectoryOverride;

	[SerializeField]
	[FormerlySerializedAs("m_expirationDelay")]
	private int m_ExpirationDelay;

	[SerializeField]
	[FormerlySerializedAs("m_limitCacheSize")]
	private bool m_LimitCacheSize;

	[SerializeField]
	[FormerlySerializedAs("m_maximumCacheSize")]
	private long m_MaximumCacheSize;

	public bool CompressionEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string CacheDirectoryOverride
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Obsolete("Functionality remains unchanged.  However, due to issues with Caching this property is being marked obsolete.  See Caching API documentation for more details.")]
	public int ExpirationDelay
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool LimitCacheSize
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public long MaximumCacheSize
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}
}
