using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureMissions : DataFeatureBase
{
	private DataFeatureGuilds _dataFeatureGuilds;

	private DataFeaturePlayer _dataFeaturePlayer;

	private DataFeatureLiveOps _dataFeatureLiveOps;

	private DataFeatureRank _dataFeatureRank;

	private HashSet<string> effectTags;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public bool IsValidTags(IReadOnlyList<string> tag)
	{
		return false;
	}

	private IEnumerable<string> GetMissionTag(IConfigMission mission)
	{
		return null;
	}

	public IDataModelMission GetMission(Func<IDataModelMission, bool> predicate)
	{
		return null;
	}

	public IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate)
	{
		return null;
	}

	public bool IsMissionLock(DataTypes.MissionType type)
	{
		return false;
	}
}
