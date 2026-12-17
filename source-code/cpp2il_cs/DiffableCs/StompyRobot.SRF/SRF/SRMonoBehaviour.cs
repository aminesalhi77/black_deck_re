namespace SRF;

[Nullable(0)]
[NullableContext(1)]
public abstract class SRMonoBehaviour : MonoBehaviour
{
	private Transform _transform; //Field offset: 0x20
	private GameObject _gameObject; //Field offset: 0x28

	public GameObject CachedGameObject
	{
		[DebuggerNonUserCode]
		[DebuggerStepThrough]
		 get { } //Length: 148
	}

	public Transform CachedTransform
	{
		[DebuggerNonUserCode]
		[DebuggerStepThrough]
		 get { } //Length: 148
	}

	public Transform transform
	{
		 get { } //Length: 4
	}

	protected SRMonoBehaviour() { }

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	protected void Assert(bool condition, string message = null) { }

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	protected void AssertNotNull(object value, string fieldName = null) { }

	[Conditional("UNITY_EDITOR")]
	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	protected void EditorAssert(bool condition, string message = null) { }

	[Conditional("UNITY_EDITOR")]
	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	protected void EditorAssertNotNull(object value, string fieldName = null) { }

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	public GameObject get_CachedGameObject() { }

	[DebuggerNonUserCode]
	[DebuggerStepThrough]
	public Transform get_CachedTransform() { }

	public Transform get_transform() { }

}

