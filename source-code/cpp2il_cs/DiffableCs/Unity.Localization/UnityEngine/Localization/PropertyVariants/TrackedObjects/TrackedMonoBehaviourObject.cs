namespace UnityEngine.Localization.PropertyVariants.TrackedObjects;

[CustomTrackedObject(typeof(MonoBehaviour), True)]
[Nullable(0)]
[NullableContext(1)]
public class TrackedMonoBehaviourObject : JsonSerializerTrackedObject
{
	[SerializeField]
	private UnityEvent m_Changed; //Field offset: 0x30

	public UnityEvent Changed
	{
		 get { } //Length: 8
	}

	public TrackedMonoBehaviourObject() { }

	public UnityEvent get_Changed() { }

	protected virtual void PostApplyTrackedProperties() { }

}

