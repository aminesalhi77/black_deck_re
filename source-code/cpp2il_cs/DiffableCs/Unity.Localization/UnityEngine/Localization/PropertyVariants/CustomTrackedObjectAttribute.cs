namespace UnityEngine.Localization.PropertyVariants;

[AttributeUsage(AttributeTargets::Class (4))]
[Nullable(0)]
[NullableContext(1)]
public class CustomTrackedObjectAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type <ObjectType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <SupportsInheritedTypes>k__BackingField; //Field offset: 0x18

	internal Type ObjectType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool SupportsInheritedTypes
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public CustomTrackedObjectAttribute(Type type, bool supportsInheritedTypes) { }

	[CompilerGenerated]
	internal Type get_ObjectType() { }

	[CompilerGenerated]
	internal bool get_SupportsInheritedTypes() { }

}

