namespace UnityEngine.Localization.PropertyVariants.TrackedObjects;

[Nullable(0)]
[NullableContext(1)]
public abstract class TrackedObject : ISerializationCallbackReceiver
{
	[NullableContext(0)]
	public class TrackedPropertiesCollection
	{
		[Nullable(1)]
		[SerializeReference]
		public List<ITrackedProperty> items; //Field offset: 0x10

		public TrackedPropertiesCollection() { }

	}

	[HideInInspector]
	[SerializeField]
	private object m_Target; //Field offset: 0x10
	[SerializeField]
	private TrackedPropertiesCollection m_TrackedProperties; //Field offset: 0x18
	private readonly Dictionary<String, ITrackedProperty> m_PropertiesLookup; //Field offset: 0x20

	public object Target
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<ITrackedProperty> TrackedProperties
	{
		 get { } //Length: 28
	}

	protected TrackedObject() { }

	public T AddTrackedProperty(string propertyPath) { }

	public override void AddTrackedProperty(ITrackedProperty trackedProperty) { }

	public abstract AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale) { }

	public override bool CanTrackProperty(string propertyPath) { }

	public override ITrackedProperty CreateCustomTrackedProperty(string propertyPath) { }

	public object get_Target() { }

	public IList<ITrackedProperty> get_TrackedProperties() { }

	public T GetTrackedProperty(string propertyPath, bool create = true) { }

	public override ITrackedProperty GetTrackedProperty(string propertyPath) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected override void PostApplyTrackedProperties() { }

	public override bool RemoveTrackedProperty(ITrackedProperty trackedProperty) { }

	public void set_Target(object value) { }

}

