namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Property (128))]
[Obsolete("Use System.ComponentModel.SettingsBindableAttribute instead to work with the new settings model.")]
public class RecommendedAsConfigurableAttribute : Attribute
{
	public static readonly RecommendedAsConfigurableAttribute No; //Field offset: 0x0
	public static readonly RecommendedAsConfigurableAttribute Yes; //Field offset: 0x8
	public static readonly RecommendedAsConfigurableAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <RecommendedAsConfigurable>k__BackingField; //Field offset: 0x10

	public bool RecommendedAsConfigurable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static RecommendedAsConfigurableAttribute() { }

	public RecommendedAsConfigurableAttribute(bool recommendedAsConfigurable) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_RecommendedAsConfigurable() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}

