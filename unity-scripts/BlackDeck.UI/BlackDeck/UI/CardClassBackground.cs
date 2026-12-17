using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardClassBackground : BaseElement
{
	[Serializable]
	public class CardClasMaterial
	{
		public ConfigEnums.CardClassType type;

		public Material material;
	}

	[SerializeField]
	private Image backgroundImage;

	[SerializeField]
	private List<CardClasMaterial> materails;

	public void Setup(ConfigEnums.CardClassType type)
	{
	}
}
