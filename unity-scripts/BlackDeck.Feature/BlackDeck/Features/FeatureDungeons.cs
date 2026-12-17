using System;
using System.Collections.Generic;
using BlackDeck.UI;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureDungeons : FeatureBase, IFeatureDungeons, IFeature
{
	private IUI _ui;

	private IFeatureDungeonsConfigProvider _configProvider;

	private IFeatureDungeonsDataProvider _dataProvider;

	public bool IsDungeonFactionsLocked => false;

	public override void OnInitialized()
	{
	}

	public DateTime GetFactionsDungeonShopRefreshTime()
	{
		return default;
	}

	public int GetChapterIndex(IConfigDungeonChapter chapter)
	{
		return 0;
	}

	public IConfigDungeonChapter GetChapter(int index)
	{
		return null;
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersAll()
	{
		return null;
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap()
	{
		return null;
	}

	public IConfigDungeonChapter GetChapterFactionsAll()
	{
		return null;
	}

	public IReadOnlyList<IConfigDungeonChapter> GetChapterFactions()
	{
		return null;
	}

	public bool IsDungeonOwnDeck(IConfigDungeonChapter? chapter)
	{
		return false;
	}

	public string GetDungeonDeckId(IConfigDungeonChapter chapter)
	{
		return null;
	}

	public List<string> GetDungeonAllDecks()
	{
		return null;
	}

	public void OpenDungeonNoEnergyPopUp(IConfigDungeonChapter chapter)
	{
	}

	public void OpenFactionDungeonsRulesPopUp()
	{
	}

	public void OpenDungeonHubWindow()
	{
	}

	public void OpenFactionDungeonShop()
	{
	}

	public void ShowLockedDungeonInfo(RectTransform rect)
	{
	}

	public bool IsAlert(bool isAllFactions)
	{
		return false;
	}

	public void DisableAlert(bool isAllFactions)
	{
	}
}
