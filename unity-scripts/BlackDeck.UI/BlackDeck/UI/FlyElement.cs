using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class FlyElement : PoolElement
{
	[SerializeField]
	private SpriteAnimation spriteAnim;

	public Image Image => null;

	public override void OnReturnToPool()
	{
	}

	public override void OnGetInPool()
	{
	}
}
