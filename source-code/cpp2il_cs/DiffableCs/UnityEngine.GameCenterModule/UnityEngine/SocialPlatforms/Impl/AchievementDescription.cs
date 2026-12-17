namespace UnityEngine.SocialPlatforms.Impl;

public class AchievementDescription : IAchievementDescription
{
	private string m_Title; //Field offset: 0x10
	private Texture2D m_Image; //Field offset: 0x18
	private string m_AchievedDescription; //Field offset: 0x20
	private string m_UnachievedDescription; //Field offset: 0x28
	private bool m_Hidden; //Field offset: 0x30
	private int m_Points; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <id>k__BackingField; //Field offset: 0x38

	public override string achievedDescription
	{
		 get { } //Length: 8
	}

	public override bool hidden
	{
		 get { } //Length: 8
	}

	public override string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override int points
	{
		 get { } //Length: 8
	}

	public override string title
	{
		 get { } //Length: 8
	}

	public override string unachievedDescription
	{
		 get { } //Length: 8
	}

	public AchievementDescription(string id, string title, Texture2D image, string achievedDescription, string unachievedDescription, bool hidden, int points) { }

	public override string get_achievedDescription() { }

	public override bool get_hidden() { }

	[CompilerGenerated]
	public override string get_id() { }

	public override int get_points() { }

	public override string get_title() { }

	public override string get_unachievedDescription() { }

	[CompilerGenerated]
	public override void set_id(string value) { }

	public virtual string ToString() { }

}

