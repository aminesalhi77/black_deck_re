using System;

namespace BlackDeck;

public interface IFeatureDownloadManager : IFeature
{
	event Action<string> OnDownloadComplete;

	string GetTag(string spriteName);

	bool IsDownloadGroup(string tag);

	void BoostPriority(string tag);
}
