namespace UnityEngine.SocialPlatforms.Impl;

public class Leaderboard : ILeaderboard
{
	private bool m_Loading; //Field offset: 0x10
	private IScore m_LocalUserScore; //Field offset: 0x18
	private uint m_MaxRange; //Field offset: 0x20
	private IScore[] m_Scores; //Field offset: 0x28
	private string m_Title; //Field offset: 0x30
	private String[] m_UserIDs; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <id>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private UserScope <userScope>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Range <range>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TimeScope <timeScope>k__BackingField; //Field offset: 0x54

	public override string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool loading
	{
		 get { } //Length: 172
	}

	public override Range range
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override TimeScope timeScope
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override UserScope userScope
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Leaderboard() { }

	[CompilerGenerated]
	public override string get_id() { }

	public override bool get_loading() { }

	[CompilerGenerated]
	public override Range get_range() { }

	[CompilerGenerated]
	public override TimeScope get_timeScope() { }

	[CompilerGenerated]
	public override UserScope get_userScope() { }

	[CompilerGenerated]
	public override void set_id(string value) { }

	[CompilerGenerated]
	public override void set_range(Range value) { }

	[CompilerGenerated]
	public override void set_timeScope(TimeScope value) { }

	[CompilerGenerated]
	public override void set_userScope(UserScope value) { }

	public void SetScores(IScore[] scores) { }

	public void SetTitle(string title) { }

	public virtual string ToString() { }

}

