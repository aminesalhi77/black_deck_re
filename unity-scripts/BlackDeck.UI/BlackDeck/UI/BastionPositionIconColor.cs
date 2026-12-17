using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class BastionPositionIconColor : BaseElement
{
	[Serializable]
	public class GuildWarPositionState
	{
		public ConfigEnums.GuildWarPosition position;

		public GameObject state;
	}

	[SerializeField]
	private List<GuildWarPositionState> states;

	public void Setup(ConfigEnums.GuildWarPosition position)
	{
	}
}
