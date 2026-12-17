using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class GroupUserList : IMessage<GroupUserList>, IMessage, IEquatable<GroupUserList>, IDeepCloneable<GroupUserList>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class GroupUser : IMessage<GroupUser>, IMessage, IEquatable<GroupUser>, IDeepCloneable<GroupUser>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public enum State
				{
					[OriginalName("SUPERADMIN")]
					Superadmin = 0,
					[OriginalName("ADMIN")]
					Admin = 1,
					[OriginalName("MEMBER")]
					Member = 2,
					[OriginalName("JOIN_REQUEST")]
					JoinRequest = 3
				}
			}

			private static readonly MessageParser<GroupUser> _parser;

			private UnknownFieldSet _unknownFields;

			public const int UserFieldNumber = 1;

			private User user_;

			public const int StateFieldNumber = 2;

			private static readonly FieldCodec<int?> _single_state_codec;

			private int? state_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GroupUser> Parser => null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => null;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public User User
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int? State
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GroupUser()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GroupUser(GroupUser other)
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GroupUser Clone()
			{
				return null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return false;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GroupUser other)
			{
				return false;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				return 0;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream output)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				return 0;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GroupUser other)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream input)
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
			}
		}
	}

	private static readonly MessageParser<GroupUserList> _parser;

	private UnknownFieldSet _unknownFields;

	public const int GroupUsersFieldNumber = 1;

	private static readonly FieldCodec<Types.GroupUser> _repeated_groupUsers_codec;

	private readonly RepeatedField<Types.GroupUser> groupUsers_;

	public const int CursorFieldNumber = 2;

	private string cursor_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GroupUserList> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Types.GroupUser> GroupUsers => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Cursor
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GroupUserList()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GroupUserList(GroupUserList other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GroupUserList Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GroupUserList other)
	{
		return false;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 0;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GroupUserList other)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}
}
