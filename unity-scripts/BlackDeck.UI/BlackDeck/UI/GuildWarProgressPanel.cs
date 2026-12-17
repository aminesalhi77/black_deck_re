using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarProgressPanel : BaseElement
{
	[SerializeField]
	private Slider slider;

	public Slider Slider => null;

	public void Setup((int myGuildScore, int enemyGuildScore) points)
	{
	}
}
