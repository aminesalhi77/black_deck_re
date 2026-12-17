using System;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Serialization;

namespace UnityEngine.ResourceManagement.Util;

[Serializable]
public struct ObjectInitializationData
{
	[SerializeField]
	[FormerlySerializedAs("m_id")]
	private string m_Id;

	[FormerlySerializedAs("m_objectType")]
	[SerializeField]
	private SerializedType m_ObjectType;

	[FormerlySerializedAs("m_data")]
	[SerializeField]
	private string m_Data;

	public string Id => null;

	public SerializedType ObjectType => default;

	public string Data => null;

	public override string ToString()
	{
		return null;
	}

	public TObject CreateInstance<TObject>(string idOverride = null) where TObject : notnull
	{
		return default;
	}

	public AsyncOperationHandle GetAsyncInitHandle(ResourceManager rm, string idOverride = null)
	{
		return default;
	}
}
