using System;
using UnityEngine.Serialization;

namespace UnityEngine.ResourceManagement.Util;

[Serializable]
public struct SerializedType
{
	[SerializeField]
	[FormerlySerializedAs("m_assemblyName")]
	private string m_AssemblyName;

	[SerializeField]
	[FormerlySerializedAs("m_className")]
	private string m_ClassName;

	private Type m_CachedType;

	public string AssemblyName => null;

	public string ClassName => null;

	public Type Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool ValueChanged { get; set; }

	public override string ToString()
	{
		return null;
	}
}
