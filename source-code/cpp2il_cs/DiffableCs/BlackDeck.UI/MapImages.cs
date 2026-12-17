//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class MapImages : MonoBehaviour
{
	[Header("Sprites")]
	[SerializeField]
	private Sprite[] m_Islands; //Field offset: 0x20
	[SerializeField]
	private Sprite[] m_Waters; //Field offset: 0x28
	[Header("Image")]
	[SerializeField]
	private Image m_Island; //Field offset: 0x30
	[SerializeField]
	private Image m_Water; //Field offset: 0x38

	public MapImages() { }

	public void SetMap(int value) { }

}

