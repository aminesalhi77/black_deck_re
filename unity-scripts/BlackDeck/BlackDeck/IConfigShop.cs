using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigShop
{
	string Id { get; }

	string Background { get; }

	string Banner { get; }

	string Icon { get; }

	int RefreshTime { get; }

	IReadOnlyList<IConfigShopPack> Packs { get; }

	IReadOnlyList<ConfigEnums.ResourceType> TopPanelResources { get; }

	bool IsFindButtonEnabled { get; }

	string FindButtonIcon { get; }

	ConfigEnums.ResourceType FindButtonResourceType { get; }
}
