using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Features;

public class FeaturePackage : FeatureBase, IFeaturePackage, IFeature
{
	public bool HasPackageIcon(string packageID)
	{
		return false;
	}

	public string GetPackageIconName(string packageID, bool packInfo = false)
	{
		return null;
	}

	public string GetPackageAdditionalIconName(string packageID)
	{
		return null;
	}

	public IReadOnlyList<IDataModelItem> GetLootPackage(string packageID)
	{
		return null;
	}

	public string GetName(string id)
	{
		return null;
	}

	public string GetSubtitle(string id)
	{
		return null;
	}

	public string GetDescription(string id)
	{
		return null;
	}

	public Color GetBackColor(string id)
	{
		return default;
	}
}
