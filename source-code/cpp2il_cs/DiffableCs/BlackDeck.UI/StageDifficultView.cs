//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class StageDifficultView : MonoBehaviour
{
	[SerializeField]
	private Image[] _skullDifficulty; //Field offset: 0x20
	[SerializeField]
	private Image[] _circle; //Field offset: 0x28
	[SerializeField]
	private Color _openColor; //Field offset: 0x30
	[SerializeField]
	private Color _closeColor; //Field offset: 0x40
	public int SkullCount; //Field offset: 0x50

	public StageDifficultView() { }

	public void ShowMaxOpenDiff(int diff, bool isSelected) { }

}

