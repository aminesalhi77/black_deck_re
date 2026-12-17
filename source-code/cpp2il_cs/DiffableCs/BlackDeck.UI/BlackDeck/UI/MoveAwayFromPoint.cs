namespace BlackDeck.UI;

[ExecuteInEditMode]
public class MoveAwayFromPoint : MonoBehaviour
{
	[Nullable(1)]
	public Transform Target; //Field offset: 0x20
	public float Distance; //Field offset: 0x28

	public MoveAwayFromPoint() { }

	private void Update() { }

}

