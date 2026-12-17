using System;
using UnityEngine.Serialization;

namespace UnityEngine.AddressableAssets;

[Serializable]
public class AssetLabelReference : IKeyEvaluator
{
	[SerializeField]
	[FormerlySerializedAs("m_labelString")]
	private string m_LabelString;

	public string labelString
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public object RuntimeKey => null;

	public bool RuntimeKeyIsValid()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
