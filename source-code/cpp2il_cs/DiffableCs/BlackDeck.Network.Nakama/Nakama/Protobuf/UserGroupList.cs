namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class UserGroupList : IMessage<UserGroupList>, IMessage, IEquatable<UserGroupList>, IDeepCloneable<UserGroupList>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UserGroupList <.cctor>b__33_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		internal sealed class UserGroup : IMessage<UserGroup>, IMessage, IEquatable<UserGroup>, IDeepCloneable<UserGroup>, IBufferMessage
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal UserGroup <.cctor>b__34_0() { }

			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			internal static class Types
			{
				internal enum State
				{
					Superadmin = 0,
					Admin = 1,
					Member = 2,
					JoinRequest = 3,
				}


			}

			private static readonly MessageParser<UserGroup> _parser; //Field offset: 0x0
			public const int GroupFieldNumber = 1; //Field offset: 0x0
			public const int StateFieldNumber = 2; //Field offset: 0x0
			private static readonly FieldCodec<Nullable`1<Int32>> _single_state_codec; //Field offset: 0x8
			private UnknownFieldSet _unknownFields; //Field offset: 0x10
			private Group group_; //Field offset: 0x18
			private Nullable<Int32> state_; //Field offset: 0x20

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor
			{
				 get { } //Length: 204
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Group Group
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<UserGroup> Parser
			{
				 get { } //Length: 88
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
			{
				private get { } //Length: 76
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Nullable<Int32> State
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			private static UserGroup() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public UserGroup() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public UserGroup(UserGroup other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int CalculateSize() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override UserGroup Clone() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(UserGroup other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual bool Equals(object other) { }

			public static MessageDescriptor get_Descriptor() { }

			public Group get_Group() { }

			public static MessageParser<UserGroup> get_Parser() { }

			public Nullable<Int32> get_State() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual int GetHashCode() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(UserGroup other) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void MergeFrom(CodedInputStream input) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

			private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

			public void set_Group(Group value) { }

			public void set_State(Nullable<Int32> value) { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public virtual string ToString() { }

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override void WriteTo(CodedOutputStream output) { }

		}


	}

	private static readonly MessageParser<UserGroupList> _parser; //Field offset: 0x0
	public const int UserGroupsFieldNumber = 1; //Field offset: 0x0
	public const int CursorFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<UserGroup> _repeated_userGroups_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UserGroup> userGroups_; //Field offset: 0x18
	private string cursor_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Cursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UserGroupList> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UserGroup> UserGroups
	{
		 get { } //Length: 8
	}

	private static UserGroupList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UserGroupList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UserGroupList(UserGroupList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override UserGroupList Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(UserGroupList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UserGroupList> get_Parser() { }

	public RepeatedField<UserGroup> get_UserGroups() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(UserGroupList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Cursor(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

