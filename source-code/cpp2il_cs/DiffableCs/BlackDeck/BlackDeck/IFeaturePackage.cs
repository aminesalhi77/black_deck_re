namespace BlackDeck;

[NullableContext(1)]
public interface IFeaturePackage : IFeature
{

	public Color GetBackColor(string id) { }

	public string GetDescription(string id) { }

	public IReadOnlyList<IDataModelItem> GetLootPackage(string packageID) { }

	public string GetName(string id) { }

	public string GetPackageAdditionalIconName(string packageID) { }

	public string GetPackageIconName(string packageID, bool packInfo = false) { }

	public string GetSubtitle(string id) { }

	public bool HasPackageIcon(string packageID) { }

}

