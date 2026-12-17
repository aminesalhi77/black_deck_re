using UnityEngine;
using UnityEngine.UI;

public class MapImages : MonoBehaviour
{
	[Header("Sprites")]
	[SerializeField]
	private Sprite[] m_Islands;

	[SerializeField]
	private Sprite[] m_Waters;

	[Header("Image")]
	[SerializeField]
	private Image m_Island;

	[SerializeField]
	private Image m_Water;

	public void SetMap(int value)
	{
	}
}
