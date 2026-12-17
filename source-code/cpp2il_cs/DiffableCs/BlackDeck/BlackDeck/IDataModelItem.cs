namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelItem
{

	public IDataModelEquipment Equipment
	{
		 get { } //Length: 0
	}

	public int GetAmount
	{
		 get { } //Length: 0
	}

	public string GetItemID
	{
		 get { } //Length: 0
	}

	public GameItemType GetItemType
	{
		 get { } //Length: 0
	}

	public ResourceType GetResourceType
	{
		 get { } //Length: 0
	}

	public bool HasEquipments
	{
		 get { } //Length: 0
	}

	public bool HasHero
	{
		 get { } //Length: 0
	}

	public bool HasUnits
	{
		 get { } //Length: 0
	}

	public bool IsLimited
	{
		 get { } //Length: 0
	}

	public int ItemOrder
	{
		 get { } //Length: 0
	}

	public IPackageGenerateLoot PackageGenerateLoot
	{
		 get { } //Length: 0
	}

	public bool CanMerge(IDataModelItem item) { }

	public IDataModelEquipment get_Equipment() { }

	public int get_GetAmount() { }

	public string get_GetItemID() { }

	public GameItemType get_GetItemType() { }

	public ResourceType get_GetResourceType() { }

	public bool get_HasEquipments() { }

	public bool get_HasHero() { }

	public bool get_HasUnits() { }

	public bool get_IsLimited() { }

	public int get_ItemOrder() { }

	public IPackageGenerateLoot get_PackageGenerateLoot() { }

	public void SetAmount(int newAmount) { }

	public bool TryMerge(IDataModelItem item) { }

}

