using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IFeaturePackage : IFeature
{
	bool HasPackageIcon(string packageID);

	string GetPackageIconName(string packageID, bool packInfo = false);

	string GetPackageAdditionalIconName(string packageID);

	IReadOnlyList<IDataModelItem> GetLootPackage(string packageID);

	string GetName(string id);

	string GetSubtitle(string id);

	string GetDescription(string id);

	Color GetBackColor(string id);
}
