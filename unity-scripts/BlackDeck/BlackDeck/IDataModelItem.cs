namespace BlackDeck;

public interface IDataModelItem
{
	ConfigEnums.GameItemType GetItemType { get; }

	ConfigEnums.ResourceType GetResourceType { get; }

	string GetItemID { get; }

	int GetAmount { get; }

	bool HasHero { get; }

	bool HasUnits { get; }

	bool HasEquipments { get; }

	IDataModelEquipment Equipment { get; }

	IPackageGenerateLoot PackageGenerateLoot { get; }

	bool IsLimited { get; }

	int ItemOrder { get; }

	void SetAmount(int newAmount);

	bool CanMerge(IDataModelItem item);

	bool TryMerge(IDataModelItem item);
}
