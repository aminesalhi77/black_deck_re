using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class Castle : BaseElement
{
	[Serializable]
	public class CastlePosition
	{
		public ConfigEnums.GuildWarPosition position;

		public PositionButton button;
	}

	[SerializeField]
	private List<CastlePosition> positions;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private GameObject wallFullState;

	[SerializeField]
	private GameObject wallDestroyed1State;

	[SerializeField]
	private GameObject wallDestroyed2State;

	[SerializeField]
	private GameObject shipState;

	[SerializeField]
	private bool isWall;

	[SerializeField]
	private bool isShip;

	[SerializeField]
	private bool isNextWar;

	private IFeatureGuildWar _featureGuildWar;

	private readonly List<CastlePosition> _wallDestroyedPositions;

	public override void OnCreate()
	{
	}

	public void Setup(string attackerGuildId, IEnumerable<NetworkGuildWarChampion> champions, IEnumerable<NetworkGuildWarAction> actions, bool isCheckLock, string warId)
	{
	}

	public void SetupBackgroundImage()
	{
	}

	public override void ResetElement()
	{
	}
}
