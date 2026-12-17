using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ArtifactsPictogram : BaseElement
{
	[Serializable]
	public class Slot
	{
		public EquipmentSlot slot;

		public Graphic slotColor;
	}

	[SerializeField]
	private Slot[] slots;

	[SerializeField]
	private Color emptyColor;

	public void Setup(IDeckCard deckCard)
	{
	}
}
