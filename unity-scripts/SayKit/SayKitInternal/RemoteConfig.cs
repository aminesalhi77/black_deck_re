using System;

namespace SayKitInternal;

[Serializable]
public class RemoteConfig
{
	public RCAdsPlaceDTO[] ads_places;

	public RCAdsGroupDTO[] ads_groups;

	public RCAdsSettingsDTO ads_settings;

	public RCRuntimeDTO runtime;

	public RCSettingsDTO settings;

	public SayKitGameConfig game_settings;

	public RCAdsPlaceDTO findAdsPlace(string place)
	{
		return null;
	}

	public RCAdsGroupDTO findAdsGroup(string group)
	{
		return null;
	}

	public void UpdateAdsPlaces(RCAdsPlaceDTO[] newAdsPlaces)
	{
	}

	public void UpdateAdsGroups(RCAdsGroupDTO[] newAdsGroups)
	{
	}

	public RemoteConfig DeepCopy()
	{
		return null;
	}
}
