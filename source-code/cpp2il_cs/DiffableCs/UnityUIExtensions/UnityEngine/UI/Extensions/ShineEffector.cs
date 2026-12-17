namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Shining Effect")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Image))]
public class ShineEffector : MonoBehaviour
{
	public ShineEffect effector; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private GameObject effectRoot; //Field offset: 0x28
	[Range(-1, 1)]
	public float yOffset; //Field offset: 0x30
	[Range(0.1, 1)]
	public float width; //Field offset: 0x34
	private RectTransform effectorRect; //Field offset: 0x38

	public float YOffset
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public ShineEffector() { }

	private void ChangeVal(float value) { }

	public float get_YOffset() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void set_YOffset(float value) { }

}

