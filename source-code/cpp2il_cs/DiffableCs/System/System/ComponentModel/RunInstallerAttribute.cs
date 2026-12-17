namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
public class RunInstallerAttribute : Attribute
{
	public static readonly RunInstallerAttribute Yes; //Field offset: 0x0
	public static readonly RunInstallerAttribute No; //Field offset: 0x8
	public static readonly RunInstallerAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <RunInstaller>k__BackingField; //Field offset: 0x10

	public bool RunInstaller
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static RunInstallerAttribute() { }

	public RunInstallerAttribute(bool runInstaller) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_RunInstaller() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}

