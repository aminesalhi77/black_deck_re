using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCampaignChapter
{
	bool Complete { get; }

	string Background { get; }

	string ImageID { get; }

	string ChapterBannerID { get; }

	IReadOnlyList<int> GetLevelsID { get; }
}
