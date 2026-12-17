namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
internal class NativeStackTrace
{
	[CompilerGenerated]
	[Nullable(1)]
	private IntPtr[] <Frames>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ImageUuid>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <ImageName>k__BackingField; //Field offset: 0x20

	[Nullable(1)]
	public IntPtr[] Frames
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public string ImageName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ImageUuid
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NativeStackTrace() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public IntPtr[] get_Frames() { }

	[CompilerGenerated]
	public string get_ImageName() { }

	[CompilerGenerated]
	public string get_ImageUuid() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Frames(IntPtr[] value) { }

	[CompilerGenerated]
	public void set_ImageName(string value) { }

	[CompilerGenerated]
	public void set_ImageUuid(string value) { }

}

