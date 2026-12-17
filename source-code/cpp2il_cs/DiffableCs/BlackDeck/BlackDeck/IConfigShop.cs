namespace BlackDeck;

[NullableContext(1)]
public interface IConfigShop
{

	public string Background
	{
		 get { } //Length: 0
	}

	public string Banner
	{
		 get { } //Length: 0
	}

	public string FindButtonIcon
	{
		 get { } //Length: 0
	}

	public ResourceType FindButtonResourceType
	{
		 get { } //Length: 0
	}

	public string Icon
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsFindButtonEnabled
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigShopPack> Packs
	{
		 get { } //Length: 0
	}

	public int RefreshTime
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ResourceType> TopPanelResources
	{
		 get { } //Length: 0
	}

	public string get_Background() { }

	public string get_Banner() { }

	public string get_FindButtonIcon() { }

	public ResourceType get_FindButtonResourceType() { }

	public string get_Icon() { }

	public string get_Id() { }

	public bool get_IsFindButtonEnabled() { }

	public IReadOnlyList<IConfigShopPack> get_Packs() { }

	public int get_RefreshTime() { }

	public IReadOnlyList<ResourceType> get_TopPanelResources() { }

}

