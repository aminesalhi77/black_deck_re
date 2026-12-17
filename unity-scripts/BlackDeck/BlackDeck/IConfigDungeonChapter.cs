using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigDungeonChapter : IConfigCampaignChapter
{
	string Id { get; }

	string MapIconId { get; }

	Color MapIconColor { get; }

	string HubId { get; }

	IReadOnlyList<string> CardTags { get; }

	ConfigEnums.ResourceType Energy { get; }
}
