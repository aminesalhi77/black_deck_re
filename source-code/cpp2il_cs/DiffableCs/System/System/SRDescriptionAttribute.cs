namespace System;

[AttributeUsage(AttributeTargets::All (32767))]
internal class SRDescriptionAttribute : DescriptionAttribute
{
	private bool isReplaced; //Field offset: 0x18

	public virtual string Description
	{
		 get { } //Length: 76
	}

	public SRDescriptionAttribute(string description) { }

	public virtual string get_Description() { }

}

