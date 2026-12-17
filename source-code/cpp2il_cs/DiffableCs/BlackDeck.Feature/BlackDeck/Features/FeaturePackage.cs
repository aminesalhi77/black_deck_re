namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeaturePackage : FeatureBase, IFeaturePackage, IFeature
{

	public FeaturePackage() { }

	public override Color GetBackColor(string id) { }

	public override string GetDescription(string id) { }

	public override IReadOnlyList<IDataModelItem> GetLootPackage(string packageID) { }

	public override string GetName(string id) { }

	public override string GetPackageAdditionalIconName(string packageID) { }

	public override string GetPackageIconName(string packageID, bool packInfo = false) { }

	public override string GetSubtitle(string id) { }

	public override bool HasPackageIcon(string packageID) { }

}

