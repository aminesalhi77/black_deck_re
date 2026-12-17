using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureDungeons : IFeature
{
	bool IsDungeonFactionsLocked { get; }

	DateTime GetFactionsDungeonShopRefreshTime();

	int GetChapterIndex(IConfigDungeonChapter chapter);

	IConfigDungeonChapter GetChapter(int index);

	IReadOnlyList<IConfigDungeonChapter> GetChaptersAll();

	IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap();

	IConfigDungeonChapter GetChapterFactionsAll();

	IReadOnlyList<IConfigDungeonChapter> GetChapterFactions();

	bool IsDungeonOwnDeck(IConfigDungeonChapter? chapter);

	string GetDungeonDeckId(IConfigDungeonChapter chapter);

	List<string> GetDungeonAllDecks();

	void OpenDungeonNoEnergyPopUp(IConfigDungeonChapter chapter);

	void OpenFactionDungeonsRulesPopUp();

	void OpenDungeonHubWindow();

	void OpenFactionDungeonShop();

	void ShowLockedDungeonInfo(RectTransform rect);

	bool IsAlert(bool isAllFactions);

	void DisableAlert(bool isAllFactions);
}
