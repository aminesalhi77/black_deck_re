namespace Coffee.UIExtensions;

public class AnimatableProperty : ISerializationCallbackReceiver
{
	internal enum ShaderPropertyType
	{
		Color = 0,
		Vector = 1,
		Float = 2,
		Range = 3,
		Texture = 4,
	}

	[Nullable(1)]
	[SerializeField]
	private string m_Name; //Field offset: 0x10
	[SerializeField]
	private ShaderPropertyType m_Type; //Field offset: 0x18
	[CompilerGenerated]
	private int <id>k__BackingField; //Field offset: 0x1C

	public private int id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ShaderPropertyType type
	{
		 get { } //Length: 8
	}

	public AnimatableProperty() { }

	[CompilerGenerated]
	public int get_id() { }

	public ShaderPropertyType get_type() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_id(int value) { }

	[NullableContext(1)]
	public void UpdateMaterialProperties(Material material, MaterialPropertyBlock mpb) { }

}

