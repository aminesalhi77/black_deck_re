using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FusionConfig", menuName = "ScriptableObject/Configs/FusionConfig")]
public class FusionConfig : BaseConfig, IConfigFusion, IAutoConfigurable
{
	[SerializeField]
	private List<FuseCardConfig> fusionCardConfig;

	IReadOnlyList<IConfigFuseCard> IConfigFusion.ConfigFuseCards => null;

	public IConfigFuseCard Get(string id)
	{
		return null;
	}

	public IReadOnlyList<IConfigFuseCard> GetAllMainFuses()
	{
		return null;
	}

	public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id)
	{
		return null;
	}

	public bool HaseFuseWithId(string id)
	{
		return false;
	}

	public IConfigFuseResources GetResources(string fuseId, int slotIndex)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
