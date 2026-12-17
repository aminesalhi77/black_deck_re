namespace SRF;

[Nullable(0)]
[NullableContext(1)]
public abstract class SRMonoBehaviourEx : SRMonoBehaviour
{
	[Nullable(0)]
	private struct FieldInfo
	{
		public bool AutoCreate; //Field offset: 0x0
		public bool AutoSet; //Field offset: 0x1
		public FieldInfo Field; //Field offset: 0x8
		public bool Import; //Field offset: 0x10
		public Type ImportType; //Field offset: 0x18

	}

	private static Dictionary<Type, IList`1<FieldInfo>> _checkedFields; //Field offset: 0x0

	protected SRMonoBehaviourEx() { }

	protected override void Awake() { }

	private static void CheckFields(SRMonoBehaviourEx instance, bool justSet = false) { }

	protected override void FixedUpdate() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private static void PopulateObject(IList<FieldInfo> cache, SRMonoBehaviourEx instance, bool justSet) { }

	private static List<FieldInfo> ScanType(Type t) { }

	protected override void Start() { }

	protected override void Update() { }

}

