using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using BlackDeck;
using BlackDeck.Network;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Nakama;
using Newtonsoft.Json.Linq;
using UnityEngine.Networking;

[assembly: AssemblyVersion("0.0.0.0")]
internal sealed class <>f__AnonymousType0<<id>j__TPar, <token>j__TPar, <delete>j__TPar, <time>j__TPar, <device_id>j__TPar, <device_model>j__TPar, <device_name>j__TPar, <device_type>j__TPar>
{
	private readonly <id>j__TPar <id>i__Field;

	private readonly <token>j__TPar <token>i__Field;

	private readonly <delete>j__TPar <delete>i__Field;

	private readonly <time>j__TPar <time>i__Field;

	private readonly <device_id>j__TPar <device_id>i__Field;

	private readonly <device_model>j__TPar <device_model>i__Field;

	private readonly <device_name>j__TPar <device_name>i__Field;

	private readonly <device_type>j__TPar <device_type>i__Field;

	public <id>j__TPar id
	{
		get
		{
			throw null;
		}
	}

	public <token>j__TPar token
	{
		get
		{
			throw null;
		}
	}

	public <delete>j__TPar delete
	{
		get
		{
			throw null;
		}
	}

	public <time>j__TPar time
	{
		get
		{
			throw null;
		}
	}

	public <device_id>j__TPar device_id
	{
		get
		{
			throw null;
		}
	}

	public <device_model>j__TPar device_model
	{
		get
		{
			throw null;
		}
	}

	public <device_name>j__TPar device_name
	{
		get
		{
			throw null;
		}
	}

	public <device_type>j__TPar device_type
	{
		get
		{
			throw null;
		}
	}

	public <>f__AnonymousType0(<id>j__TPar id, <token>j__TPar token, <delete>j__TPar delete, <time>j__TPar time, <device_id>j__TPar device_id, <device_model>j__TPar device_model, <device_name>j__TPar device_name, <device_type>j__TPar device_type)
	{
		throw null;
	}

	public override bool Equals(object value)
	{
		throw null;
	}

	public override int GetHashCode()
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}
}
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace Nakama.Protobuf
{
	public static class ApiReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		static ApiReflection()
		{
			throw null;
		}
	}
	public enum StoreProvider
	{
		AppleAppStore,
		GooglePlayStore,
		HuaweiAppGallery,
		FacebookInstantStore
	}
	public enum StoreEnvironment
	{
		Unknown,
		Sandbox,
		Production
	}
	public enum Operator
	{
		NoOverride,
		Best,
		Set,
		Increment,
		Decrement
	}
	public sealed class Account : IMessage<Account>, IMessage, IEquatable<Account>, IDeepCloneable<Account>, IBufferMessage, IApiAccount
	{
		private static readonly MessageParser<Account> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserFieldNumber = 1;

		private User user_;

		public const int WalletFieldNumber = 2;

		private string wallet_;

		public const int EmailFieldNumber = 3;

		private string email_;

		public const int DevicesFieldNumber = 4;

		private static readonly FieldCodec<AccountDevice> _repeated_devices_codec;

		private readonly RepeatedField<AccountDevice> devices_;

		public const int CustomIdFieldNumber = 5;

		private string customId_;

		public const int VerifyTimeFieldNumber = 6;

		private Timestamp verifyTime_;

		public const int DisableTimeFieldNumber = 7;

		private Timestamp disableTime_;

		public static MessageParser<Account> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public User User
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Wallet
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Email
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<AccountDevice> Devices
		{
			get
			{
				throw null;
			}
		}

		public string CustomId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp VerifyTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp DisableTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IEnumerable<IApiAccountDevice> IApiAccount.Devices
		{
			get
			{
				throw null;
			}
		}

		string IApiAccount.DisableTime
		{
			get
			{
				throw null;
			}
		}

		IApiUser IApiAccount.User
		{
			get
			{
				throw null;
			}
		}

		string IApiAccount.VerifyTime
		{
			get
			{
				throw null;
			}
		}

		public Account()
		{
			throw null;
		}

		public Account(Account other)
		{
			throw null;
		}

		public Account Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Account other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Account other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Account()
		{
			throw null;
		}
	}
	public sealed class AccountRefresh : IMessage<AccountRefresh>, IMessage, IEquatable<AccountRefresh>, IDeepCloneable<AccountRefresh>, IBufferMessage
	{
		private static readonly MessageParser<AccountRefresh> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountRefresh> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountRefresh()
		{
			throw null;
		}

		public AccountRefresh(AccountRefresh other)
		{
			throw null;
		}

		public AccountRefresh Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountRefresh other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountRefresh other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountRefresh()
		{
			throw null;
		}
	}
	public sealed class AccountApple : IMessage<AccountApple>, IMessage, IEquatable<AccountApple>, IDeepCloneable<AccountApple>, IBufferMessage
	{
		private static readonly MessageParser<AccountApple> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountApple> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountApple()
		{
			throw null;
		}

		public AccountApple(AccountApple other)
		{
			throw null;
		}

		public AccountApple Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountApple other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountApple other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountApple()
		{
			throw null;
		}
	}
	public sealed class AccountCustom : IMessage<AccountCustom>, IMessage, IEquatable<AccountCustom>, IDeepCloneable<AccountCustom>, IBufferMessage
	{
		private static readonly MessageParser<AccountCustom> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountCustom> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountCustom()
		{
			throw null;
		}

		public AccountCustom(AccountCustom other)
		{
			throw null;
		}

		public AccountCustom Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountCustom other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountCustom other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountCustom()
		{
			throw null;
		}
	}
	public sealed class AccountDevice : IMessage<AccountDevice>, IMessage, IEquatable<AccountDevice>, IDeepCloneable<AccountDevice>, IBufferMessage, IApiAccountDevice
	{
		private static readonly MessageParser<AccountDevice> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountDevice> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		IDictionary<string, string> IApiAccountDevice.Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountDevice()
		{
			throw null;
		}

		public AccountDevice(AccountDevice other)
		{
			throw null;
		}

		public AccountDevice Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountDevice other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountDevice other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountDevice()
		{
			throw null;
		}
	}
	public sealed class AccountEmail : IMessage<AccountEmail>, IMessage, IEquatable<AccountEmail>, IDeepCloneable<AccountEmail>, IBufferMessage
	{
		private static readonly MessageParser<AccountEmail> _parser;

		private UnknownFieldSet _unknownFields;

		public const int EmailFieldNumber = 1;

		private string email_;

		public const int PasswordFieldNumber = 2;

		private string password_;

		public const int VarsFieldNumber = 3;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountEmail> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Email
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Password
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountEmail()
		{
			throw null;
		}

		public AccountEmail(AccountEmail other)
		{
			throw null;
		}

		public AccountEmail Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountEmail other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountEmail other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountEmail()
		{
			throw null;
		}
	}
	public sealed class AccountFacebook : IMessage<AccountFacebook>, IMessage, IEquatable<AccountFacebook>, IDeepCloneable<AccountFacebook>, IBufferMessage
	{
		private static readonly MessageParser<AccountFacebook> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountFacebook> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountFacebook()
		{
			throw null;
		}

		public AccountFacebook(AccountFacebook other)
		{
			throw null;
		}

		public AccountFacebook Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountFacebook other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountFacebook other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountFacebook()
		{
			throw null;
		}
	}
	public sealed class AccountFacebookInstantGame : IMessage<AccountFacebookInstantGame>, IMessage, IEquatable<AccountFacebookInstantGame>, IDeepCloneable<AccountFacebookInstantGame>, IBufferMessage
	{
		private static readonly MessageParser<AccountFacebookInstantGame> _parser;

		private UnknownFieldSet _unknownFields;

		public const int SignedPlayerInfoFieldNumber = 1;

		private string signedPlayerInfo_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountFacebookInstantGame> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string SignedPlayerInfo
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountFacebookInstantGame()
		{
			throw null;
		}

		public AccountFacebookInstantGame(AccountFacebookInstantGame other)
		{
			throw null;
		}

		public AccountFacebookInstantGame Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountFacebookInstantGame other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountFacebookInstantGame other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountFacebookInstantGame()
		{
			throw null;
		}
	}
	public sealed class AccountGameCenter : IMessage<AccountGameCenter>, IMessage, IEquatable<AccountGameCenter>, IDeepCloneable<AccountGameCenter>, IBufferMessage
	{
		private static readonly MessageParser<AccountGameCenter> _parser;

		private UnknownFieldSet _unknownFields;

		public const int PlayerIdFieldNumber = 1;

		private string playerId_;

		public const int BundleIdFieldNumber = 2;

		private string bundleId_;

		public const int TimestampSecondsFieldNumber = 3;

		private long timestampSeconds_;

		public const int SaltFieldNumber = 4;

		private string salt_;

		public const int SignatureFieldNumber = 5;

		private string signature_;

		public const int PublicKeyUrlFieldNumber = 6;

		private string publicKeyUrl_;

		public const int VarsFieldNumber = 7;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountGameCenter> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string PlayerId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string BundleId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long TimestampSeconds
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Salt
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Signature
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PublicKeyUrl
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountGameCenter()
		{
			throw null;
		}

		public AccountGameCenter(AccountGameCenter other)
		{
			throw null;
		}

		public AccountGameCenter Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountGameCenter other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountGameCenter other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountGameCenter()
		{
			throw null;
		}
	}
	public sealed class AccountGoogle : IMessage<AccountGoogle>, IMessage, IEquatable<AccountGoogle>, IDeepCloneable<AccountGoogle>, IBufferMessage
	{
		private static readonly MessageParser<AccountGoogle> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountGoogle> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountGoogle()
		{
			throw null;
		}

		public AccountGoogle(AccountGoogle other)
		{
			throw null;
		}

		public AccountGoogle Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountGoogle other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountGoogle other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountGoogle()
		{
			throw null;
		}
	}
	public sealed class AccountSteam : IMessage<AccountSteam>, IMessage, IEquatable<AccountSteam>, IDeepCloneable<AccountSteam>, IBufferMessage
	{
		private static readonly MessageParser<AccountSteam> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<AccountSteam> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public AccountSteam()
		{
			throw null;
		}

		public AccountSteam(AccountSteam other)
		{
			throw null;
		}

		public AccountSteam Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AccountSteam other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AccountSteam other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AccountSteam()
		{
			throw null;
		}
	}
	public sealed class AddFriendsRequest : IMessage<AddFriendsRequest>, IMessage, IEquatable<AddFriendsRequest>, IDeepCloneable<AddFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<AddFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdsFieldNumber = 1;

		private static readonly FieldCodec<string> _repeated_ids_codec;

		private readonly RepeatedField<string> ids_;

		public const int UsernamesFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_usernames_codec;

		private readonly RepeatedField<string> usernames_;

		public const int MetadataFieldNumber = 3;

		private string metadata_;

		public static MessageParser<AddFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Ids
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Usernames
		{
			get
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AddFriendsRequest()
		{
			throw null;
		}

		public AddFriendsRequest(AddFriendsRequest other)
		{
			throw null;
		}

		public AddFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AddFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AddFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AddFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class AddGroupUsersRequest : IMessage<AddGroupUsersRequest>, IMessage, IEquatable<AddGroupUsersRequest>, IDeepCloneable<AddGroupUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<AddGroupUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int UserIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_userIds_codec;

		private readonly RepeatedField<string> userIds_;

		public static MessageParser<AddGroupUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> UserIds
		{
			get
			{
				throw null;
			}
		}

		public AddGroupUsersRequest()
		{
			throw null;
		}

		public AddGroupUsersRequest(AddGroupUsersRequest other)
		{
			throw null;
		}

		public AddGroupUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AddGroupUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AddGroupUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AddGroupUsersRequest()
		{
			throw null;
		}
	}
	public sealed class SessionRefreshRequest : IMessage<SessionRefreshRequest>, IMessage, IEquatable<SessionRefreshRequest>, IDeepCloneable<SessionRefreshRequest>, IBufferMessage
	{
		private static readonly MessageParser<SessionRefreshRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int VarsFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_vars_codec;

		private readonly MapField<string, string> vars_;

		public static MessageParser<SessionRefreshRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public SessionRefreshRequest()
		{
			throw null;
		}

		public SessionRefreshRequest(SessionRefreshRequest other)
		{
			throw null;
		}

		public SessionRefreshRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(SessionRefreshRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(SessionRefreshRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static SessionRefreshRequest()
		{
			throw null;
		}
	}
	public sealed class SessionLogoutRequest : IMessage<SessionLogoutRequest>, IMessage, IEquatable<SessionLogoutRequest>, IDeepCloneable<SessionLogoutRequest>, IBufferMessage
	{
		private static readonly MessageParser<SessionLogoutRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_;

		public const int RefreshTokenFieldNumber = 2;

		private string refreshToken_;

		public static MessageParser<SessionLogoutRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string RefreshToken
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public SessionLogoutRequest()
		{
			throw null;
		}

		public SessionLogoutRequest(SessionLogoutRequest other)
		{
			throw null;
		}

		public SessionLogoutRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(SessionLogoutRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(SessionLogoutRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static SessionLogoutRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateAppleRequest : IMessage<AuthenticateAppleRequest>, IMessage, IEquatable<AuthenticateAppleRequest>, IDeepCloneable<AuthenticateAppleRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateAppleRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountApple account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateAppleRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountApple Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateAppleRequest()
		{
			throw null;
		}

		public AuthenticateAppleRequest(AuthenticateAppleRequest other)
		{
			throw null;
		}

		public AuthenticateAppleRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateAppleRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateAppleRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateAppleRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateCustomRequest : IMessage<AuthenticateCustomRequest>, IMessage, IEquatable<AuthenticateCustomRequest>, IDeepCloneable<AuthenticateCustomRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateCustomRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountCustom account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateCustomRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountCustom Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateCustomRequest()
		{
			throw null;
		}

		public AuthenticateCustomRequest(AuthenticateCustomRequest other)
		{
			throw null;
		}

		public AuthenticateCustomRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateCustomRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateCustomRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateCustomRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateDeviceRequest : IMessage<AuthenticateDeviceRequest>, IMessage, IEquatable<AuthenticateDeviceRequest>, IDeepCloneable<AuthenticateDeviceRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateDeviceRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountDevice account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateDeviceRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountDevice Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateDeviceRequest()
		{
			throw null;
		}

		public AuthenticateDeviceRequest(AuthenticateDeviceRequest other)
		{
			throw null;
		}

		public AuthenticateDeviceRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateDeviceRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateDeviceRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateDeviceRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateEmailRequest : IMessage<AuthenticateEmailRequest>, IMessage, IEquatable<AuthenticateEmailRequest>, IDeepCloneable<AuthenticateEmailRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateEmailRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountEmail account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateEmailRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountEmail Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateEmailRequest()
		{
			throw null;
		}

		public AuthenticateEmailRequest(AuthenticateEmailRequest other)
		{
			throw null;
		}

		public AuthenticateEmailRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateEmailRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateEmailRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateEmailRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateFacebookRequest : IMessage<AuthenticateFacebookRequest>, IMessage, IEquatable<AuthenticateFacebookRequest>, IDeepCloneable<AuthenticateFacebookRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateFacebookRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountFacebook account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public const int SyncFieldNumber = 4;

		private static readonly FieldCodec<bool?> _single_sync_codec;

		private bool? sync_;

		public static MessageParser<AuthenticateFacebookRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountFacebook Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Sync
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateFacebookRequest()
		{
			throw null;
		}

		public AuthenticateFacebookRequest(AuthenticateFacebookRequest other)
		{
			throw null;
		}

		public AuthenticateFacebookRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateFacebookRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateFacebookRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateFacebookRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateFacebookInstantGameRequest : IMessage<AuthenticateFacebookInstantGameRequest>, IMessage, IEquatable<AuthenticateFacebookInstantGameRequest>, IDeepCloneable<AuthenticateFacebookInstantGameRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateFacebookInstantGameRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountFacebookInstantGame account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateFacebookInstantGameRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountFacebookInstantGame Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateFacebookInstantGameRequest()
		{
			throw null;
		}

		public AuthenticateFacebookInstantGameRequest(AuthenticateFacebookInstantGameRequest other)
		{
			throw null;
		}

		public AuthenticateFacebookInstantGameRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateFacebookInstantGameRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateFacebookInstantGameRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateFacebookInstantGameRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateGameCenterRequest : IMessage<AuthenticateGameCenterRequest>, IMessage, IEquatable<AuthenticateGameCenterRequest>, IDeepCloneable<AuthenticateGameCenterRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateGameCenterRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountGameCenter account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateGameCenterRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountGameCenter Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateGameCenterRequest()
		{
			throw null;
		}

		public AuthenticateGameCenterRequest(AuthenticateGameCenterRequest other)
		{
			throw null;
		}

		public AuthenticateGameCenterRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateGameCenterRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateGameCenterRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateGameCenterRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateGoogleRequest : IMessage<AuthenticateGoogleRequest>, IMessage, IEquatable<AuthenticateGoogleRequest>, IDeepCloneable<AuthenticateGoogleRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateGoogleRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountGoogle account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public static MessageParser<AuthenticateGoogleRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountGoogle Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateGoogleRequest()
		{
			throw null;
		}

		public AuthenticateGoogleRequest(AuthenticateGoogleRequest other)
		{
			throw null;
		}

		public AuthenticateGoogleRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateGoogleRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateGoogleRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateGoogleRequest()
		{
			throw null;
		}
	}
	public sealed class AuthenticateSteamRequest : IMessage<AuthenticateSteamRequest>, IMessage, IEquatable<AuthenticateSteamRequest>, IDeepCloneable<AuthenticateSteamRequest>, IBufferMessage
	{
		private static readonly MessageParser<AuthenticateSteamRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountSteam account_;

		public const int CreateFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_create_codec;

		private bool? create_;

		public const int UsernameFieldNumber = 3;

		private string username_;

		public const int SyncFieldNumber = 4;

		private static readonly FieldCodec<bool?> _single_sync_codec;

		private bool? sync_;

		public static MessageParser<AuthenticateSteamRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountSteam Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Create
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Sync
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public AuthenticateSteamRequest()
		{
			throw null;
		}

		public AuthenticateSteamRequest(AuthenticateSteamRequest other)
		{
			throw null;
		}

		public AuthenticateSteamRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(AuthenticateSteamRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(AuthenticateSteamRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static AuthenticateSteamRequest()
		{
			throw null;
		}
	}
	public sealed class BanGroupUsersRequest : IMessage<BanGroupUsersRequest>, IMessage, IEquatable<BanGroupUsersRequest>, IDeepCloneable<BanGroupUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<BanGroupUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int UserIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_userIds_codec;

		private readonly RepeatedField<string> userIds_;

		public static MessageParser<BanGroupUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> UserIds
		{
			get
			{
				throw null;
			}
		}

		public BanGroupUsersRequest()
		{
			throw null;
		}

		public BanGroupUsersRequest(BanGroupUsersRequest other)
		{
			throw null;
		}

		public BanGroupUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(BanGroupUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(BanGroupUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static BanGroupUsersRequest()
		{
			throw null;
		}
	}
	public sealed class BlockFriendsRequest : IMessage<BlockFriendsRequest>, IMessage, IEquatable<BlockFriendsRequest>, IDeepCloneable<BlockFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<BlockFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdsFieldNumber = 1;

		private static readonly FieldCodec<string> _repeated_ids_codec;

		private readonly RepeatedField<string> ids_;

		public const int UsernamesFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_usernames_codec;

		private readonly RepeatedField<string> usernames_;

		public static MessageParser<BlockFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Ids
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Usernames
		{
			get
			{
				throw null;
			}
		}

		public BlockFriendsRequest()
		{
			throw null;
		}

		public BlockFriendsRequest(BlockFriendsRequest other)
		{
			throw null;
		}

		public BlockFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(BlockFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(BlockFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static BlockFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class ChannelMessage : IMessage<ChannelMessage>, IMessage, IEquatable<ChannelMessage>, IDeepCloneable<ChannelMessage>, IBufferMessage, IApiChannelMessage
	{
		private static readonly MessageParser<ChannelMessage> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ChannelIdFieldNumber = 1;

		private string channelId_;

		public const int MessageIdFieldNumber = 2;

		private string messageId_;

		public const int CodeFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_code_codec;

		private int? code_;

		public const int SenderIdFieldNumber = 4;

		private string senderId_;

		public const int UsernameFieldNumber = 5;

		private string username_;

		public const int ContentFieldNumber = 6;

		private string content_;

		public const int CreateTimeFieldNumber = 7;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 8;

		private Timestamp updateTime_;

		public const int PersistentFieldNumber = 9;

		private static readonly FieldCodec<bool?> _single_persistent_codec;

		private bool? persistent_;

		public const int RoomNameFieldNumber = 10;

		private string roomName_;

		public const int GroupIdFieldNumber = 11;

		private string groupId_;

		public const int UserIdOneFieldNumber = 12;

		private string userIdOne_;

		public const int UserIdTwoFieldNumber = 13;

		private string userIdTwo_;

		public static MessageParser<ChannelMessage> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string ChannelId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string MessageId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Code
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string SenderId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Content
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persistent
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string RoomName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string UserIdOne
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string UserIdTwo
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IApiChannelMessage.CreateTime
		{
			get
			{
				throw null;
			}
		}

		string IApiChannelMessage.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		int IApiChannelMessage.Code
		{
			get
			{
				throw null;
			}
		}

		bool IApiChannelMessage.Persistent
		{
			get
			{
				throw null;
			}
		}

		public ChannelMessage()
		{
			throw null;
		}

		public ChannelMessage(ChannelMessage other)
		{
			throw null;
		}

		public ChannelMessage Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ChannelMessage other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ChannelMessage other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ChannelMessage()
		{
			throw null;
		}
	}
	public sealed class ChannelMessageList : IMessage<ChannelMessageList>, IMessage, IEquatable<ChannelMessageList>, IDeepCloneable<ChannelMessageList>, IBufferMessage, IApiChannelMessageList
	{
		private static readonly MessageParser<ChannelMessageList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int MessagesFieldNumber = 1;

		private static readonly FieldCodec<ChannelMessage> _repeated_messages_codec;

		private readonly RepeatedField<ChannelMessage> messages_;

		public const int NextCursorFieldNumber = 2;

		private string nextCursor_;

		public const int PrevCursorFieldNumber = 3;

		private string prevCursor_;

		public const int CacheableCursorFieldNumber = 4;

		private string cacheableCursor_;

		public static MessageParser<ChannelMessageList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<ChannelMessage> Messages
		{
			get
			{
				throw null;
			}
		}

		public string NextCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PrevCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CacheableCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IEnumerable<IApiChannelMessage> IApiChannelMessageList.Messages
		{
			get
			{
				throw null;
			}
		}

		public ChannelMessageList()
		{
			throw null;
		}

		public ChannelMessageList(ChannelMessageList other)
		{
			throw null;
		}

		public ChannelMessageList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ChannelMessageList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ChannelMessageList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ChannelMessageList()
		{
			throw null;
		}
	}
	public sealed class CreateGroupRequest : IMessage<CreateGroupRequest>, IMessage, IEquatable<CreateGroupRequest>, IDeepCloneable<CreateGroupRequest>, IBufferMessage
	{
		private static readonly MessageParser<CreateGroupRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_;

		public const int DescriptionFieldNumber = 2;

		private string description_;

		public const int LangTagFieldNumber = 3;

		private string langTag_;

		public const int AvatarUrlFieldNumber = 4;

		private string avatarUrl_;

		public const int OpenFieldNumber = 5;

		private bool open_;

		public const int MaxCountFieldNumber = 6;

		private int maxCount_;

		public static MessageParser<CreateGroupRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Description
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AvatarUrl
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Open
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CreateGroupRequest()
		{
			throw null;
		}

		public CreateGroupRequest(CreateGroupRequest other)
		{
			throw null;
		}

		public CreateGroupRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(CreateGroupRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(CreateGroupRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static CreateGroupRequest()
		{
			throw null;
		}
	}
	public sealed class DeleteFriendsRequest : IMessage<DeleteFriendsRequest>, IMessage, IEquatable<DeleteFriendsRequest>, IDeepCloneable<DeleteFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<DeleteFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdsFieldNumber = 1;

		private static readonly FieldCodec<string> _repeated_ids_codec;

		private readonly RepeatedField<string> ids_;

		public const int UsernamesFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_usernames_codec;

		private readonly RepeatedField<string> usernames_;

		public static MessageParser<DeleteFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Ids
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Usernames
		{
			get
			{
				throw null;
			}
		}

		public DeleteFriendsRequest()
		{
			throw null;
		}

		public DeleteFriendsRequest(DeleteFriendsRequest other)
		{
			throw null;
		}

		public DeleteFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class DeleteGroupRequest : IMessage<DeleteGroupRequest>, IMessage, IEquatable<DeleteGroupRequest>, IDeepCloneable<DeleteGroupRequest>, IBufferMessage
	{
		private static readonly MessageParser<DeleteGroupRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public static MessageParser<DeleteGroupRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DeleteGroupRequest()
		{
			throw null;
		}

		public DeleteGroupRequest(DeleteGroupRequest other)
		{
			throw null;
		}

		public DeleteGroupRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteGroupRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteGroupRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteGroupRequest()
		{
			throw null;
		}
	}
	public sealed class DeleteLeaderboardRecordRequest : IMessage<DeleteLeaderboardRecordRequest>, IMessage, IEquatable<DeleteLeaderboardRecordRequest>, IDeepCloneable<DeleteLeaderboardRecordRequest>, IBufferMessage
	{
		private static readonly MessageParser<DeleteLeaderboardRecordRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LeaderboardIdFieldNumber = 1;

		private string leaderboardId_;

		public static MessageParser<DeleteLeaderboardRecordRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string LeaderboardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DeleteLeaderboardRecordRequest()
		{
			throw null;
		}

		public DeleteLeaderboardRecordRequest(DeleteLeaderboardRecordRequest other)
		{
			throw null;
		}

		public DeleteLeaderboardRecordRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteLeaderboardRecordRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteLeaderboardRecordRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteLeaderboardRecordRequest()
		{
			throw null;
		}
	}
	public sealed class DeleteNotificationsRequest : IMessage<DeleteNotificationsRequest>, IMessage, IEquatable<DeleteNotificationsRequest>, IDeepCloneable<DeleteNotificationsRequest>, IBufferMessage
	{
		private static readonly MessageParser<DeleteNotificationsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdsFieldNumber = 1;

		private static readonly FieldCodec<string> _repeated_ids_codec;

		private readonly RepeatedField<string> ids_;

		public static MessageParser<DeleteNotificationsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Ids
		{
			get
			{
				throw null;
			}
		}

		public DeleteNotificationsRequest()
		{
			throw null;
		}

		public DeleteNotificationsRequest(DeleteNotificationsRequest other)
		{
			throw null;
		}

		public DeleteNotificationsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteNotificationsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteNotificationsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteNotificationsRequest()
		{
			throw null;
		}
	}
	public sealed class DeleteTournamentRecordRequest : IMessage<DeleteTournamentRecordRequest>, IMessage, IEquatable<DeleteTournamentRecordRequest>, IDeepCloneable<DeleteTournamentRecordRequest>, IBufferMessage
	{
		private static readonly MessageParser<DeleteTournamentRecordRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TournamentIdFieldNumber = 1;

		private string tournamentId_;

		public static MessageParser<DeleteTournamentRecordRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string TournamentId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DeleteTournamentRecordRequest()
		{
			throw null;
		}

		public DeleteTournamentRecordRequest(DeleteTournamentRecordRequest other)
		{
			throw null;
		}

		public DeleteTournamentRecordRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteTournamentRecordRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteTournamentRecordRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteTournamentRecordRequest()
		{
			throw null;
		}
	}
	public sealed class DeleteStorageObjectId : IMessage<DeleteStorageObjectId>, IMessage, IEquatable<DeleteStorageObjectId>, IDeepCloneable<DeleteStorageObjectId>, IBufferMessage
	{
		private static readonly MessageParser<DeleteStorageObjectId> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CollectionFieldNumber = 1;

		private string collection_;

		public const int KeyFieldNumber = 2;

		private string key_;

		public const int VersionFieldNumber = 3;

		private string version_;

		public static MessageParser<DeleteStorageObjectId> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Collection
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Key
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DeleteStorageObjectId()
		{
			throw null;
		}

		public DeleteStorageObjectId(DeleteStorageObjectId other)
		{
			throw null;
		}

		public DeleteStorageObjectId Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteStorageObjectId other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteStorageObjectId other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteStorageObjectId()
		{
			throw null;
		}
	}
	public sealed class DeleteStorageObjectsRequest : IMessage<DeleteStorageObjectsRequest>, IMessage, IEquatable<DeleteStorageObjectsRequest>, IDeepCloneable<DeleteStorageObjectsRequest>, IBufferMessage
	{
		private static readonly MessageParser<DeleteStorageObjectsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ObjectIdsFieldNumber = 1;

		private static readonly FieldCodec<DeleteStorageObjectId> _repeated_objectIds_codec;

		private readonly RepeatedField<DeleteStorageObjectId> objectIds_;

		public static MessageParser<DeleteStorageObjectsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<DeleteStorageObjectId> ObjectIds
		{
			get
			{
				throw null;
			}
		}

		public DeleteStorageObjectsRequest()
		{
			throw null;
		}

		public DeleteStorageObjectsRequest(DeleteStorageObjectsRequest other)
		{
			throw null;
		}

		public DeleteStorageObjectsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DeleteStorageObjectsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DeleteStorageObjectsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DeleteStorageObjectsRequest()
		{
			throw null;
		}
	}
	public sealed class Event : IMessage<Event>, IMessage, IEquatable<Event>, IDeepCloneable<Event>, IBufferMessage
	{
		private static readonly MessageParser<Event> _parser;

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_;

		public const int PropertiesFieldNumber = 2;

		private static readonly MapField<string, string>.Codec _map_properties_codec;

		private readonly MapField<string, string> properties_;

		public const int TimestampFieldNumber = 3;

		private Timestamp timestamp_;

		public const int ExternalFieldNumber = 4;

		private bool external_;

		public static MessageParser<Event> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MapField<string, string> Properties
		{
			get
			{
				throw null;
			}
		}

		public Timestamp Timestamp
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool External
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Event()
		{
			throw null;
		}

		public Event(Event other)
		{
			throw null;
		}

		public Event Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Event other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Event other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Event()
		{
			throw null;
		}
	}
	public sealed class Friend : IMessage<Friend>, IMessage, IEquatable<Friend>, IDeepCloneable<Friend>, IBufferMessage
	{
		public static class Types
		{
			public enum State
			{
				Friend,
				InviteSent,
				InviteReceived,
				Blocked
			}
		}

		private static readonly MessageParser<Friend> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserFieldNumber = 1;

		private User user_;

		public const int StateFieldNumber = 2;

		private static readonly FieldCodec<int?> _single_state_codec;

		private int? state_;

		public const int UpdateTimeFieldNumber = 3;

		private Timestamp updateTime_;

		public const int MetadataFieldNumber = 4;

		private string metadata_;

		public static MessageParser<Friend> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public User User
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? State
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Friend()
		{
			throw null;
		}

		public Friend(Friend other)
		{
			throw null;
		}

		public Friend Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Friend other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Friend other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Friend()
		{
			throw null;
		}
	}
	public sealed class FriendList : IMessage<FriendList>, IMessage, IEquatable<FriendList>, IDeepCloneable<FriendList>, IBufferMessage
	{
		private static readonly MessageParser<FriendList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int FriendsFieldNumber = 1;

		private static readonly FieldCodec<Friend> _repeated_friends_codec;

		private readonly RepeatedField<Friend> friends_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<FriendList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Friend> Friends
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public FriendList()
		{
			throw null;
		}

		public FriendList(FriendList other)
		{
			throw null;
		}

		public FriendList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(FriendList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(FriendList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static FriendList()
		{
			throw null;
		}
	}
	public sealed class FriendsOfFriendsList : IMessage<FriendsOfFriendsList>, IMessage, IEquatable<FriendsOfFriendsList>, IDeepCloneable<FriendsOfFriendsList>, IBufferMessage
	{
		public static class Types
		{
			public sealed class FriendOfFriend : IMessage<FriendOfFriend>, IMessage, IEquatable<FriendOfFriend>, IDeepCloneable<FriendOfFriend>, IBufferMessage
			{
				private static readonly MessageParser<FriendOfFriend> _parser;

				private UnknownFieldSet _unknownFields;

				public const int ReferrerFieldNumber = 1;

				private string referrer_;

				public const int UserFieldNumber = 2;

				private User user_;

				public static MessageParser<FriendOfFriend> Parser
				{
					get
					{
						throw null;
					}
				}

				public static MessageDescriptor Descriptor
				{
					get
					{
						throw null;
					}
				}

				MessageDescriptor IMessage.Descriptor
				{
					get
					{
						throw null;
					}
				}

				public string Referrer
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public User User
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public FriendOfFriend()
				{
					throw null;
				}

				public FriendOfFriend(FriendOfFriend other)
				{
					throw null;
				}

				public FriendOfFriend Clone()
				{
					throw null;
				}

				public override bool Equals(object other)
				{
					throw null;
				}

				public bool Equals(FriendOfFriend other)
				{
					throw null;
				}

				public override int GetHashCode()
				{
					throw null;
				}

				public override string ToString()
				{
					throw null;
				}

				public void WriteTo(CodedOutputStream output)
				{
					throw null;
				}

				void IBufferMessage.InternalWriteTo(ref WriteContext output)
				{
					throw null;
				}

				public int CalculateSize()
				{
					throw null;
				}

				public void MergeFrom(FriendOfFriend other)
				{
					throw null;
				}

				public void MergeFrom(CodedInputStream input)
				{
					throw null;
				}

				void IBufferMessage.InternalMergeFrom(ref ParseContext input)
				{
					throw null;
				}

				static FriendOfFriend()
				{
					throw null;
				}
			}
		}

		private static readonly MessageParser<FriendsOfFriendsList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int FriendsOfFriendsFieldNumber = 1;

		private static readonly FieldCodec<Types.FriendOfFriend> _repeated_friendsOfFriends_codec;

		private readonly RepeatedField<Types.FriendOfFriend> friendsOfFriends_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<FriendsOfFriendsList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Types.FriendOfFriend> FriendsOfFriends
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public FriendsOfFriendsList()
		{
			throw null;
		}

		public FriendsOfFriendsList(FriendsOfFriendsList other)
		{
			throw null;
		}

		public FriendsOfFriendsList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(FriendsOfFriendsList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(FriendsOfFriendsList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static FriendsOfFriendsList()
		{
			throw null;
		}
	}
	public sealed class GetUsersRequest : IMessage<GetUsersRequest>, IMessage, IEquatable<GetUsersRequest>, IDeepCloneable<GetUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<GetUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdsFieldNumber = 1;

		private static readonly FieldCodec<string> _repeated_ids_codec;

		private readonly RepeatedField<string> ids_;

		public const int UsernamesFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_usernames_codec;

		private readonly RepeatedField<string> usernames_;

		public const int FacebookIdsFieldNumber = 3;

		private static readonly FieldCodec<string> _repeated_facebookIds_codec;

		private readonly RepeatedField<string> facebookIds_;

		public static MessageParser<GetUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Ids
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> Usernames
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<string> FacebookIds
		{
			get
			{
				throw null;
			}
		}

		public GetUsersRequest()
		{
			throw null;
		}

		public GetUsersRequest(GetUsersRequest other)
		{
			throw null;
		}

		public GetUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(GetUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(GetUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static GetUsersRequest()
		{
			throw null;
		}
	}
	public sealed class GetSubscriptionRequest : IMessage<GetSubscriptionRequest>, IMessage, IEquatable<GetSubscriptionRequest>, IDeepCloneable<GetSubscriptionRequest>, IBufferMessage
	{
		private static readonly MessageParser<GetSubscriptionRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ProductIdFieldNumber = 1;

		private string productId_;

		public static MessageParser<GetSubscriptionRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string ProductId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public GetSubscriptionRequest()
		{
			throw null;
		}

		public GetSubscriptionRequest(GetSubscriptionRequest other)
		{
			throw null;
		}

		public GetSubscriptionRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(GetSubscriptionRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(GetSubscriptionRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static GetSubscriptionRequest()
		{
			throw null;
		}
	}
	public sealed class Group : IMessage<Group>, IMessage, IEquatable<Group>, IDeepCloneable<Group>, IBufferMessage
	{
		private static readonly MessageParser<Group> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int CreatorIdFieldNumber = 2;

		private string creatorId_;

		public const int NameFieldNumber = 3;

		private string name_;

		public const int DescriptionFieldNumber = 4;

		private string description_;

		public const int LangTagFieldNumber = 5;

		private string langTag_;

		public const int MetadataFieldNumber = 6;

		private string metadata_;

		public const int AvatarUrlFieldNumber = 7;

		private string avatarUrl_;

		public const int OpenFieldNumber = 8;

		private static readonly FieldCodec<bool?> _single_open_codec;

		private bool? open_;

		public const int EdgeCountFieldNumber = 9;

		private int edgeCount_;

		public const int MaxCountFieldNumber = 10;

		private int maxCount_;

		public const int CreateTimeFieldNumber = 11;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 12;

		private Timestamp updateTime_;

		public static MessageParser<Group> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CreatorId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Description
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AvatarUrl
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Open
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int EdgeCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int MaxCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Group()
		{
			throw null;
		}

		public Group(Group other)
		{
			throw null;
		}

		public Group Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Group other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Group other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Group()
		{
			throw null;
		}
	}
	public sealed class GroupList : IMessage<GroupList>, IMessage, IEquatable<GroupList>, IDeepCloneable<GroupList>, IBufferMessage
	{
		private static readonly MessageParser<GroupList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupsFieldNumber = 1;

		private static readonly FieldCodec<Group> _repeated_groups_codec;

		private readonly RepeatedField<Group> groups_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<GroupList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Group> Groups
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public GroupList()
		{
			throw null;
		}

		public GroupList(GroupList other)
		{
			throw null;
		}

		public GroupList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(GroupList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(GroupList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static GroupList()
		{
			throw null;
		}
	}
	public sealed class GroupUserList : IMessage<GroupUserList>, IMessage, IEquatable<GroupUserList>, IDeepCloneable<GroupUserList>, IBufferMessage
	{
		public static class Types
		{
			public sealed class GroupUser : IMessage<GroupUser>, IMessage, IEquatable<GroupUser>, IDeepCloneable<GroupUser>, IBufferMessage
			{
				public static class Types
				{
					public enum State
					{
						Superadmin,
						Admin,
						Member,
						JoinRequest
					}
				}

				private static readonly MessageParser<GroupUser> _parser;

				private UnknownFieldSet _unknownFields;

				public const int UserFieldNumber = 1;

				private User user_;

				public const int StateFieldNumber = 2;

				private static readonly FieldCodec<int?> _single_state_codec;

				private int? state_;

				public static MessageParser<GroupUser> Parser
				{
					get
					{
						throw null;
					}
				}

				public static MessageDescriptor Descriptor
				{
					get
					{
						throw null;
					}
				}

				MessageDescriptor IMessage.Descriptor
				{
					get
					{
						throw null;
					}
				}

				public User User
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public int? State
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public GroupUser()
				{
					throw null;
				}

				public GroupUser(GroupUser other)
				{
					throw null;
				}

				public GroupUser Clone()
				{
					throw null;
				}

				public override bool Equals(object other)
				{
					throw null;
				}

				public bool Equals(GroupUser other)
				{
					throw null;
				}

				public override int GetHashCode()
				{
					throw null;
				}

				public override string ToString()
				{
					throw null;
				}

				public void WriteTo(CodedOutputStream output)
				{
					throw null;
				}

				void IBufferMessage.InternalWriteTo(ref WriteContext output)
				{
					throw null;
				}

				public int CalculateSize()
				{
					throw null;
				}

				public void MergeFrom(GroupUser other)
				{
					throw null;
				}

				public void MergeFrom(CodedInputStream input)
				{
					throw null;
				}

				void IBufferMessage.InternalMergeFrom(ref ParseContext input)
				{
					throw null;
				}

				static GroupUser()
				{
					throw null;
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

		public static MessageParser<GroupUserList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Types.GroupUser> GroupUsers
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public GroupUserList()
		{
			throw null;
		}

		public GroupUserList(GroupUserList other)
		{
			throw null;
		}

		public GroupUserList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(GroupUserList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(GroupUserList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static GroupUserList()
		{
			throw null;
		}
	}
	public sealed class ImportFacebookFriendsRequest : IMessage<ImportFacebookFriendsRequest>, IMessage, IEquatable<ImportFacebookFriendsRequest>, IDeepCloneable<ImportFacebookFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ImportFacebookFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountFacebook account_;

		public const int ResetFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_reset_codec;

		private bool? reset_;

		public static MessageParser<ImportFacebookFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountFacebook Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Reset
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ImportFacebookFriendsRequest()
		{
			throw null;
		}

		public ImportFacebookFriendsRequest(ImportFacebookFriendsRequest other)
		{
			throw null;
		}

		public ImportFacebookFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ImportFacebookFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ImportFacebookFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ImportFacebookFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class ImportSteamFriendsRequest : IMessage<ImportSteamFriendsRequest>, IMessage, IEquatable<ImportSteamFriendsRequest>, IDeepCloneable<ImportSteamFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ImportSteamFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountSteam account_;

		public const int ResetFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_reset_codec;

		private bool? reset_;

		public static MessageParser<ImportSteamFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountSteam Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Reset
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ImportSteamFriendsRequest()
		{
			throw null;
		}

		public ImportSteamFriendsRequest(ImportSteamFriendsRequest other)
		{
			throw null;
		}

		public ImportSteamFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ImportSteamFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ImportSteamFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ImportSteamFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class JoinGroupRequest : IMessage<JoinGroupRequest>, IMessage, IEquatable<JoinGroupRequest>, IDeepCloneable<JoinGroupRequest>, IBufferMessage
	{
		private static readonly MessageParser<JoinGroupRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public static MessageParser<JoinGroupRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public JoinGroupRequest()
		{
			throw null;
		}

		public JoinGroupRequest(JoinGroupRequest other)
		{
			throw null;
		}

		public JoinGroupRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(JoinGroupRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(JoinGroupRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static JoinGroupRequest()
		{
			throw null;
		}
	}
	public sealed class JoinTournamentRequest : IMessage<JoinTournamentRequest>, IMessage, IEquatable<JoinTournamentRequest>, IDeepCloneable<JoinTournamentRequest>, IBufferMessage
	{
		private static readonly MessageParser<JoinTournamentRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TournamentIdFieldNumber = 1;

		private string tournamentId_;

		public static MessageParser<JoinTournamentRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string TournamentId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public JoinTournamentRequest()
		{
			throw null;
		}

		public JoinTournamentRequest(JoinTournamentRequest other)
		{
			throw null;
		}

		public JoinTournamentRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(JoinTournamentRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(JoinTournamentRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static JoinTournamentRequest()
		{
			throw null;
		}
	}
	public sealed class KickGroupUsersRequest : IMessage<KickGroupUsersRequest>, IMessage, IEquatable<KickGroupUsersRequest>, IDeepCloneable<KickGroupUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<KickGroupUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int UserIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_userIds_codec;

		private readonly RepeatedField<string> userIds_;

		public static MessageParser<KickGroupUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> UserIds
		{
			get
			{
				throw null;
			}
		}

		public KickGroupUsersRequest()
		{
			throw null;
		}

		public KickGroupUsersRequest(KickGroupUsersRequest other)
		{
			throw null;
		}

		public KickGroupUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(KickGroupUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(KickGroupUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static KickGroupUsersRequest()
		{
			throw null;
		}
	}
	public sealed class Leaderboard : IMessage<Leaderboard>, IMessage, IEquatable<Leaderboard>, IDeepCloneable<Leaderboard>, IBufferMessage
	{
		private static readonly MessageParser<Leaderboard> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int SortOrderFieldNumber = 2;

		private uint sortOrder_;

		public const int OperatorFieldNumber = 3;

		private Operator operator_;

		public const int PrevResetFieldNumber = 4;

		private uint prevReset_;

		public const int NextResetFieldNumber = 5;

		private uint nextReset_;

		public const int MetadataFieldNumber = 6;

		private string metadata_;

		public const int CreateTimeFieldNumber = 7;

		private Timestamp createTime_;

		public const int AuthoritativeFieldNumber = 8;

		private bool authoritative_;

		public static MessageParser<Leaderboard> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint SortOrder
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Operator Operator
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint PrevReset
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint NextReset
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Authoritative
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Leaderboard()
		{
			throw null;
		}

		public Leaderboard(Leaderboard other)
		{
			throw null;
		}

		public Leaderboard Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Leaderboard other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Leaderboard other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Leaderboard()
		{
			throw null;
		}
	}
	public sealed class LeaderboardList : IMessage<LeaderboardList>, IMessage, IEquatable<LeaderboardList>, IDeepCloneable<LeaderboardList>, IBufferMessage
	{
		private static readonly MessageParser<LeaderboardList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LeaderboardsFieldNumber = 1;

		private static readonly FieldCodec<Leaderboard> _repeated_leaderboards_codec;

		private readonly RepeatedField<Leaderboard> leaderboards_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<LeaderboardList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Leaderboard> Leaderboards
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LeaderboardList()
		{
			throw null;
		}

		public LeaderboardList(LeaderboardList other)
		{
			throw null;
		}

		public LeaderboardList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(LeaderboardList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(LeaderboardList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static LeaderboardList()
		{
			throw null;
		}
	}
	public sealed class LeaderboardRecord : IMessage<LeaderboardRecord>, IMessage, IEquatable<LeaderboardRecord>, IDeepCloneable<LeaderboardRecord>, IBufferMessage
	{
		private static readonly MessageParser<LeaderboardRecord> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LeaderboardIdFieldNumber = 1;

		private string leaderboardId_;

		public const int OwnerIdFieldNumber = 2;

		private string ownerId_;

		public const int UsernameFieldNumber = 3;

		private static readonly FieldCodec<string> _single_username_codec;

		private string username_;

		public const int ScoreFieldNumber = 4;

		private long score_;

		public const int SubscoreFieldNumber = 5;

		private long subscore_;

		public const int NumScoreFieldNumber = 6;

		private int numScore_;

		public const int MetadataFieldNumber = 7;

		private string metadata_;

		public const int CreateTimeFieldNumber = 8;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 9;

		private Timestamp updateTime_;

		public const int ExpiryTimeFieldNumber = 10;

		private Timestamp expiryTime_;

		public const int RankFieldNumber = 11;

		private long rank_;

		public const int MaxNumScoreFieldNumber = 12;

		private uint maxNumScore_;

		public static MessageParser<LeaderboardRecord> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string LeaderboardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string OwnerId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long Score
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long Subscore
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int NumScore
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp ExpiryTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long Rank
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint MaxNumScore
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LeaderboardRecord()
		{
			throw null;
		}

		public LeaderboardRecord(LeaderboardRecord other)
		{
			throw null;
		}

		public LeaderboardRecord Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(LeaderboardRecord other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(LeaderboardRecord other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static LeaderboardRecord()
		{
			throw null;
		}
	}
	public sealed class LeaderboardRecordList : IMessage<LeaderboardRecordList>, IMessage, IEquatable<LeaderboardRecordList>, IDeepCloneable<LeaderboardRecordList>, IBufferMessage
	{
		private static readonly MessageParser<LeaderboardRecordList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int RecordsFieldNumber = 1;

		private static readonly FieldCodec<LeaderboardRecord> _repeated_records_codec;

		private readonly RepeatedField<LeaderboardRecord> records_;

		public const int OwnerRecordsFieldNumber = 2;

		private static readonly FieldCodec<LeaderboardRecord> _repeated_ownerRecords_codec;

		private readonly RepeatedField<LeaderboardRecord> ownerRecords_;

		public const int NextCursorFieldNumber = 3;

		private string nextCursor_;

		public const int PrevCursorFieldNumber = 4;

		private string prevCursor_;

		public const int RankCountFieldNumber = 5;

		private long rankCount_;

		public static MessageParser<LeaderboardRecordList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<LeaderboardRecord> Records
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<LeaderboardRecord> OwnerRecords
		{
			get
			{
				throw null;
			}
		}

		public string NextCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PrevCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long RankCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LeaderboardRecordList()
		{
			throw null;
		}

		public LeaderboardRecordList(LeaderboardRecordList other)
		{
			throw null;
		}

		public LeaderboardRecordList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(LeaderboardRecordList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(LeaderboardRecordList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static LeaderboardRecordList()
		{
			throw null;
		}
	}
	public sealed class LeaveGroupRequest : IMessage<LeaveGroupRequest>, IMessage, IEquatable<LeaveGroupRequest>, IDeepCloneable<LeaveGroupRequest>, IBufferMessage
	{
		private static readonly MessageParser<LeaveGroupRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public static MessageParser<LeaveGroupRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LeaveGroupRequest()
		{
			throw null;
		}

		public LeaveGroupRequest(LeaveGroupRequest other)
		{
			throw null;
		}

		public LeaveGroupRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(LeaveGroupRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(LeaveGroupRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static LeaveGroupRequest()
		{
			throw null;
		}
	}
	public sealed class LinkFacebookRequest : IMessage<LinkFacebookRequest>, IMessage, IEquatable<LinkFacebookRequest>, IDeepCloneable<LinkFacebookRequest>, IBufferMessage
	{
		private static readonly MessageParser<LinkFacebookRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountFacebook account_;

		public const int SyncFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_sync_codec;

		private bool? sync_;

		public static MessageParser<LinkFacebookRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountFacebook Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Sync
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LinkFacebookRequest()
		{
			throw null;
		}

		public LinkFacebookRequest(LinkFacebookRequest other)
		{
			throw null;
		}

		public LinkFacebookRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(LinkFacebookRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(LinkFacebookRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static LinkFacebookRequest()
		{
			throw null;
		}
	}
	public sealed class LinkSteamRequest : IMessage<LinkSteamRequest>, IMessage, IEquatable<LinkSteamRequest>, IDeepCloneable<LinkSteamRequest>, IBufferMessage
	{
		private static readonly MessageParser<LinkSteamRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AccountFieldNumber = 1;

		private AccountSteam account_;

		public const int SyncFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_sync_codec;

		private bool? sync_;

		public static MessageParser<LinkSteamRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public AccountSteam Account
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Sync
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LinkSteamRequest()
		{
			throw null;
		}

		public LinkSteamRequest(LinkSteamRequest other)
		{
			throw null;
		}

		public LinkSteamRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(LinkSteamRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(LinkSteamRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static LinkSteamRequest()
		{
			throw null;
		}
	}
	public sealed class ListChannelMessagesRequest : IMessage<ListChannelMessagesRequest>, IMessage, IEquatable<ListChannelMessagesRequest>, IDeepCloneable<ListChannelMessagesRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListChannelMessagesRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ChannelIdFieldNumber = 1;

		private string channelId_;

		public const int LimitFieldNumber = 2;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int ForwardFieldNumber = 3;

		private static readonly FieldCodec<bool?> _single_forward_codec;

		private bool? forward_;

		public const int CursorFieldNumber = 4;

		private string cursor_;

		public static MessageParser<ListChannelMessagesRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string ChannelId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Forward
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListChannelMessagesRequest()
		{
			throw null;
		}

		public ListChannelMessagesRequest(ListChannelMessagesRequest other)
		{
			throw null;
		}

		public ListChannelMessagesRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListChannelMessagesRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListChannelMessagesRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListChannelMessagesRequest()
		{
			throw null;
		}
	}
	public sealed class ListFriendsRequest : IMessage<ListFriendsRequest>, IMessage, IEquatable<ListFriendsRequest>, IDeepCloneable<ListFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LimitFieldNumber = 1;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int StateFieldNumber = 2;

		private static readonly FieldCodec<int?> _single_state_codec;

		private int? state_;

		public const int CursorFieldNumber = 3;

		private string cursor_;

		public static MessageParser<ListFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? State
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListFriendsRequest()
		{
			throw null;
		}

		public ListFriendsRequest(ListFriendsRequest other)
		{
			throw null;
		}

		public ListFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class ListFriendsOfFriendsRequest : IMessage<ListFriendsOfFriendsRequest>, IMessage, IEquatable<ListFriendsOfFriendsRequest>, IDeepCloneable<ListFriendsOfFriendsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListFriendsOfFriendsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LimitFieldNumber = 1;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<ListFriendsOfFriendsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListFriendsOfFriendsRequest()
		{
			throw null;
		}

		public ListFriendsOfFriendsRequest(ListFriendsOfFriendsRequest other)
		{
			throw null;
		}

		public ListFriendsOfFriendsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListFriendsOfFriendsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListFriendsOfFriendsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListFriendsOfFriendsRequest()
		{
			throw null;
		}
	}
	public sealed class ListGroupsRequest : IMessage<ListGroupsRequest>, IMessage, IEquatable<ListGroupsRequest>, IDeepCloneable<ListGroupsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListGroupsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public const int LimitFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int LangTagFieldNumber = 4;

		private string langTag_;

		public const int MembersFieldNumber = 5;

		private static readonly FieldCodec<int?> _single_members_codec;

		private int? members_;

		public const int OpenFieldNumber = 6;

		private static readonly FieldCodec<bool?> _single_open_codec;

		private bool? open_;

		public static MessageParser<ListGroupsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Members
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Open
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListGroupsRequest()
		{
			throw null;
		}

		public ListGroupsRequest(ListGroupsRequest other)
		{
			throw null;
		}

		public ListGroupsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListGroupsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListGroupsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListGroupsRequest()
		{
			throw null;
		}
	}
	public sealed class ListGroupUsersRequest : IMessage<ListGroupUsersRequest>, IMessage, IEquatable<ListGroupUsersRequest>, IDeepCloneable<ListGroupUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListGroupUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int LimitFieldNumber = 2;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int StateFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_state_codec;

		private int? state_;

		public const int CursorFieldNumber = 4;

		private string cursor_;

		public static MessageParser<ListGroupUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? State
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListGroupUsersRequest()
		{
			throw null;
		}

		public ListGroupUsersRequest(ListGroupUsersRequest other)
		{
			throw null;
		}

		public ListGroupUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListGroupUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListGroupUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListGroupUsersRequest()
		{
			throw null;
		}
	}
	public sealed class ListLeaderboardRecordsAroundOwnerRequest : IMessage<ListLeaderboardRecordsAroundOwnerRequest>, IMessage, IEquatable<ListLeaderboardRecordsAroundOwnerRequest>, IDeepCloneable<ListLeaderboardRecordsAroundOwnerRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListLeaderboardRecordsAroundOwnerRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LeaderboardIdFieldNumber = 1;

		private string leaderboardId_;

		public const int LimitFieldNumber = 2;

		private static readonly FieldCodec<uint?> _single_limit_codec;

		private uint? limit_;

		public const int OwnerIdFieldNumber = 3;

		private string ownerId_;

		public const int ExpiryFieldNumber = 4;

		private static readonly FieldCodec<long?> _single_expiry_codec;

		private long? expiry_;

		public const int CursorFieldNumber = 5;

		private string cursor_;

		public static MessageParser<ListLeaderboardRecordsAroundOwnerRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string LeaderboardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string OwnerId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long? Expiry
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListLeaderboardRecordsAroundOwnerRequest()
		{
			throw null;
		}

		public ListLeaderboardRecordsAroundOwnerRequest(ListLeaderboardRecordsAroundOwnerRequest other)
		{
			throw null;
		}

		public ListLeaderboardRecordsAroundOwnerRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListLeaderboardRecordsAroundOwnerRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListLeaderboardRecordsAroundOwnerRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListLeaderboardRecordsAroundOwnerRequest()
		{
			throw null;
		}
	}
	public sealed class ListLeaderboardRecordsRequest : IMessage<ListLeaderboardRecordsRequest>, IMessage, IEquatable<ListLeaderboardRecordsRequest>, IDeepCloneable<ListLeaderboardRecordsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListLeaderboardRecordsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LeaderboardIdFieldNumber = 1;

		private string leaderboardId_;

		public const int OwnerIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_ownerIds_codec;

		private readonly RepeatedField<string> ownerIds_;

		public const int LimitFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CursorFieldNumber = 4;

		private string cursor_;

		public const int ExpiryFieldNumber = 5;

		private static readonly FieldCodec<long?> _single_expiry_codec;

		private long? expiry_;

		public static MessageParser<ListLeaderboardRecordsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string LeaderboardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> OwnerIds
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long? Expiry
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListLeaderboardRecordsRequest()
		{
			throw null;
		}

		public ListLeaderboardRecordsRequest(ListLeaderboardRecordsRequest other)
		{
			throw null;
		}

		public ListLeaderboardRecordsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListLeaderboardRecordsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListLeaderboardRecordsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListLeaderboardRecordsRequest()
		{
			throw null;
		}
	}
	public sealed class ListMatchesRequest : IMessage<ListMatchesRequest>, IMessage, IEquatable<ListMatchesRequest>, IDeepCloneable<ListMatchesRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListMatchesRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LimitFieldNumber = 1;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int AuthoritativeFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_authoritative_codec;

		private bool? authoritative_;

		public const int LabelFieldNumber = 3;

		private static readonly FieldCodec<string> _single_label_codec;

		private string label_;

		public const int MinSizeFieldNumber = 4;

		private static readonly FieldCodec<int?> _single_minSize_codec;

		private int? minSize_;

		public const int MaxSizeFieldNumber = 5;

		private static readonly FieldCodec<int?> _single_maxSize_codec;

		private int? maxSize_;

		public const int QueryFieldNumber = 6;

		private static readonly FieldCodec<string> _single_query_codec;

		private string query_;

		public static MessageParser<ListMatchesRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Authoritative
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Label
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? MinSize
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? MaxSize
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Query
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListMatchesRequest()
		{
			throw null;
		}

		public ListMatchesRequest(ListMatchesRequest other)
		{
			throw null;
		}

		public ListMatchesRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListMatchesRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListMatchesRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListMatchesRequest()
		{
			throw null;
		}
	}
	public sealed class ListNotificationsRequest : IMessage<ListNotificationsRequest>, IMessage, IEquatable<ListNotificationsRequest>, IDeepCloneable<ListNotificationsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListNotificationsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LimitFieldNumber = 1;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CacheableCursorFieldNumber = 2;

		private string cacheableCursor_;

		public static MessageParser<ListNotificationsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string CacheableCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListNotificationsRequest()
		{
			throw null;
		}

		public ListNotificationsRequest(ListNotificationsRequest other)
		{
			throw null;
		}

		public ListNotificationsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListNotificationsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListNotificationsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListNotificationsRequest()
		{
			throw null;
		}
	}
	public sealed class ListStorageObjectsRequest : IMessage<ListStorageObjectsRequest>, IMessage, IEquatable<ListStorageObjectsRequest>, IDeepCloneable<ListStorageObjectsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListStorageObjectsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserIdFieldNumber = 1;

		private string userId_;

		public const int CollectionFieldNumber = 2;

		private string collection_;

		public const int LimitFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CursorFieldNumber = 4;

		private string cursor_;

		public static MessageParser<ListStorageObjectsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Collection
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListStorageObjectsRequest()
		{
			throw null;
		}

		public ListStorageObjectsRequest(ListStorageObjectsRequest other)
		{
			throw null;
		}

		public ListStorageObjectsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListStorageObjectsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListStorageObjectsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListStorageObjectsRequest()
		{
			throw null;
		}
	}
	public sealed class ListSubscriptionsRequest : IMessage<ListSubscriptionsRequest>, IMessage, IEquatable<ListSubscriptionsRequest>, IDeepCloneable<ListSubscriptionsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListSubscriptionsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LimitFieldNumber = 1;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<ListSubscriptionsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListSubscriptionsRequest()
		{
			throw null;
		}

		public ListSubscriptionsRequest(ListSubscriptionsRequest other)
		{
			throw null;
		}

		public ListSubscriptionsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListSubscriptionsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListSubscriptionsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListSubscriptionsRequest()
		{
			throw null;
		}
	}
	public sealed class ListTournamentRecordsAroundOwnerRequest : IMessage<ListTournamentRecordsAroundOwnerRequest>, IMessage, IEquatable<ListTournamentRecordsAroundOwnerRequest>, IDeepCloneable<ListTournamentRecordsAroundOwnerRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListTournamentRecordsAroundOwnerRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TournamentIdFieldNumber = 1;

		private string tournamentId_;

		public const int LimitFieldNumber = 2;

		private static readonly FieldCodec<uint?> _single_limit_codec;

		private uint? limit_;

		public const int OwnerIdFieldNumber = 3;

		private string ownerId_;

		public const int ExpiryFieldNumber = 4;

		private static readonly FieldCodec<long?> _single_expiry_codec;

		private long? expiry_;

		public const int CursorFieldNumber = 5;

		private string cursor_;

		public static MessageParser<ListTournamentRecordsAroundOwnerRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string TournamentId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string OwnerId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long? Expiry
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListTournamentRecordsAroundOwnerRequest()
		{
			throw null;
		}

		public ListTournamentRecordsAroundOwnerRequest(ListTournamentRecordsAroundOwnerRequest other)
		{
			throw null;
		}

		public ListTournamentRecordsAroundOwnerRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListTournamentRecordsAroundOwnerRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListTournamentRecordsAroundOwnerRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListTournamentRecordsAroundOwnerRequest()
		{
			throw null;
		}
	}
	public sealed class ListTournamentRecordsRequest : IMessage<ListTournamentRecordsRequest>, IMessage, IEquatable<ListTournamentRecordsRequest>, IDeepCloneable<ListTournamentRecordsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListTournamentRecordsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TournamentIdFieldNumber = 1;

		private string tournamentId_;

		public const int OwnerIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_ownerIds_codec;

		private readonly RepeatedField<string> ownerIds_;

		public const int LimitFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CursorFieldNumber = 4;

		private string cursor_;

		public const int ExpiryFieldNumber = 5;

		private static readonly FieldCodec<long?> _single_expiry_codec;

		private long? expiry_;

		public static MessageParser<ListTournamentRecordsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string TournamentId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> OwnerIds
		{
			get
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long? Expiry
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListTournamentRecordsRequest()
		{
			throw null;
		}

		public ListTournamentRecordsRequest(ListTournamentRecordsRequest other)
		{
			throw null;
		}

		public ListTournamentRecordsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListTournamentRecordsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListTournamentRecordsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListTournamentRecordsRequest()
		{
			throw null;
		}
	}
	public sealed class ListTournamentsRequest : IMessage<ListTournamentsRequest>, IMessage, IEquatable<ListTournamentsRequest>, IDeepCloneable<ListTournamentsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListTournamentsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CategoryStartFieldNumber = 1;

		private static readonly FieldCodec<uint?> _single_categoryStart_codec;

		private uint? categoryStart_;

		public const int CategoryEndFieldNumber = 2;

		private static readonly FieldCodec<uint?> _single_categoryEnd_codec;

		private uint? categoryEnd_;

		public const int StartTimeFieldNumber = 3;

		private static readonly FieldCodec<uint?> _single_startTime_codec;

		private uint? startTime_;

		public const int EndTimeFieldNumber = 4;

		private static readonly FieldCodec<uint?> _single_endTime_codec;

		private uint? endTime_;

		public const int LimitFieldNumber = 6;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int CursorFieldNumber = 8;

		private string cursor_;

		public static MessageParser<ListTournamentsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public uint? CategoryStart
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint? CategoryEnd
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint? StartTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint? EndTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListTournamentsRequest()
		{
			throw null;
		}

		public ListTournamentsRequest(ListTournamentsRequest other)
		{
			throw null;
		}

		public ListTournamentsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListTournamentsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListTournamentsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListTournamentsRequest()
		{
			throw null;
		}
	}
	public sealed class ListUserGroupsRequest : IMessage<ListUserGroupsRequest>, IMessage, IEquatable<ListUserGroupsRequest>, IDeepCloneable<ListUserGroupsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ListUserGroupsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserIdFieldNumber = 1;

		private string userId_;

		public const int LimitFieldNumber = 2;

		private static readonly FieldCodec<int?> _single_limit_codec;

		private int? limit_;

		public const int StateFieldNumber = 3;

		private static readonly FieldCodec<int?> _single_state_codec;

		private int? state_;

		public const int CursorFieldNumber = 4;

		private string cursor_;

		public static MessageParser<ListUserGroupsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? Limit
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? State
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ListUserGroupsRequest()
		{
			throw null;
		}

		public ListUserGroupsRequest(ListUserGroupsRequest other)
		{
			throw null;
		}

		public ListUserGroupsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ListUserGroupsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ListUserGroupsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ListUserGroupsRequest()
		{
			throw null;
		}
	}
	public sealed class Match : IMessage<Match>, IMessage, IEquatable<Match>, IDeepCloneable<Match>, IBufferMessage
	{
		private static readonly MessageParser<Match> _parser;

		private UnknownFieldSet _unknownFields;

		public const int MatchIdFieldNumber = 1;

		private string matchId_;

		public const int AuthoritativeFieldNumber = 2;

		private bool authoritative_;

		public const int LabelFieldNumber = 3;

		private static readonly FieldCodec<string> _single_label_codec;

		private string label_;

		public const int SizeFieldNumber = 4;

		private int size_;

		public const int TickRateFieldNumber = 5;

		private int tickRate_;

		public const int HandlerNameFieldNumber = 6;

		private string handlerName_;

		public static MessageParser<Match> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string MatchId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Authoritative
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Label
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Size
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int TickRate
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string HandlerName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Match()
		{
			throw null;
		}

		public Match(Match other)
		{
			throw null;
		}

		public Match Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Match other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Match other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Match()
		{
			throw null;
		}
	}
	public sealed class MatchList : IMessage<MatchList>, IMessage, IEquatable<MatchList>, IDeepCloneable<MatchList>, IBufferMessage
	{
		private static readonly MessageParser<MatchList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int MatchesFieldNumber = 1;

		private static readonly FieldCodec<Match> _repeated_matches_codec;

		private readonly RepeatedField<Match> matches_;

		public static MessageParser<MatchList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Match> Matches
		{
			get
			{
				throw null;
			}
		}

		public MatchList()
		{
			throw null;
		}

		public MatchList(MatchList other)
		{
			throw null;
		}

		public MatchList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(MatchList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(MatchList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static MatchList()
		{
			throw null;
		}
	}
	public sealed class MatchmakerCompletionStats : IMessage<MatchmakerCompletionStats>, IMessage, IEquatable<MatchmakerCompletionStats>, IDeepCloneable<MatchmakerCompletionStats>, IBufferMessage
	{
		private static readonly MessageParser<MatchmakerCompletionStats> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CreateTimeFieldNumber = 1;

		private Timestamp createTime_;

		public const int CompleteTimeFieldNumber = 2;

		private Timestamp completeTime_;

		public static MessageParser<MatchmakerCompletionStats> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CompleteTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public MatchmakerCompletionStats()
		{
			throw null;
		}

		public MatchmakerCompletionStats(MatchmakerCompletionStats other)
		{
			throw null;
		}

		public MatchmakerCompletionStats Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(MatchmakerCompletionStats other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(MatchmakerCompletionStats other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static MatchmakerCompletionStats()
		{
			throw null;
		}
	}
	public sealed class MatchmakerStats : IMessage<MatchmakerStats>, IMessage, IEquatable<MatchmakerStats>, IDeepCloneable<MatchmakerStats>, IBufferMessage
	{
		private static readonly MessageParser<MatchmakerStats> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TicketCountFieldNumber = 1;

		private int ticketCount_;

		public const int OldestTicketCreateTimeFieldNumber = 2;

		private Timestamp oldestTicketCreateTime_;

		public const int CompletionsFieldNumber = 3;

		private static readonly FieldCodec<MatchmakerCompletionStats> _repeated_completions_codec;

		private readonly RepeatedField<MatchmakerCompletionStats> completions_;

		public static MessageParser<MatchmakerStats> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public int TicketCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp OldestTicketCreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<MatchmakerCompletionStats> Completions
		{
			get
			{
				throw null;
			}
		}

		public MatchmakerStats()
		{
			throw null;
		}

		public MatchmakerStats(MatchmakerStats other)
		{
			throw null;
		}

		public MatchmakerStats Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(MatchmakerStats other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(MatchmakerStats other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static MatchmakerStats()
		{
			throw null;
		}
	}
	public sealed class Notification : IMessage<Notification>, IMessage, IEquatable<Notification>, IDeepCloneable<Notification>, IBufferMessage, IApiNotification
	{
		private static readonly MessageParser<Notification> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int SubjectFieldNumber = 2;

		private string subject_;

		public const int ContentFieldNumber = 3;

		private string content_;

		public const int CodeFieldNumber = 4;

		private int code_;

		public const int SenderIdFieldNumber = 5;

		private string senderId_;

		public const int CreateTimeFieldNumber = 6;

		private Timestamp createTime_;

		public const int PersistentFieldNumber = 7;

		private bool persistent_;

		public static MessageParser<Notification> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Subject
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Content
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Code
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string SenderId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Persistent
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IApiNotification.CreateTime
		{
			get
			{
				throw null;
			}
		}

		public Notification()
		{
			throw null;
		}

		public Notification(Notification other)
		{
			throw null;
		}

		public Notification Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Notification other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Notification other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Notification()
		{
			throw null;
		}
	}
	public sealed class NotificationList : IMessage<NotificationList>, IMessage, IEquatable<NotificationList>, IDeepCloneable<NotificationList>, IBufferMessage, IApiNotificationList
	{
		private static readonly MessageParser<NotificationList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int NotificationsFieldNumber = 1;

		private static readonly FieldCodec<Notification> _repeated_notifications_codec;

		private readonly RepeatedField<Notification> notifications_;

		public const int CacheableCursorFieldNumber = 2;

		private string cacheableCursor_;

		public static MessageParser<NotificationList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Notification> Notifications
		{
			get
			{
				throw null;
			}
		}

		public string CacheableCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IEnumerable<IApiNotification> IApiNotificationList.Notifications
		{
			get
			{
				throw null;
			}
		}

		public NotificationList()
		{
			throw null;
		}

		public NotificationList(NotificationList other)
		{
			throw null;
		}

		public NotificationList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(NotificationList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(NotificationList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static NotificationList()
		{
			throw null;
		}
	}
	public sealed class PromoteGroupUsersRequest : IMessage<PromoteGroupUsersRequest>, IMessage, IEquatable<PromoteGroupUsersRequest>, IDeepCloneable<PromoteGroupUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<PromoteGroupUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int UserIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_userIds_codec;

		private readonly RepeatedField<string> userIds_;

		public static MessageParser<PromoteGroupUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> UserIds
		{
			get
			{
				throw null;
			}
		}

		public PromoteGroupUsersRequest()
		{
			throw null;
		}

		public PromoteGroupUsersRequest(PromoteGroupUsersRequest other)
		{
			throw null;
		}

		public PromoteGroupUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(PromoteGroupUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(PromoteGroupUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static PromoteGroupUsersRequest()
		{
			throw null;
		}
	}
	public sealed class DemoteGroupUsersRequest : IMessage<DemoteGroupUsersRequest>, IMessage, IEquatable<DemoteGroupUsersRequest>, IDeepCloneable<DemoteGroupUsersRequest>, IBufferMessage
	{
		private static readonly MessageParser<DemoteGroupUsersRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int UserIdsFieldNumber = 2;

		private static readonly FieldCodec<string> _repeated_userIds_codec;

		private readonly RepeatedField<string> userIds_;

		public static MessageParser<DemoteGroupUsersRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RepeatedField<string> UserIds
		{
			get
			{
				throw null;
			}
		}

		public DemoteGroupUsersRequest()
		{
			throw null;
		}

		public DemoteGroupUsersRequest(DemoteGroupUsersRequest other)
		{
			throw null;
		}

		public DemoteGroupUsersRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(DemoteGroupUsersRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(DemoteGroupUsersRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static DemoteGroupUsersRequest()
		{
			throw null;
		}
	}
	public sealed class ReadStorageObjectId : IMessage<ReadStorageObjectId>, IMessage, IEquatable<ReadStorageObjectId>, IDeepCloneable<ReadStorageObjectId>, IBufferMessage
	{
		private static readonly MessageParser<ReadStorageObjectId> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CollectionFieldNumber = 1;

		private string collection_;

		public const int KeyFieldNumber = 2;

		private string key_;

		public const int UserIdFieldNumber = 3;

		private string userId_;

		public static MessageParser<ReadStorageObjectId> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Collection
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Key
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ReadStorageObjectId()
		{
			throw null;
		}

		public ReadStorageObjectId(ReadStorageObjectId other)
		{
			throw null;
		}

		public ReadStorageObjectId Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ReadStorageObjectId other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ReadStorageObjectId other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ReadStorageObjectId()
		{
			throw null;
		}
	}
	public sealed class ReadStorageObjectsRequest : IMessage<ReadStorageObjectsRequest>, IMessage, IEquatable<ReadStorageObjectsRequest>, IDeepCloneable<ReadStorageObjectsRequest>, IBufferMessage
	{
		private static readonly MessageParser<ReadStorageObjectsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ObjectIdsFieldNumber = 1;

		private static readonly FieldCodec<ReadStorageObjectId> _repeated_objectIds_codec;

		private readonly RepeatedField<ReadStorageObjectId> objectIds_;

		public static MessageParser<ReadStorageObjectsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<ReadStorageObjectId> ObjectIds
		{
			get
			{
				throw null;
			}
		}

		public ReadStorageObjectsRequest()
		{
			throw null;
		}

		public ReadStorageObjectsRequest(ReadStorageObjectsRequest other)
		{
			throw null;
		}

		public ReadStorageObjectsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ReadStorageObjectsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ReadStorageObjectsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ReadStorageObjectsRequest()
		{
			throw null;
		}
	}
	public sealed class Rpc : IMessage<Rpc>, IMessage, IEquatable<Rpc>, IDeepCloneable<Rpc>, IBufferMessage, IApiRpc
	{
		private static readonly MessageParser<Rpc> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int PayloadFieldNumber = 2;

		private string payload_;

		public const int HttpKeyFieldNumber = 3;

		private string httpKey_;

		public static MessageParser<Rpc> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Payload
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string HttpKey
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Rpc()
		{
			throw null;
		}

		public Rpc(Rpc other)
		{
			throw null;
		}

		public Rpc Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Rpc other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Rpc other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Rpc()
		{
			throw null;
		}
	}
	public sealed class Session : IMessage<Session>, IMessage, IEquatable<Session>, IDeepCloneable<Session>, IBufferMessage
	{
		private static readonly MessageParser<Session> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CreatedFieldNumber = 1;

		private bool created_;

		public const int TokenFieldNumber = 2;

		private string token_;

		public const int RefreshTokenFieldNumber = 3;

		private string refreshToken_;

		public static MessageParser<Session> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public bool Created
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string RefreshToken
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Session()
		{
			throw null;
		}

		public Session(Session other)
		{
			throw null;
		}

		public Session Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Session other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Session other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Session()
		{
			throw null;
		}
	}
	public sealed class StorageObject : IMessage<StorageObject>, IMessage, IEquatable<StorageObject>, IDeepCloneable<StorageObject>, IBufferMessage, IApiStorageObject
	{
		private static readonly MessageParser<StorageObject> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CollectionFieldNumber = 1;

		private string collection_;

		public const int KeyFieldNumber = 2;

		private string key_;

		public const int UserIdFieldNumber = 3;

		private string userId_;

		public const int ValueFieldNumber = 4;

		private string value_;

		public const int VersionFieldNumber = 5;

		private string version_;

		public const int PermissionReadFieldNumber = 6;

		private int permissionRead_;

		public const int PermissionWriteFieldNumber = 7;

		private int permissionWrite_;

		public const int CreateTimeFieldNumber = 8;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 9;

		private Timestamp updateTime_;

		public static MessageParser<StorageObject> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Collection
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Key
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Value
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PermissionRead
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int PermissionWrite
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IApiStorageObject.CreateTime
		{
			get
			{
				throw null;
			}
		}

		string IApiStorageObject.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		public StorageObject()
		{
			throw null;
		}

		public StorageObject(StorageObject other)
		{
			throw null;
		}

		public StorageObject Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(StorageObject other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(StorageObject other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static StorageObject()
		{
			throw null;
		}
	}
	public sealed class StorageObjectAck : IMessage<StorageObjectAck>, IMessage, IEquatable<StorageObjectAck>, IDeepCloneable<StorageObjectAck>, IBufferMessage, IApiStorageObjectAck
	{
		private static readonly MessageParser<StorageObjectAck> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CollectionFieldNumber = 1;

		private string collection_;

		public const int KeyFieldNumber = 2;

		private string key_;

		public const int VersionFieldNumber = 3;

		private string version_;

		public const int UserIdFieldNumber = 4;

		private string userId_;

		public const int CreateTimeFieldNumber = 5;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 6;

		private Timestamp updateTime_;

		public static MessageParser<StorageObjectAck> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Collection
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Key
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IApiStorageObjectAck.CreateTime
		{
			get
			{
				throw null;
			}
		}

		string IApiStorageObjectAck.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		public StorageObjectAck()
		{
			throw null;
		}

		public StorageObjectAck(StorageObjectAck other)
		{
			throw null;
		}

		public StorageObjectAck Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(StorageObjectAck other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(StorageObjectAck other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static StorageObjectAck()
		{
			throw null;
		}
	}
	public sealed class StorageObjectAcks : IMessage<StorageObjectAcks>, IMessage, IEquatable<StorageObjectAcks>, IDeepCloneable<StorageObjectAcks>, IBufferMessage, IApiStorageObjectAcks
	{
		private static readonly MessageParser<StorageObjectAcks> _parser;

		private UnknownFieldSet _unknownFields;

		public const int AcksFieldNumber = 1;

		private static readonly FieldCodec<StorageObjectAck> _repeated_acks_codec;

		private readonly RepeatedField<StorageObjectAck> acks_;

		public static MessageParser<StorageObjectAcks> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<StorageObjectAck> Acks
		{
			get
			{
				throw null;
			}
		}

		IEnumerable<IApiStorageObjectAck> IApiStorageObjectAcks.Acks
		{
			get
			{
				throw null;
			}
		}

		public StorageObjectAcks()
		{
			throw null;
		}

		public StorageObjectAcks(StorageObjectAcks other)
		{
			throw null;
		}

		public StorageObjectAcks Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(StorageObjectAcks other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(StorageObjectAcks other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static StorageObjectAcks()
		{
			throw null;
		}
	}
	public sealed class StorageObjects : IMessage<StorageObjects>, IMessage, IEquatable<StorageObjects>, IDeepCloneable<StorageObjects>, IBufferMessage, IApiStorageObjects
	{
		private static readonly MessageParser<StorageObjects> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ObjectsFieldNumber = 1;

		private static readonly FieldCodec<StorageObject> _repeated_objects_codec;

		private readonly RepeatedField<StorageObject> objects_;

		public static MessageParser<StorageObjects> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<StorageObject> Objects
		{
			get
			{
				throw null;
			}
		}

		IEnumerable<IApiStorageObject> IApiStorageObjects.Objects
		{
			get
			{
				throw null;
			}
		}

		public StorageObjects()
		{
			throw null;
		}

		public StorageObjects(StorageObjects other)
		{
			throw null;
		}

		public StorageObjects Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(StorageObjects other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(StorageObjects other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static StorageObjects()
		{
			throw null;
		}
	}
	public sealed class StorageObjectList : IMessage<StorageObjectList>, IMessage, IEquatable<StorageObjectList>, IDeepCloneable<StorageObjectList>, IBufferMessage
	{
		private static readonly MessageParser<StorageObjectList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ObjectsFieldNumber = 1;

		private static readonly FieldCodec<StorageObject> _repeated_objects_codec;

		private readonly RepeatedField<StorageObject> objects_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<StorageObjectList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<StorageObject> Objects
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public StorageObjectList()
		{
			throw null;
		}

		public StorageObjectList(StorageObjectList other)
		{
			throw null;
		}

		public StorageObjectList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(StorageObjectList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(StorageObjectList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static StorageObjectList()
		{
			throw null;
		}
	}
	public sealed class Tournament : IMessage<Tournament>, IMessage, IEquatable<Tournament>, IDeepCloneable<Tournament>, IBufferMessage
	{
		private static readonly MessageParser<Tournament> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int TitleFieldNumber = 2;

		private string title_;

		public const int DescriptionFieldNumber = 3;

		private string description_;

		public const int CategoryFieldNumber = 4;

		private uint category_;

		public const int SortOrderFieldNumber = 5;

		private uint sortOrder_;

		public const int SizeFieldNumber = 6;

		private uint size_;

		public const int MaxSizeFieldNumber = 7;

		private uint maxSize_;

		public const int MaxNumScoreFieldNumber = 8;

		private uint maxNumScore_;

		public const int CanEnterFieldNumber = 9;

		private bool canEnter_;

		public const int EndActiveFieldNumber = 10;

		private uint endActive_;

		public const int NextResetFieldNumber = 11;

		private uint nextReset_;

		public const int MetadataFieldNumber = 12;

		private string metadata_;

		public const int CreateTimeFieldNumber = 13;

		private Timestamp createTime_;

		public const int StartTimeFieldNumber = 14;

		private Timestamp startTime_;

		public const int EndTimeFieldNumber = 15;

		private Timestamp endTime_;

		public const int DurationFieldNumber = 16;

		private uint duration_;

		public const int StartActiveFieldNumber = 17;

		private uint startActive_;

		public const int PrevResetFieldNumber = 18;

		private uint prevReset_;

		public const int OperatorFieldNumber = 19;

		private Operator operator_;

		public const int AuthoritativeFieldNumber = 20;

		private bool authoritative_;

		public static MessageParser<Tournament> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Title
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Description
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint Category
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint SortOrder
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint Size
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint MaxSize
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint MaxNumScore
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool CanEnter
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint EndActive
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint NextReset
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp StartTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp EndTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint Duration
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint StartActive
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public uint PrevReset
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Operator Operator
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Authoritative
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Tournament()
		{
			throw null;
		}

		public Tournament(Tournament other)
		{
			throw null;
		}

		public Tournament Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Tournament other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Tournament other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Tournament()
		{
			throw null;
		}
	}
	public sealed class TournamentList : IMessage<TournamentList>, IMessage, IEquatable<TournamentList>, IDeepCloneable<TournamentList>, IBufferMessage
	{
		private static readonly MessageParser<TournamentList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TournamentsFieldNumber = 1;

		private static readonly FieldCodec<Tournament> _repeated_tournaments_codec;

		private readonly RepeatedField<Tournament> tournaments_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<TournamentList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Tournament> Tournaments
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public TournamentList()
		{
			throw null;
		}

		public TournamentList(TournamentList other)
		{
			throw null;
		}

		public TournamentList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(TournamentList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(TournamentList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static TournamentList()
		{
			throw null;
		}
	}
	public sealed class TournamentRecordList : IMessage<TournamentRecordList>, IMessage, IEquatable<TournamentRecordList>, IDeepCloneable<TournamentRecordList>, IBufferMessage
	{
		private static readonly MessageParser<TournamentRecordList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int RecordsFieldNumber = 1;

		private static readonly FieldCodec<LeaderboardRecord> _repeated_records_codec;

		private readonly RepeatedField<LeaderboardRecord> records_;

		public const int OwnerRecordsFieldNumber = 2;

		private static readonly FieldCodec<LeaderboardRecord> _repeated_ownerRecords_codec;

		private readonly RepeatedField<LeaderboardRecord> ownerRecords_;

		public const int NextCursorFieldNumber = 3;

		private string nextCursor_;

		public const int PrevCursorFieldNumber = 4;

		private string prevCursor_;

		public const int RankCountFieldNumber = 5;

		private long rankCount_;

		public static MessageParser<TournamentRecordList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<LeaderboardRecord> Records
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<LeaderboardRecord> OwnerRecords
		{
			get
			{
				throw null;
			}
		}

		public string NextCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PrevCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long RankCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public TournamentRecordList()
		{
			throw null;
		}

		public TournamentRecordList(TournamentRecordList other)
		{
			throw null;
		}

		public TournamentRecordList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(TournamentRecordList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(TournamentRecordList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static TournamentRecordList()
		{
			throw null;
		}
	}
	public sealed class UpdateAccountRequest : IMessage<UpdateAccountRequest>, IMessage, IEquatable<UpdateAccountRequest>, IDeepCloneable<UpdateAccountRequest>, IBufferMessage
	{
		private static readonly MessageParser<UpdateAccountRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UsernameFieldNumber = 1;

		private static readonly FieldCodec<string> _single_username_codec;

		private string username_;

		public const int DisplayNameFieldNumber = 2;

		private static readonly FieldCodec<string> _single_displayName_codec;

		private string displayName_;

		public const int AvatarUrlFieldNumber = 3;

		private static readonly FieldCodec<string> _single_avatarUrl_codec;

		private string avatarUrl_;

		public const int LangTagFieldNumber = 4;

		private static readonly FieldCodec<string> _single_langTag_codec;

		private string langTag_;

		public const int LocationFieldNumber = 5;

		private static readonly FieldCodec<string> _single_location_codec;

		private string location_;

		public const int TimezoneFieldNumber = 6;

		private static readonly FieldCodec<string> _single_timezone_codec;

		private string timezone_;

		public static MessageParser<UpdateAccountRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string DisplayName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AvatarUrl
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Location
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Timezone
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public UpdateAccountRequest()
		{
			throw null;
		}

		public UpdateAccountRequest(UpdateAccountRequest other)
		{
			throw null;
		}

		public UpdateAccountRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(UpdateAccountRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(UpdateAccountRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static UpdateAccountRequest()
		{
			throw null;
		}
	}
	public sealed class UpdateGroupRequest : IMessage<UpdateGroupRequest>, IMessage, IEquatable<UpdateGroupRequest>, IDeepCloneable<UpdateGroupRequest>, IBufferMessage
	{
		private static readonly MessageParser<UpdateGroupRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private string groupId_;

		public const int NameFieldNumber = 2;

		private static readonly FieldCodec<string> _single_name_codec;

		private string name_;

		public const int DescriptionFieldNumber = 3;

		private static readonly FieldCodec<string> _single_description_codec;

		private string description_;

		public const int LangTagFieldNumber = 4;

		private static readonly FieldCodec<string> _single_langTag_codec;

		private string langTag_;

		public const int AvatarUrlFieldNumber = 5;

		private static readonly FieldCodec<string> _single_avatarUrl_codec;

		private string avatarUrl_;

		public const int OpenFieldNumber = 6;

		private static readonly FieldCodec<bool?> _single_open_codec;

		private bool? open_;

		public static MessageParser<UpdateGroupRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Description
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AvatarUrl
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Open
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public UpdateGroupRequest()
		{
			throw null;
		}

		public UpdateGroupRequest(UpdateGroupRequest other)
		{
			throw null;
		}

		public UpdateGroupRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(UpdateGroupRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(UpdateGroupRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static UpdateGroupRequest()
		{
			throw null;
		}
	}
	public sealed class User : IMessage<User>, IMessage, IEquatable<User>, IDeepCloneable<User>, IBufferMessage, IApiUser
	{
		private static readonly MessageParser<User> _parser;

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private string id_;

		public const int UsernameFieldNumber = 2;

		private string username_;

		public const int DisplayNameFieldNumber = 3;

		private string displayName_;

		public const int AvatarUrlFieldNumber = 4;

		private string avatarUrl_;

		public const int LangTagFieldNumber = 5;

		private string langTag_;

		public const int LocationFieldNumber = 6;

		private string location_;

		public const int TimezoneFieldNumber = 7;

		private string timezone_;

		public const int MetadataFieldNumber = 8;

		private string metadata_;

		public const int FacebookIdFieldNumber = 9;

		private string facebookId_;

		public const int GoogleIdFieldNumber = 10;

		private string googleId_;

		public const int GamecenterIdFieldNumber = 11;

		private string gamecenterId_;

		public const int SteamIdFieldNumber = 12;

		private string steamId_;

		public const int OnlineFieldNumber = 13;

		private bool online_;

		public const int EdgeCountFieldNumber = 14;

		private int edgeCount_;

		public const int CreateTimeFieldNumber = 15;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 16;

		private Timestamp updateTime_;

		public const int FacebookInstantGameIdFieldNumber = 17;

		private string facebookInstantGameId_;

		public const int AppleIdFieldNumber = 18;

		private string appleId_;

		public static MessageParser<User> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string DisplayName
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AvatarUrl
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Location
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Timezone
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Metadata
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string FacebookId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string GoogleId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string GamecenterId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string SteamId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Online
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int EdgeCount
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string FacebookInstantGameId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string AppleId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IApiUser.CreateTime
		{
			get
			{
				throw null;
			}
		}

		string IApiUser.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		public User()
		{
			throw null;
		}

		public User(User other)
		{
			throw null;
		}

		public User Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(User other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(User other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static User()
		{
			throw null;
		}
	}
	public sealed class UserGroupList : IMessage<UserGroupList>, IMessage, IEquatable<UserGroupList>, IDeepCloneable<UserGroupList>, IBufferMessage
	{
		public static class Types
		{
			public sealed class UserGroup : IMessage<UserGroup>, IMessage, IEquatable<UserGroup>, IDeepCloneable<UserGroup>, IBufferMessage
			{
				public static class Types
				{
					public enum State
					{
						Superadmin,
						Admin,
						Member,
						JoinRequest
					}
				}

				private static readonly MessageParser<UserGroup> _parser;

				private UnknownFieldSet _unknownFields;

				public const int GroupFieldNumber = 1;

				private Group group_;

				public const int StateFieldNumber = 2;

				private static readonly FieldCodec<int?> _single_state_codec;

				private int? state_;

				public static MessageParser<UserGroup> Parser
				{
					get
					{
						throw null;
					}
				}

				public static MessageDescriptor Descriptor
				{
					get
					{
						throw null;
					}
				}

				MessageDescriptor IMessage.Descriptor
				{
					get
					{
						throw null;
					}
				}

				public Group Group
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public int? State
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public UserGroup()
				{
					throw null;
				}

				public UserGroup(UserGroup other)
				{
					throw null;
				}

				public UserGroup Clone()
				{
					throw null;
				}

				public override bool Equals(object other)
				{
					throw null;
				}

				public bool Equals(UserGroup other)
				{
					throw null;
				}

				public override int GetHashCode()
				{
					throw null;
				}

				public override string ToString()
				{
					throw null;
				}

				public void WriteTo(CodedOutputStream output)
				{
					throw null;
				}

				void IBufferMessage.InternalWriteTo(ref WriteContext output)
				{
					throw null;
				}

				public int CalculateSize()
				{
					throw null;
				}

				public void MergeFrom(UserGroup other)
				{
					throw null;
				}

				public void MergeFrom(CodedInputStream input)
				{
					throw null;
				}

				void IBufferMessage.InternalMergeFrom(ref ParseContext input)
				{
					throw null;
				}

				static UserGroup()
				{
					throw null;
				}
			}
		}

		private static readonly MessageParser<UserGroupList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserGroupsFieldNumber = 1;

		private static readonly FieldCodec<Types.UserGroup> _repeated_userGroups_codec;

		private readonly RepeatedField<Types.UserGroup> userGroups_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public static MessageParser<UserGroupList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<Types.UserGroup> UserGroups
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public UserGroupList()
		{
			throw null;
		}

		public UserGroupList(UserGroupList other)
		{
			throw null;
		}

		public UserGroupList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(UserGroupList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(UserGroupList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static UserGroupList()
		{
			throw null;
		}
	}
	public sealed class Users : IMessage<Users>, IMessage, IEquatable<Users>, IDeepCloneable<Users>, IBufferMessage
	{
		private static readonly MessageParser<Users> _parser;

		private UnknownFieldSet _unknownFields;

		public const int Users_FieldNumber = 1;

		private static readonly FieldCodec<User> _repeated_users_codec;

		private readonly RepeatedField<User> users_;

		public static MessageParser<Users> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<User> Users_
		{
			get
			{
				throw null;
			}
		}

		public Users()
		{
			throw null;
		}

		public Users(Users other)
		{
			throw null;
		}

		public Users Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(Users other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(Users other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static Users()
		{
			throw null;
		}
	}
	public sealed class ValidatePurchaseAppleRequest : IMessage<ValidatePurchaseAppleRequest>, IMessage, IEquatable<ValidatePurchaseAppleRequest>, IDeepCloneable<ValidatePurchaseAppleRequest>, IBufferMessage
	{
		private static readonly MessageParser<ValidatePurchaseAppleRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ReceiptFieldNumber = 1;

		private string receipt_;

		public const int PersistFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_persist_codec;

		private bool? persist_;

		public static MessageParser<ValidatePurchaseAppleRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Receipt
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persist
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidatePurchaseAppleRequest()
		{
			throw null;
		}

		public ValidatePurchaseAppleRequest(ValidatePurchaseAppleRequest other)
		{
			throw null;
		}

		public ValidatePurchaseAppleRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatePurchaseAppleRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatePurchaseAppleRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatePurchaseAppleRequest()
		{
			throw null;
		}
	}
	public sealed class ValidateSubscriptionAppleRequest : IMessage<ValidateSubscriptionAppleRequest>, IMessage, IEquatable<ValidateSubscriptionAppleRequest>, IDeepCloneable<ValidateSubscriptionAppleRequest>, IBufferMessage
	{
		private static readonly MessageParser<ValidateSubscriptionAppleRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ReceiptFieldNumber = 1;

		private string receipt_;

		public const int PersistFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_persist_codec;

		private bool? persist_;

		public static MessageParser<ValidateSubscriptionAppleRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Receipt
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persist
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidateSubscriptionAppleRequest()
		{
			throw null;
		}

		public ValidateSubscriptionAppleRequest(ValidateSubscriptionAppleRequest other)
		{
			throw null;
		}

		public ValidateSubscriptionAppleRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidateSubscriptionAppleRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidateSubscriptionAppleRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidateSubscriptionAppleRequest()
		{
			throw null;
		}
	}
	public sealed class ValidatePurchaseGoogleRequest : IMessage<ValidatePurchaseGoogleRequest>, IMessage, IEquatable<ValidatePurchaseGoogleRequest>, IDeepCloneable<ValidatePurchaseGoogleRequest>, IBufferMessage
	{
		private static readonly MessageParser<ValidatePurchaseGoogleRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int PurchaseFieldNumber = 1;

		private string purchase_;

		public const int PersistFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_persist_codec;

		private bool? persist_;

		public static MessageParser<ValidatePurchaseGoogleRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Purchase
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persist
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidatePurchaseGoogleRequest()
		{
			throw null;
		}

		public ValidatePurchaseGoogleRequest(ValidatePurchaseGoogleRequest other)
		{
			throw null;
		}

		public ValidatePurchaseGoogleRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatePurchaseGoogleRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatePurchaseGoogleRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatePurchaseGoogleRequest()
		{
			throw null;
		}
	}
	public sealed class ValidateSubscriptionGoogleRequest : IMessage<ValidateSubscriptionGoogleRequest>, IMessage, IEquatable<ValidateSubscriptionGoogleRequest>, IDeepCloneable<ValidateSubscriptionGoogleRequest>, IBufferMessage
	{
		private static readonly MessageParser<ValidateSubscriptionGoogleRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ReceiptFieldNumber = 1;

		private string receipt_;

		public const int PersistFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_persist_codec;

		private bool? persist_;

		public static MessageParser<ValidateSubscriptionGoogleRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Receipt
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persist
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidateSubscriptionGoogleRequest()
		{
			throw null;
		}

		public ValidateSubscriptionGoogleRequest(ValidateSubscriptionGoogleRequest other)
		{
			throw null;
		}

		public ValidateSubscriptionGoogleRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidateSubscriptionGoogleRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidateSubscriptionGoogleRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidateSubscriptionGoogleRequest()
		{
			throw null;
		}
	}
	public sealed class ValidatePurchaseHuaweiRequest : IMessage<ValidatePurchaseHuaweiRequest>, IMessage, IEquatable<ValidatePurchaseHuaweiRequest>, IDeepCloneable<ValidatePurchaseHuaweiRequest>, IBufferMessage
	{
		private static readonly MessageParser<ValidatePurchaseHuaweiRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int PurchaseFieldNumber = 1;

		private string purchase_;

		public const int SignatureFieldNumber = 2;

		private string signature_;

		public const int PersistFieldNumber = 3;

		private static readonly FieldCodec<bool?> _single_persist_codec;

		private bool? persist_;

		public static MessageParser<ValidatePurchaseHuaweiRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Purchase
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Signature
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persist
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidatePurchaseHuaweiRequest()
		{
			throw null;
		}

		public ValidatePurchaseHuaweiRequest(ValidatePurchaseHuaweiRequest other)
		{
			throw null;
		}

		public ValidatePurchaseHuaweiRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatePurchaseHuaweiRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatePurchaseHuaweiRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatePurchaseHuaweiRequest()
		{
			throw null;
		}
	}
	public sealed class ValidatePurchaseFacebookInstantRequest : IMessage<ValidatePurchaseFacebookInstantRequest>, IMessage, IEquatable<ValidatePurchaseFacebookInstantRequest>, IDeepCloneable<ValidatePurchaseFacebookInstantRequest>, IBufferMessage
	{
		private static readonly MessageParser<ValidatePurchaseFacebookInstantRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int SignedRequestFieldNumber = 1;

		private string signedRequest_;

		public const int PersistFieldNumber = 2;

		private static readonly FieldCodec<bool?> _single_persist_codec;

		private bool? persist_;

		public static MessageParser<ValidatePurchaseFacebookInstantRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string SignedRequest
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? Persist
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidatePurchaseFacebookInstantRequest()
		{
			throw null;
		}

		public ValidatePurchaseFacebookInstantRequest(ValidatePurchaseFacebookInstantRequest other)
		{
			throw null;
		}

		public ValidatePurchaseFacebookInstantRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatePurchaseFacebookInstantRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatePurchaseFacebookInstantRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatePurchaseFacebookInstantRequest()
		{
			throw null;
		}
	}
	public sealed class ValidatedPurchase : IMessage<ValidatedPurchase>, IMessage, IEquatable<ValidatedPurchase>, IDeepCloneable<ValidatedPurchase>, IBufferMessage
	{
		private static readonly MessageParser<ValidatedPurchase> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserIdFieldNumber = 1;

		private string userId_;

		public const int ProductIdFieldNumber = 2;

		private string productId_;

		public const int TransactionIdFieldNumber = 3;

		private string transactionId_;

		public const int StoreFieldNumber = 4;

		private StoreProvider store_;

		public const int PurchaseTimeFieldNumber = 5;

		private Timestamp purchaseTime_;

		public const int CreateTimeFieldNumber = 6;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 7;

		private Timestamp updateTime_;

		public const int RefundTimeFieldNumber = 8;

		private Timestamp refundTime_;

		public const int ProviderResponseFieldNumber = 9;

		private string providerResponse_;

		public const int EnvironmentFieldNumber = 10;

		private StoreEnvironment environment_;

		public const int SeenBeforeFieldNumber = 11;

		private bool seenBefore_;

		public static MessageParser<ValidatedPurchase> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string ProductId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string TransactionId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public StoreProvider Store
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp PurchaseTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp RefundTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string ProviderResponse
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public StoreEnvironment Environment
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool SeenBefore
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidatedPurchase()
		{
			throw null;
		}

		public ValidatedPurchase(ValidatedPurchase other)
		{
			throw null;
		}

		public ValidatedPurchase Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatedPurchase other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatedPurchase other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatedPurchase()
		{
			throw null;
		}
	}
	public sealed class ValidatePurchaseResponse : IMessage<ValidatePurchaseResponse>, IMessage, IEquatable<ValidatePurchaseResponse>, IDeepCloneable<ValidatePurchaseResponse>, IBufferMessage
	{
		private static readonly MessageParser<ValidatePurchaseResponse> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ValidatedPurchasesFieldNumber = 1;

		private static readonly FieldCodec<ValidatedPurchase> _repeated_validatedPurchases_codec;

		private readonly RepeatedField<ValidatedPurchase> validatedPurchases_;

		public static MessageParser<ValidatePurchaseResponse> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<ValidatedPurchase> ValidatedPurchases
		{
			get
			{
				throw null;
			}
		}

		public ValidatePurchaseResponse()
		{
			throw null;
		}

		public ValidatePurchaseResponse(ValidatePurchaseResponse other)
		{
			throw null;
		}

		public ValidatePurchaseResponse Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatePurchaseResponse other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatePurchaseResponse other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatePurchaseResponse()
		{
			throw null;
		}
	}
	public sealed class ValidateSubscriptionResponse : IMessage<ValidateSubscriptionResponse>, IMessage, IEquatable<ValidateSubscriptionResponse>, IDeepCloneable<ValidateSubscriptionResponse>, IBufferMessage
	{
		private static readonly MessageParser<ValidateSubscriptionResponse> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ValidatedSubscriptionFieldNumber = 1;

		private ValidatedSubscription validatedSubscription_;

		public static MessageParser<ValidateSubscriptionResponse> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public ValidatedSubscription ValidatedSubscription
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidateSubscriptionResponse()
		{
			throw null;
		}

		public ValidateSubscriptionResponse(ValidateSubscriptionResponse other)
		{
			throw null;
		}

		public ValidateSubscriptionResponse Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidateSubscriptionResponse other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidateSubscriptionResponse other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidateSubscriptionResponse()
		{
			throw null;
		}
	}
	public sealed class ValidatedSubscription : IMessage<ValidatedSubscription>, IMessage, IEquatable<ValidatedSubscription>, IDeepCloneable<ValidatedSubscription>, IBufferMessage, IApiValidatedSubscription
	{
		private static readonly MessageParser<ValidatedSubscription> _parser;

		private UnknownFieldSet _unknownFields;

		public const int UserIdFieldNumber = 1;

		private string userId_;

		public const int ProductIdFieldNumber = 2;

		private string productId_;

		public const int OriginalTransactionIdFieldNumber = 3;

		private string originalTransactionId_;

		public const int StoreFieldNumber = 4;

		private StoreProvider store_;

		public const int PurchaseTimeFieldNumber = 5;

		private Timestamp purchaseTime_;

		public const int CreateTimeFieldNumber = 6;

		private Timestamp createTime_;

		public const int UpdateTimeFieldNumber = 7;

		private Timestamp updateTime_;

		public const int EnvironmentFieldNumber = 8;

		private StoreEnvironment environment_;

		public const int ExpiryTimeFieldNumber = 9;

		private Timestamp expiryTime_;

		public const int RefundTimeFieldNumber = 10;

		private Timestamp refundTime_;

		public const int ProviderResponseFieldNumber = 11;

		private string providerResponse_;

		public const int ProviderNotificationFieldNumber = 12;

		private string providerNotification_;

		public const int ActiveFieldNumber = 13;

		private bool active_;

		public static MessageParser<ValidatedSubscription> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string ProductId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string OriginalTransactionId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public StoreProvider Store
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp PurchaseTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp CreateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp UpdateTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public StoreEnvironment Environment
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp ExpiryTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Timestamp RefundTime
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string ProviderResponse
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string ProviderNotification
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool Active
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		string IApiValidatedSubscription.CreateTime
		{
			get
			{
				throw null;
			}
		}

		string IApiValidatedSubscription.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		string IApiValidatedSubscription.ExpiryTime
		{
			get
			{
				throw null;
			}
		}

		string IApiValidatedSubscription.PurchaseTime
		{
			get
			{
				throw null;
			}
		}

		string IApiValidatedSubscription.RefundTime
		{
			get
			{
				throw null;
			}
		}

		ApiStoreEnvironment IApiValidatedSubscription.Environment
		{
			get
			{
				throw null;
			}
		}

		ApiStoreProvider IApiValidatedSubscription.Store
		{
			get
			{
				throw null;
			}
		}

		public ValidatedSubscription()
		{
			throw null;
		}

		public ValidatedSubscription(ValidatedSubscription other)
		{
			throw null;
		}

		public ValidatedSubscription Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(ValidatedSubscription other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(ValidatedSubscription other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static ValidatedSubscription()
		{
			throw null;
		}
	}
	public sealed class PurchaseList : IMessage<PurchaseList>, IMessage, IEquatable<PurchaseList>, IDeepCloneable<PurchaseList>, IBufferMessage
	{
		private static readonly MessageParser<PurchaseList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ValidatedPurchasesFieldNumber = 1;

		private static readonly FieldCodec<ValidatedPurchase> _repeated_validatedPurchases_codec;

		private readonly RepeatedField<ValidatedPurchase> validatedPurchases_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public const int PrevCursorFieldNumber = 3;

		private string prevCursor_;

		public static MessageParser<PurchaseList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<ValidatedPurchase> ValidatedPurchases
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PrevCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public PurchaseList()
		{
			throw null;
		}

		public PurchaseList(PurchaseList other)
		{
			throw null;
		}

		public PurchaseList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(PurchaseList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(PurchaseList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static PurchaseList()
		{
			throw null;
		}
	}
	public sealed class SubscriptionList : IMessage<SubscriptionList>, IMessage, IEquatable<SubscriptionList>, IDeepCloneable<SubscriptionList>, IBufferMessage, IApiSubscriptionList
	{
		private static readonly MessageParser<SubscriptionList> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ValidatedSubscriptionsFieldNumber = 1;

		private static readonly FieldCodec<ValidatedSubscription> _repeated_validatedSubscriptions_codec;

		private readonly RepeatedField<ValidatedSubscription> validatedSubscriptions_;

		public const int CursorFieldNumber = 2;

		private string cursor_;

		public const int PrevCursorFieldNumber = 3;

		private string prevCursor_;

		public static MessageParser<SubscriptionList> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<ValidatedSubscription> ValidatedSubscriptions
		{
			get
			{
				throw null;
			}
		}

		public string Cursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string PrevCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IEnumerable<IApiValidatedSubscription> IApiSubscriptionList.ValidatedSubscriptions
		{
			get
			{
				throw null;
			}
		}

		public SubscriptionList()
		{
			throw null;
		}

		public SubscriptionList(SubscriptionList other)
		{
			throw null;
		}

		public SubscriptionList Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(SubscriptionList other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(SubscriptionList other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static SubscriptionList()
		{
			throw null;
		}
	}
	public sealed class WriteLeaderboardRecordRequest : IMessage<WriteLeaderboardRecordRequest>, IMessage, IEquatable<WriteLeaderboardRecordRequest>, IDeepCloneable<WriteLeaderboardRecordRequest>, IBufferMessage
	{
		public static class Types
		{
			public sealed class LeaderboardRecordWrite : IMessage<LeaderboardRecordWrite>, IMessage, IEquatable<LeaderboardRecordWrite>, IDeepCloneable<LeaderboardRecordWrite>, IBufferMessage
			{
				private static readonly MessageParser<LeaderboardRecordWrite> _parser;

				private UnknownFieldSet _unknownFields;

				public const int ScoreFieldNumber = 1;

				private long score_;

				public const int SubscoreFieldNumber = 2;

				private long subscore_;

				public const int MetadataFieldNumber = 3;

				private string metadata_;

				public const int OperatorFieldNumber = 4;

				private Operator operator_;

				public static MessageParser<LeaderboardRecordWrite> Parser
				{
					get
					{
						throw null;
					}
				}

				public static MessageDescriptor Descriptor
				{
					get
					{
						throw null;
					}
				}

				MessageDescriptor IMessage.Descriptor
				{
					get
					{
						throw null;
					}
				}

				public long Score
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public long Subscore
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public string Metadata
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public Operator Operator
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public LeaderboardRecordWrite()
				{
					throw null;
				}

				public LeaderboardRecordWrite(LeaderboardRecordWrite other)
				{
					throw null;
				}

				public LeaderboardRecordWrite Clone()
				{
					throw null;
				}

				public override bool Equals(object other)
				{
					throw null;
				}

				public bool Equals(LeaderboardRecordWrite other)
				{
					throw null;
				}

				public override int GetHashCode()
				{
					throw null;
				}

				public override string ToString()
				{
					throw null;
				}

				public void WriteTo(CodedOutputStream output)
				{
					throw null;
				}

				void IBufferMessage.InternalWriteTo(ref WriteContext output)
				{
					throw null;
				}

				public int CalculateSize()
				{
					throw null;
				}

				public void MergeFrom(LeaderboardRecordWrite other)
				{
					throw null;
				}

				public void MergeFrom(CodedInputStream input)
				{
					throw null;
				}

				void IBufferMessage.InternalMergeFrom(ref ParseContext input)
				{
					throw null;
				}

				static LeaderboardRecordWrite()
				{
					throw null;
				}
			}
		}

		private static readonly MessageParser<WriteLeaderboardRecordRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int LeaderboardIdFieldNumber = 1;

		private string leaderboardId_;

		public const int RecordFieldNumber = 2;

		private Types.LeaderboardRecordWrite record_;

		public static MessageParser<WriteLeaderboardRecordRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string LeaderboardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Types.LeaderboardRecordWrite Record
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public WriteLeaderboardRecordRequest()
		{
			throw null;
		}

		public WriteLeaderboardRecordRequest(WriteLeaderboardRecordRequest other)
		{
			throw null;
		}

		public WriteLeaderboardRecordRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(WriteLeaderboardRecordRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(WriteLeaderboardRecordRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static WriteLeaderboardRecordRequest()
		{
			throw null;
		}
	}
	public sealed class WriteStorageObject : IMessage<WriteStorageObject>, IMessage, IEquatable<WriteStorageObject>, IDeepCloneable<WriteStorageObject>, IBufferMessage
	{
		private static readonly MessageParser<WriteStorageObject> _parser;

		private UnknownFieldSet _unknownFields;

		public const int CollectionFieldNumber = 1;

		private string collection_;

		public const int KeyFieldNumber = 2;

		private string key_;

		public const int ValueFieldNumber = 3;

		private string value_;

		public const int VersionFieldNumber = 4;

		private string version_;

		public const int PermissionReadFieldNumber = 5;

		private static readonly FieldCodec<int?> _single_permissionRead_codec;

		private int? permissionRead_;

		public const int PermissionWriteFieldNumber = 6;

		private static readonly FieldCodec<int?> _single_permissionWrite_codec;

		private int? permissionWrite_;

		public static MessageParser<WriteStorageObject> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string Collection
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Key
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Value
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? PermissionRead
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int? PermissionWrite
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public WriteStorageObject()
		{
			throw null;
		}

		public WriteStorageObject(WriteStorageObject other)
		{
			throw null;
		}

		public WriteStorageObject Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(WriteStorageObject other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(WriteStorageObject other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static WriteStorageObject()
		{
			throw null;
		}
	}
	public sealed class WriteStorageObjectsRequest : IMessage<WriteStorageObjectsRequest>, IMessage, IEquatable<WriteStorageObjectsRequest>, IDeepCloneable<WriteStorageObjectsRequest>, IBufferMessage
	{
		private static readonly MessageParser<WriteStorageObjectsRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int ObjectsFieldNumber = 1;

		private static readonly FieldCodec<WriteStorageObject> _repeated_objects_codec;

		private readonly RepeatedField<WriteStorageObject> objects_;

		public static MessageParser<WriteStorageObjectsRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public RepeatedField<WriteStorageObject> Objects
		{
			get
			{
				throw null;
			}
		}

		public WriteStorageObjectsRequest()
		{
			throw null;
		}

		public WriteStorageObjectsRequest(WriteStorageObjectsRequest other)
		{
			throw null;
		}

		public WriteStorageObjectsRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(WriteStorageObjectsRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(WriteStorageObjectsRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static WriteStorageObjectsRequest()
		{
			throw null;
		}
	}
	public sealed class WriteTournamentRecordRequest : IMessage<WriteTournamentRecordRequest>, IMessage, IEquatable<WriteTournamentRecordRequest>, IDeepCloneable<WriteTournamentRecordRequest>, IBufferMessage
	{
		public static class Types
		{
			public sealed class TournamentRecordWrite : IMessage<TournamentRecordWrite>, IMessage, IEquatable<TournamentRecordWrite>, IDeepCloneable<TournamentRecordWrite>, IBufferMessage
			{
				private static readonly MessageParser<TournamentRecordWrite> _parser;

				private UnknownFieldSet _unknownFields;

				public const int ScoreFieldNumber = 1;

				private long score_;

				public const int SubscoreFieldNumber = 2;

				private long subscore_;

				public const int MetadataFieldNumber = 3;

				private string metadata_;

				public const int OperatorFieldNumber = 4;

				private Operator operator_;

				public static MessageParser<TournamentRecordWrite> Parser
				{
					get
					{
						throw null;
					}
				}

				public static MessageDescriptor Descriptor
				{
					get
					{
						throw null;
					}
				}

				MessageDescriptor IMessage.Descriptor
				{
					get
					{
						throw null;
					}
				}

				public long Score
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public long Subscore
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public string Metadata
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public Operator Operator
				{
					get
					{
						throw null;
					}
					set
					{
						throw null;
					}
				}

				public TournamentRecordWrite()
				{
					throw null;
				}

				public TournamentRecordWrite(TournamentRecordWrite other)
				{
					throw null;
				}

				public TournamentRecordWrite Clone()
				{
					throw null;
				}

				public override bool Equals(object other)
				{
					throw null;
				}

				public bool Equals(TournamentRecordWrite other)
				{
					throw null;
				}

				public override int GetHashCode()
				{
					throw null;
				}

				public override string ToString()
				{
					throw null;
				}

				public void WriteTo(CodedOutputStream output)
				{
					throw null;
				}

				void IBufferMessage.InternalWriteTo(ref WriteContext output)
				{
					throw null;
				}

				public int CalculateSize()
				{
					throw null;
				}

				public void MergeFrom(TournamentRecordWrite other)
				{
					throw null;
				}

				public void MergeFrom(CodedInputStream input)
				{
					throw null;
				}

				void IBufferMessage.InternalMergeFrom(ref ParseContext input)
				{
					throw null;
				}

				static TournamentRecordWrite()
				{
					throw null;
				}
			}
		}

		private static readonly MessageParser<WriteTournamentRecordRequest> _parser;

		private UnknownFieldSet _unknownFields;

		public const int TournamentIdFieldNumber = 1;

		private string tournamentId_;

		public const int RecordFieldNumber = 2;

		private Types.TournamentRecordWrite record_;

		public static MessageParser<WriteTournamentRecordRequest> Parser
		{
			get
			{
				throw null;
			}
		}

		public static MessageDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		MessageDescriptor IMessage.Descriptor
		{
			get
			{
				throw null;
			}
		}

		public string TournamentId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Types.TournamentRecordWrite Record
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public WriteTournamentRecordRequest()
		{
			throw null;
		}

		public WriteTournamentRecordRequest(WriteTournamentRecordRequest other)
		{
			throw null;
		}

		public WriteTournamentRecordRequest Clone()
		{
			throw null;
		}

		public override bool Equals(object other)
		{
			throw null;
		}

		public bool Equals(WriteTournamentRecordRequest other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw null;
		}

		void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
			throw null;
		}

		public int CalculateSize()
		{
			throw null;
		}

		public void MergeFrom(WriteTournamentRecordRequest other)
		{
			throw null;
		}

		public void MergeFrom(CodedInputStream input)
		{
			throw null;
		}

		void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			throw null;
		}

		static WriteTournamentRecordRequest()
		{
			throw null;
		}
	}
	public static class ApigrpcReflection
	{
		private static FileDescriptor descriptor;

		public static FileDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		static ApigrpcReflection()
		{
			throw null;
		}
	}
	public static class Nakama
	{
		private static class __Helper_MessageCache<T>
		{
			public static readonly bool IsBufferMessage;

			static __Helper_MessageCache()
			{
				throw null;
			}
		}

		public class NakamaClient : ClientBase<NakamaClient>
		{
			public NakamaClient(ChannelBase channel)
			{
				throw null;
			}

			public NakamaClient(CallInvoker callInvoker)
			{
				throw null;
			}

			protected NakamaClient()
			{
				throw null;
			}

			protected NakamaClient(ClientBaseConfiguration configuration)
			{
				throw null;
			}

			public virtual Empty AddFriends(AddFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty AddFriends(AddFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> AddFriendsAsync(AddFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> AddFriendsAsync(AddFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty AddGroupUsers(AddGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty AddGroupUsers(AddGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> AddGroupUsersAsync(AddGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> AddGroupUsersAsync(AddGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session SessionRefresh(SessionRefreshRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session SessionRefresh(SessionRefreshRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> SessionRefreshAsync(SessionRefreshRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> SessionRefreshAsync(SessionRefreshRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty SessionLogout(SessionLogoutRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty SessionLogout(SessionLogoutRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> SessionLogoutAsync(SessionLogoutRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> SessionLogoutAsync(SessionLogoutRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateApple(AuthenticateAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateApple(AuthenticateAppleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateAppleAsync(AuthenticateAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateAppleAsync(AuthenticateAppleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateCustom(AuthenticateCustomRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateCustom(AuthenticateCustomRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateCustomAsync(AuthenticateCustomRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateCustomAsync(AuthenticateCustomRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateDevice(AuthenticateDeviceRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateDevice(AuthenticateDeviceRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateDeviceAsync(AuthenticateDeviceRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateDeviceAsync(AuthenticateDeviceRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateEmail(AuthenticateEmailRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateEmail(AuthenticateEmailRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateEmailAsync(AuthenticateEmailRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateEmailAsync(AuthenticateEmailRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateFacebook(AuthenticateFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateFacebook(AuthenticateFacebookRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateFacebookAsync(AuthenticateFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateFacebookAsync(AuthenticateFacebookRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateFacebookInstantGame(AuthenticateFacebookInstantGameRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateFacebookInstantGame(AuthenticateFacebookInstantGameRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateFacebookInstantGameAsync(AuthenticateFacebookInstantGameRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateFacebookInstantGameAsync(AuthenticateFacebookInstantGameRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateGameCenter(AuthenticateGameCenterRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateGameCenter(AuthenticateGameCenterRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateGameCenterAsync(AuthenticateGameCenterRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateGameCenterAsync(AuthenticateGameCenterRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateGoogle(AuthenticateGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateGoogle(AuthenticateGoogleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateGoogleAsync(AuthenticateGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateGoogleAsync(AuthenticateGoogleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Session AuthenticateSteam(AuthenticateSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Session AuthenticateSteam(AuthenticateSteamRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateSteamAsync(AuthenticateSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Session> AuthenticateSteamAsync(AuthenticateSteamRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty BanGroupUsers(BanGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty BanGroupUsers(BanGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> BanGroupUsersAsync(BanGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> BanGroupUsersAsync(BanGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty BlockFriends(BlockFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty BlockFriends(BlockFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> BlockFriendsAsync(BlockFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> BlockFriendsAsync(BlockFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Group CreateGroup(CreateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Group CreateGroup(CreateGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Group> CreateGroupAsync(CreateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Group> CreateGroupAsync(CreateGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteAccount(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteAccount(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteAccountAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteAccountAsync(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteFriends(DeleteFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteFriends(DeleteFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteFriendsAsync(DeleteFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteFriendsAsync(DeleteFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteGroup(DeleteGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteGroup(DeleteGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteGroupAsync(DeleteGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteGroupAsync(DeleteGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteLeaderboardRecord(DeleteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteLeaderboardRecord(DeleteLeaderboardRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteLeaderboardRecordAsync(DeleteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteLeaderboardRecordAsync(DeleteLeaderboardRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteNotifications(DeleteNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteNotifications(DeleteNotificationsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteNotificationsAsync(DeleteNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteNotificationsAsync(DeleteNotificationsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteTournamentRecord(DeleteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteTournamentRecord(DeleteTournamentRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteTournamentRecordAsync(DeleteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteTournamentRecordAsync(DeleteTournamentRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DeleteStorageObjects(DeleteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DeleteStorageObjects(DeleteStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteStorageObjectsAsync(DeleteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DeleteStorageObjectsAsync(DeleteStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty Event(Event request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty Event(Event request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> EventAsync(Event request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> EventAsync(Event request, CallOptions options)
			{
				throw null;
			}

			public virtual Account GetAccount(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Account GetAccount(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Account> GetAccountAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Account> GetAccountAsync(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual Users GetUsers(GetUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Users GetUsers(GetUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Users> GetUsersAsync(GetUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Users> GetUsersAsync(GetUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidatedSubscription GetSubscription(GetSubscriptionRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidatedSubscription GetSubscription(GetSubscriptionRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatedSubscription> GetSubscriptionAsync(GetSubscriptionRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatedSubscription> GetSubscriptionAsync(GetSubscriptionRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual MatchmakerStats GetMatchmakerStats(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual MatchmakerStats GetMatchmakerStats(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<MatchmakerStats> GetMatchmakerStatsAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<MatchmakerStats> GetMatchmakerStatsAsync(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty Healthcheck(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty Healthcheck(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> HealthcheckAsync(Empty request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> HealthcheckAsync(Empty request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty ImportFacebookFriends(ImportFacebookFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty ImportFacebookFriends(ImportFacebookFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> ImportFacebookFriendsAsync(ImportFacebookFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> ImportFacebookFriendsAsync(ImportFacebookFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty ImportSteamFriends(ImportSteamFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty ImportSteamFriends(ImportSteamFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> ImportSteamFriendsAsync(ImportSteamFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> ImportSteamFriendsAsync(ImportSteamFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty JoinGroup(JoinGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty JoinGroup(JoinGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> JoinGroupAsync(JoinGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> JoinGroupAsync(JoinGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty JoinTournament(JoinTournamentRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty JoinTournament(JoinTournamentRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> JoinTournamentAsync(JoinTournamentRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> JoinTournamentAsync(JoinTournamentRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty KickGroupUsers(KickGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty KickGroupUsers(KickGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> KickGroupUsersAsync(KickGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> KickGroupUsersAsync(KickGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LeaveGroup(LeaveGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LeaveGroup(LeaveGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LeaveGroupAsync(LeaveGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LeaveGroupAsync(LeaveGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkApple(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkApple(AccountApple request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkAppleAsync(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkAppleAsync(AccountApple request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkCustom(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkCustom(AccountCustom request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkCustomAsync(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkCustomAsync(AccountCustom request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkDevice(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkDevice(AccountDevice request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkDeviceAsync(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkDeviceAsync(AccountDevice request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkEmail(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkEmail(AccountEmail request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkEmailAsync(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkEmailAsync(AccountEmail request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkFacebook(LinkFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkFacebook(LinkFacebookRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkFacebookAsync(LinkFacebookRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkFacebookAsync(LinkFacebookRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkFacebookInstantGame(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkFacebookInstantGame(AccountFacebookInstantGame request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkFacebookInstantGameAsync(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkFacebookInstantGameAsync(AccountFacebookInstantGame request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkGameCenter(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkGameCenter(AccountGameCenter request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkGameCenterAsync(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkGameCenterAsync(AccountGameCenter request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkGoogle(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkGoogle(AccountGoogle request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkGoogleAsync(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkGoogleAsync(AccountGoogle request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty LinkSteam(LinkSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty LinkSteam(LinkSteamRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkSteamAsync(LinkSteamRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> LinkSteamAsync(LinkSteamRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ChannelMessageList ListChannelMessages(ListChannelMessagesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ChannelMessageList ListChannelMessages(ListChannelMessagesRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ChannelMessageList> ListChannelMessagesAsync(ListChannelMessagesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ChannelMessageList> ListChannelMessagesAsync(ListChannelMessagesRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual FriendList ListFriends(ListFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual FriendList ListFriends(ListFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<FriendList> ListFriendsAsync(ListFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<FriendList> ListFriendsAsync(ListFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual FriendsOfFriendsList ListFriendsOfFriends(ListFriendsOfFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual FriendsOfFriendsList ListFriendsOfFriends(ListFriendsOfFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<FriendsOfFriendsList> ListFriendsOfFriendsAsync(ListFriendsOfFriendsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<FriendsOfFriendsList> ListFriendsOfFriendsAsync(ListFriendsOfFriendsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual GroupList ListGroups(ListGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual GroupList ListGroups(ListGroupsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<GroupList> ListGroupsAsync(ListGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<GroupList> ListGroupsAsync(ListGroupsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual GroupUserList ListGroupUsers(ListGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual GroupUserList ListGroupUsers(ListGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<GroupUserList> ListGroupUsersAsync(ListGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<GroupUserList> ListGroupUsersAsync(ListGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual LeaderboardRecordList ListLeaderboardRecords(ListLeaderboardRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual LeaderboardRecordList ListLeaderboardRecords(ListLeaderboardRecordsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAsync(ListLeaderboardRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAsync(ListLeaderboardRecordsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual LeaderboardRecordList ListLeaderboardRecordsAroundOwner(ListLeaderboardRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual LeaderboardRecordList ListLeaderboardRecordsAroundOwner(ListLeaderboardRecordsAroundOwnerRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ListLeaderboardRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ListLeaderboardRecordsAroundOwnerRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual MatchList ListMatches(ListMatchesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual MatchList ListMatches(ListMatchesRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<MatchList> ListMatchesAsync(ListMatchesRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<MatchList> ListMatchesAsync(ListMatchesRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual NotificationList ListNotifications(ListNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual NotificationList ListNotifications(ListNotificationsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<NotificationList> ListNotificationsAsync(ListNotificationsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<NotificationList> ListNotificationsAsync(ListNotificationsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual StorageObjectList ListStorageObjects(ListStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual StorageObjectList ListStorageObjects(ListStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<StorageObjectList> ListStorageObjectsAsync(ListStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<StorageObjectList> ListStorageObjectsAsync(ListStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual SubscriptionList ListSubscriptions(ListSubscriptionsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual SubscriptionList ListSubscriptions(ListSubscriptionsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<SubscriptionList> ListSubscriptionsAsync(ListSubscriptionsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<SubscriptionList> ListSubscriptionsAsync(ListSubscriptionsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual TournamentList ListTournaments(ListTournamentsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual TournamentList ListTournaments(ListTournamentsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<TournamentList> ListTournamentsAsync(ListTournamentsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<TournamentList> ListTournamentsAsync(ListTournamentsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual TournamentRecordList ListTournamentRecords(ListTournamentRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual TournamentRecordList ListTournamentRecords(ListTournamentRecordsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAsync(ListTournamentRecordsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAsync(ListTournamentRecordsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual TournamentRecordList ListTournamentRecordsAroundOwner(ListTournamentRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual TournamentRecordList ListTournamentRecordsAroundOwner(ListTournamentRecordsAroundOwnerRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ListTournamentRecordsAroundOwnerRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<TournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ListTournamentRecordsAroundOwnerRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual UserGroupList ListUserGroups(ListUserGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual UserGroupList ListUserGroups(ListUserGroupsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<UserGroupList> ListUserGroupsAsync(ListUserGroupsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<UserGroupList> ListUserGroupsAsync(ListUserGroupsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty PromoteGroupUsers(PromoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty PromoteGroupUsers(PromoteGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> PromoteGroupUsersAsync(PromoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> PromoteGroupUsersAsync(PromoteGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty DemoteGroupUsers(DemoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty DemoteGroupUsers(DemoteGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DemoteGroupUsersAsync(DemoteGroupUsersRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> DemoteGroupUsersAsync(DemoteGroupUsersRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual StorageObjects ReadStorageObjects(ReadStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual StorageObjects ReadStorageObjects(ReadStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<StorageObjects> ReadStorageObjectsAsync(ReadStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<StorageObjects> ReadStorageObjectsAsync(ReadStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Rpc RpcFunc(Rpc request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Rpc RpcFunc(Rpc request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Rpc> RpcFuncAsync(Rpc request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Rpc> RpcFuncAsync(Rpc request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkApple(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkApple(AccountApple request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkAppleAsync(AccountApple request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkAppleAsync(AccountApple request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkCustom(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkCustom(AccountCustom request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkCustomAsync(AccountCustom request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkCustomAsync(AccountCustom request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkDevice(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkDevice(AccountDevice request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkDeviceAsync(AccountDevice request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkDeviceAsync(AccountDevice request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkEmail(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkEmail(AccountEmail request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkEmailAsync(AccountEmail request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkEmailAsync(AccountEmail request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkFacebook(AccountFacebook request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkFacebook(AccountFacebook request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkFacebookAsync(AccountFacebook request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkFacebookAsync(AccountFacebook request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkFacebookInstantGame(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkFacebookInstantGame(AccountFacebookInstantGame request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkFacebookInstantGameAsync(AccountFacebookInstantGame request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkFacebookInstantGameAsync(AccountFacebookInstantGame request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkGameCenter(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkGameCenter(AccountGameCenter request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkGameCenterAsync(AccountGameCenter request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkGameCenterAsync(AccountGameCenter request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkGoogle(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkGoogle(AccountGoogle request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkGoogleAsync(AccountGoogle request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkGoogleAsync(AccountGoogle request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UnlinkSteam(AccountSteam request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UnlinkSteam(AccountSteam request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkSteamAsync(AccountSteam request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UnlinkSteamAsync(AccountSteam request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UpdateAccount(UpdateAccountRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UpdateAccount(UpdateAccountRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UpdateAccountAsync(UpdateAccountRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UpdateAccountAsync(UpdateAccountRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual Empty UpdateGroup(UpdateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual Empty UpdateGroup(UpdateGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UpdateGroupAsync(UpdateGroupRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<Empty> UpdateGroupAsync(UpdateGroupRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseApple(ValidatePurchaseAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseApple(ValidatePurchaseAppleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseAppleAsync(ValidatePurchaseAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseAppleAsync(ValidatePurchaseAppleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidateSubscriptionResponse ValidateSubscriptionApple(ValidateSubscriptionAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidateSubscriptionResponse ValidateSubscriptionApple(ValidateSubscriptionAppleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ValidateSubscriptionAppleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ValidateSubscriptionAppleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseGoogle(ValidatePurchaseGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseGoogle(ValidatePurchaseGoogleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ValidatePurchaseGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ValidatePurchaseGoogleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidateSubscriptionResponse ValidateSubscriptionGoogle(ValidateSubscriptionGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidateSubscriptionResponse ValidateSubscriptionGoogle(ValidateSubscriptionGoogleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ValidateSubscriptionGoogleRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ValidateSubscriptionGoogleRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseHuawei(ValidatePurchaseHuaweiRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseHuawei(ValidatePurchaseHuaweiRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ValidatePurchaseHuaweiRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ValidatePurchaseHuaweiRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseFacebookInstant(ValidatePurchaseFacebookInstantRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual ValidatePurchaseResponse ValidatePurchaseFacebookInstant(ValidatePurchaseFacebookInstantRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ValidatePurchaseFacebookInstantRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<ValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ValidatePurchaseFacebookInstantRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual LeaderboardRecord WriteLeaderboardRecord(WriteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual LeaderboardRecord WriteLeaderboardRecord(WriteLeaderboardRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecord> WriteLeaderboardRecordAsync(WriteLeaderboardRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecord> WriteLeaderboardRecordAsync(WriteLeaderboardRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual StorageObjectAcks WriteStorageObjects(WriteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual StorageObjectAcks WriteStorageObjects(WriteStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<StorageObjectAcks> WriteStorageObjectsAsync(WriteStorageObjectsRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<StorageObjectAcks> WriteStorageObjectsAsync(WriteStorageObjectsRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual LeaderboardRecord WriteTournamentRecord(WriteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual LeaderboardRecord WriteTournamentRecord(WriteTournamentRecordRequest request, CallOptions options)
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecord> WriteTournamentRecordAsync(WriteTournamentRecordRequest request, Metadata headers = null, DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				throw null;
			}

			public virtual AsyncUnaryCall<LeaderboardRecord> WriteTournamentRecordAsync(WriteTournamentRecordRequest request, CallOptions options)
			{
				throw null;
			}

			protected override NakamaClient NewInstance(ClientBaseConfiguration configuration)
			{
				throw null;
			}
		}

		public interface ILogger
		{
		}

		private static readonly string __ServiceName;

		private static readonly Marshaller<AddFriendsRequest> __Marshaller_nakama_api_AddFriendsRequest;

		private static readonly Marshaller<Empty> __Marshaller_google_protobuf_Empty;

		private static readonly Marshaller<AddGroupUsersRequest> __Marshaller_nakama_api_AddGroupUsersRequest;

		private static readonly Marshaller<SessionRefreshRequest> __Marshaller_nakama_api_SessionRefreshRequest;

		private static readonly Marshaller<Session> __Marshaller_nakama_api_Session;

		private static readonly Marshaller<SessionLogoutRequest> __Marshaller_nakama_api_SessionLogoutRequest;

		private static readonly Marshaller<AuthenticateAppleRequest> __Marshaller_nakama_api_AuthenticateAppleRequest;

		private static readonly Marshaller<AuthenticateCustomRequest> __Marshaller_nakama_api_AuthenticateCustomRequest;

		private static readonly Marshaller<AuthenticateDeviceRequest> __Marshaller_nakama_api_AuthenticateDeviceRequest;

		private static readonly Marshaller<AuthenticateEmailRequest> __Marshaller_nakama_api_AuthenticateEmailRequest;

		private static readonly Marshaller<AuthenticateFacebookRequest> __Marshaller_nakama_api_AuthenticateFacebookRequest;

		private static readonly Marshaller<AuthenticateFacebookInstantGameRequest> __Marshaller_nakama_api_AuthenticateFacebookInstantGameRequest;

		private static readonly Marshaller<AuthenticateGameCenterRequest> __Marshaller_nakama_api_AuthenticateGameCenterRequest;

		private static readonly Marshaller<AuthenticateGoogleRequest> __Marshaller_nakama_api_AuthenticateGoogleRequest;

		private static readonly Marshaller<AuthenticateSteamRequest> __Marshaller_nakama_api_AuthenticateSteamRequest;

		private static readonly Marshaller<BanGroupUsersRequest> __Marshaller_nakama_api_BanGroupUsersRequest;

		private static readonly Marshaller<BlockFriendsRequest> __Marshaller_nakama_api_BlockFriendsRequest;

		private static readonly Marshaller<CreateGroupRequest> __Marshaller_nakama_api_CreateGroupRequest;

		private static readonly Marshaller<Group> __Marshaller_nakama_api_Group;

		private static readonly Marshaller<DeleteFriendsRequest> __Marshaller_nakama_api_DeleteFriendsRequest;

		private static readonly Marshaller<DeleteGroupRequest> __Marshaller_nakama_api_DeleteGroupRequest;

		private static readonly Marshaller<DeleteLeaderboardRecordRequest> __Marshaller_nakama_api_DeleteLeaderboardRecordRequest;

		private static readonly Marshaller<DeleteNotificationsRequest> __Marshaller_nakama_api_DeleteNotificationsRequest;

		private static readonly Marshaller<DeleteTournamentRecordRequest> __Marshaller_nakama_api_DeleteTournamentRecordRequest;

		private static readonly Marshaller<DeleteStorageObjectsRequest> __Marshaller_nakama_api_DeleteStorageObjectsRequest;

		private static readonly Marshaller<Event> __Marshaller_nakama_api_Event;

		private static readonly Marshaller<Account> __Marshaller_nakama_api_Account;

		private static readonly Marshaller<GetUsersRequest> __Marshaller_nakama_api_GetUsersRequest;

		private static readonly Marshaller<Users> __Marshaller_nakama_api_Users;

		private static readonly Marshaller<GetSubscriptionRequest> __Marshaller_nakama_api_GetSubscriptionRequest;

		private static readonly Marshaller<ValidatedSubscription> __Marshaller_nakama_api_ValidatedSubscription;

		private static readonly Marshaller<MatchmakerStats> __Marshaller_nakama_api_MatchmakerStats;

		private static readonly Marshaller<ImportFacebookFriendsRequest> __Marshaller_nakama_api_ImportFacebookFriendsRequest;

		private static readonly Marshaller<ImportSteamFriendsRequest> __Marshaller_nakama_api_ImportSteamFriendsRequest;

		private static readonly Marshaller<JoinGroupRequest> __Marshaller_nakama_api_JoinGroupRequest;

		private static readonly Marshaller<JoinTournamentRequest> __Marshaller_nakama_api_JoinTournamentRequest;

		private static readonly Marshaller<KickGroupUsersRequest> __Marshaller_nakama_api_KickGroupUsersRequest;

		private static readonly Marshaller<LeaveGroupRequest> __Marshaller_nakama_api_LeaveGroupRequest;

		private static readonly Marshaller<AccountApple> __Marshaller_nakama_api_AccountApple;

		private static readonly Marshaller<AccountCustom> __Marshaller_nakama_api_AccountCustom;

		private static readonly Marshaller<AccountDevice> __Marshaller_nakama_api_AccountDevice;

		private static readonly Marshaller<AccountEmail> __Marshaller_nakama_api_AccountEmail;

		private static readonly Marshaller<LinkFacebookRequest> __Marshaller_nakama_api_LinkFacebookRequest;

		private static readonly Marshaller<AccountFacebookInstantGame> __Marshaller_nakama_api_AccountFacebookInstantGame;

		private static readonly Marshaller<AccountGameCenter> __Marshaller_nakama_api_AccountGameCenter;

		private static readonly Marshaller<AccountGoogle> __Marshaller_nakama_api_AccountGoogle;

		private static readonly Marshaller<LinkSteamRequest> __Marshaller_nakama_api_LinkSteamRequest;

		private static readonly Marshaller<ListChannelMessagesRequest> __Marshaller_nakama_api_ListChannelMessagesRequest;

		private static readonly Marshaller<ChannelMessageList> __Marshaller_nakama_api_ChannelMessageList;

		private static readonly Marshaller<ListFriendsRequest> __Marshaller_nakama_api_ListFriendsRequest;

		private static readonly Marshaller<FriendList> __Marshaller_nakama_api_FriendList;

		private static readonly Marshaller<ListFriendsOfFriendsRequest> __Marshaller_nakama_api_ListFriendsOfFriendsRequest;

		private static readonly Marshaller<FriendsOfFriendsList> __Marshaller_nakama_api_FriendsOfFriendsList;

		private static readonly Marshaller<ListGroupsRequest> __Marshaller_nakama_api_ListGroupsRequest;

		private static readonly Marshaller<GroupList> __Marshaller_nakama_api_GroupList;

		private static readonly Marshaller<ListGroupUsersRequest> __Marshaller_nakama_api_ListGroupUsersRequest;

		private static readonly Marshaller<GroupUserList> __Marshaller_nakama_api_GroupUserList;

		private static readonly Marshaller<ListLeaderboardRecordsRequest> __Marshaller_nakama_api_ListLeaderboardRecordsRequest;

		private static readonly Marshaller<LeaderboardRecordList> __Marshaller_nakama_api_LeaderboardRecordList;

		private static readonly Marshaller<ListLeaderboardRecordsAroundOwnerRequest> __Marshaller_nakama_api_ListLeaderboardRecordsAroundOwnerRequest;

		private static readonly Marshaller<ListMatchesRequest> __Marshaller_nakama_api_ListMatchesRequest;

		private static readonly Marshaller<MatchList> __Marshaller_nakama_api_MatchList;

		private static readonly Marshaller<ListNotificationsRequest> __Marshaller_nakama_api_ListNotificationsRequest;

		private static readonly Marshaller<NotificationList> __Marshaller_nakama_api_NotificationList;

		private static readonly Marshaller<ListStorageObjectsRequest> __Marshaller_nakama_api_ListStorageObjectsRequest;

		private static readonly Marshaller<StorageObjectList> __Marshaller_nakama_api_StorageObjectList;

		private static readonly Marshaller<ListSubscriptionsRequest> __Marshaller_nakama_api_ListSubscriptionsRequest;

		private static readonly Marshaller<SubscriptionList> __Marshaller_nakama_api_SubscriptionList;

		private static readonly Marshaller<ListTournamentsRequest> __Marshaller_nakama_api_ListTournamentsRequest;

		private static readonly Marshaller<TournamentList> __Marshaller_nakama_api_TournamentList;

		private static readonly Marshaller<ListTournamentRecordsRequest> __Marshaller_nakama_api_ListTournamentRecordsRequest;

		private static readonly Marshaller<TournamentRecordList> __Marshaller_nakama_api_TournamentRecordList;

		private static readonly Marshaller<ListTournamentRecordsAroundOwnerRequest> __Marshaller_nakama_api_ListTournamentRecordsAroundOwnerRequest;

		private static readonly Marshaller<ListUserGroupsRequest> __Marshaller_nakama_api_ListUserGroupsRequest;

		private static readonly Marshaller<UserGroupList> __Marshaller_nakama_api_UserGroupList;

		private static readonly Marshaller<PromoteGroupUsersRequest> __Marshaller_nakama_api_PromoteGroupUsersRequest;

		private static readonly Marshaller<DemoteGroupUsersRequest> __Marshaller_nakama_api_DemoteGroupUsersRequest;

		private static readonly Marshaller<ReadStorageObjectsRequest> __Marshaller_nakama_api_ReadStorageObjectsRequest;

		private static readonly Marshaller<StorageObjects> __Marshaller_nakama_api_StorageObjects;

		private static readonly Marshaller<Rpc> __Marshaller_nakama_api_Rpc;

		private static readonly Marshaller<AccountFacebook> __Marshaller_nakama_api_AccountFacebook;

		private static readonly Marshaller<AccountSteam> __Marshaller_nakama_api_AccountSteam;

		private static readonly Marshaller<UpdateAccountRequest> __Marshaller_nakama_api_UpdateAccountRequest;

		private static readonly Marshaller<UpdateGroupRequest> __Marshaller_nakama_api_UpdateGroupRequest;

		private static readonly Marshaller<ValidatePurchaseAppleRequest> __Marshaller_nakama_api_ValidatePurchaseAppleRequest;

		private static readonly Marshaller<ValidatePurchaseResponse> __Marshaller_nakama_api_ValidatePurchaseResponse;

		private static readonly Marshaller<ValidateSubscriptionAppleRequest> __Marshaller_nakama_api_ValidateSubscriptionAppleRequest;

		private static readonly Marshaller<ValidateSubscriptionResponse> __Marshaller_nakama_api_ValidateSubscriptionResponse;

		private static readonly Marshaller<ValidatePurchaseGoogleRequest> __Marshaller_nakama_api_ValidatePurchaseGoogleRequest;

		private static readonly Marshaller<ValidateSubscriptionGoogleRequest> __Marshaller_nakama_api_ValidateSubscriptionGoogleRequest;

		private static readonly Marshaller<ValidatePurchaseHuaweiRequest> __Marshaller_nakama_api_ValidatePurchaseHuaweiRequest;

		private static readonly Marshaller<ValidatePurchaseFacebookInstantRequest> __Marshaller_nakama_api_ValidatePurchaseFacebookInstantRequest;

		private static readonly Marshaller<WriteLeaderboardRecordRequest> __Marshaller_nakama_api_WriteLeaderboardRecordRequest;

		private static readonly Marshaller<LeaderboardRecord> __Marshaller_nakama_api_LeaderboardRecord;

		private static readonly Marshaller<WriteStorageObjectsRequest> __Marshaller_nakama_api_WriteStorageObjectsRequest;

		private static readonly Marshaller<StorageObjectAcks> __Marshaller_nakama_api_StorageObjectAcks;

		private static readonly Marshaller<WriteTournamentRecordRequest> __Marshaller_nakama_api_WriteTournamentRecordRequest;

		private static readonly Method<AddFriendsRequest, Empty> __Method_AddFriends;

		private static readonly Method<AddGroupUsersRequest, Empty> __Method_AddGroupUsers;

		private static readonly Method<SessionRefreshRequest, Session> __Method_SessionRefresh;

		private static readonly Method<SessionLogoutRequest, Empty> __Method_SessionLogout;

		private static readonly Method<AuthenticateAppleRequest, Session> __Method_AuthenticateApple;

		private static readonly Method<AuthenticateCustomRequest, Session> __Method_AuthenticateCustom;

		private static readonly Method<AuthenticateDeviceRequest, Session> __Method_AuthenticateDevice;

		private static readonly Method<AuthenticateEmailRequest, Session> __Method_AuthenticateEmail;

		private static readonly Method<AuthenticateFacebookRequest, Session> __Method_AuthenticateFacebook;

		private static readonly Method<AuthenticateFacebookInstantGameRequest, Session> __Method_AuthenticateFacebookInstantGame;

		private static readonly Method<AuthenticateGameCenterRequest, Session> __Method_AuthenticateGameCenter;

		private static readonly Method<AuthenticateGoogleRequest, Session> __Method_AuthenticateGoogle;

		private static readonly Method<AuthenticateSteamRequest, Session> __Method_AuthenticateSteam;

		private static readonly Method<BanGroupUsersRequest, Empty> __Method_BanGroupUsers;

		private static readonly Method<BlockFriendsRequest, Empty> __Method_BlockFriends;

		private static readonly Method<CreateGroupRequest, Group> __Method_CreateGroup;

		private static readonly Method<Empty, Empty> __Method_DeleteAccount;

		private static readonly Method<DeleteFriendsRequest, Empty> __Method_DeleteFriends;

		private static readonly Method<DeleteGroupRequest, Empty> __Method_DeleteGroup;

		private static readonly Method<DeleteLeaderboardRecordRequest, Empty> __Method_DeleteLeaderboardRecord;

		private static readonly Method<DeleteNotificationsRequest, Empty> __Method_DeleteNotifications;

		private static readonly Method<DeleteTournamentRecordRequest, Empty> __Method_DeleteTournamentRecord;

		private static readonly Method<DeleteStorageObjectsRequest, Empty> __Method_DeleteStorageObjects;

		private static readonly Method<Event, Empty> __Method_Event;

		private static readonly Method<Empty, Account> __Method_GetAccount;

		private static readonly Method<GetUsersRequest, Users> __Method_GetUsers;

		private static readonly Method<GetSubscriptionRequest, ValidatedSubscription> __Method_GetSubscription;

		private static readonly Method<Empty, MatchmakerStats> __Method_GetMatchmakerStats;

		private static readonly Method<Empty, Empty> __Method_Healthcheck;

		private static readonly Method<ImportFacebookFriendsRequest, Empty> __Method_ImportFacebookFriends;

		private static readonly Method<ImportSteamFriendsRequest, Empty> __Method_ImportSteamFriends;

		private static readonly Method<JoinGroupRequest, Empty> __Method_JoinGroup;

		private static readonly Method<JoinTournamentRequest, Empty> __Method_JoinTournament;

		private static readonly Method<KickGroupUsersRequest, Empty> __Method_KickGroupUsers;

		private static readonly Method<LeaveGroupRequest, Empty> __Method_LeaveGroup;

		private static readonly Method<AccountApple, Empty> __Method_LinkApple;

		private static readonly Method<AccountCustom, Empty> __Method_LinkCustom;

		private static readonly Method<AccountDevice, Empty> __Method_LinkDevice;

		private static readonly Method<AccountEmail, Empty> __Method_LinkEmail;

		private static readonly Method<LinkFacebookRequest, Empty> __Method_LinkFacebook;

		private static readonly Method<AccountFacebookInstantGame, Empty> __Method_LinkFacebookInstantGame;

		private static readonly Method<AccountGameCenter, Empty> __Method_LinkGameCenter;

		private static readonly Method<AccountGoogle, Empty> __Method_LinkGoogle;

		private static readonly Method<LinkSteamRequest, Empty> __Method_LinkSteam;

		private static readonly Method<ListChannelMessagesRequest, ChannelMessageList> __Method_ListChannelMessages;

		private static readonly Method<ListFriendsRequest, FriendList> __Method_ListFriends;

		private static readonly Method<ListFriendsOfFriendsRequest, FriendsOfFriendsList> __Method_ListFriendsOfFriends;

		private static readonly Method<ListGroupsRequest, GroupList> __Method_ListGroups;

		private static readonly Method<ListGroupUsersRequest, GroupUserList> __Method_ListGroupUsers;

		private static readonly Method<ListLeaderboardRecordsRequest, LeaderboardRecordList> __Method_ListLeaderboardRecords;

		private static readonly Method<ListLeaderboardRecordsAroundOwnerRequest, LeaderboardRecordList> __Method_ListLeaderboardRecordsAroundOwner;

		private static readonly Method<ListMatchesRequest, MatchList> __Method_ListMatches;

		private static readonly Method<ListNotificationsRequest, NotificationList> __Method_ListNotifications;

		private static readonly Method<ListStorageObjectsRequest, StorageObjectList> __Method_ListStorageObjects;

		private static readonly Method<ListSubscriptionsRequest, SubscriptionList> __Method_ListSubscriptions;

		private static readonly Method<ListTournamentsRequest, TournamentList> __Method_ListTournaments;

		private static readonly Method<ListTournamentRecordsRequest, TournamentRecordList> __Method_ListTournamentRecords;

		private static readonly Method<ListTournamentRecordsAroundOwnerRequest, TournamentRecordList> __Method_ListTournamentRecordsAroundOwner;

		private static readonly Method<ListUserGroupsRequest, UserGroupList> __Method_ListUserGroups;

		private static readonly Method<PromoteGroupUsersRequest, Empty> __Method_PromoteGroupUsers;

		private static readonly Method<DemoteGroupUsersRequest, Empty> __Method_DemoteGroupUsers;

		private static readonly Method<ReadStorageObjectsRequest, StorageObjects> __Method_ReadStorageObjects;

		private static readonly Method<Rpc, Rpc> __Method_RpcFunc;

		private static readonly Method<AccountApple, Empty> __Method_UnlinkApple;

		private static readonly Method<AccountCustom, Empty> __Method_UnlinkCustom;

		private static readonly Method<AccountDevice, Empty> __Method_UnlinkDevice;

		private static readonly Method<AccountEmail, Empty> __Method_UnlinkEmail;

		private static readonly Method<AccountFacebook, Empty> __Method_UnlinkFacebook;

		private static readonly Method<AccountFacebookInstantGame, Empty> __Method_UnlinkFacebookInstantGame;

		private static readonly Method<AccountGameCenter, Empty> __Method_UnlinkGameCenter;

		private static readonly Method<AccountGoogle, Empty> __Method_UnlinkGoogle;

		private static readonly Method<AccountSteam, Empty> __Method_UnlinkSteam;

		private static readonly Method<UpdateAccountRequest, Empty> __Method_UpdateAccount;

		private static readonly Method<UpdateGroupRequest, Empty> __Method_UpdateGroup;

		private static readonly Method<ValidatePurchaseAppleRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseApple;

		private static readonly Method<ValidateSubscriptionAppleRequest, ValidateSubscriptionResponse> __Method_ValidateSubscriptionApple;

		private static readonly Method<ValidatePurchaseGoogleRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseGoogle;

		private static readonly Method<ValidateSubscriptionGoogleRequest, ValidateSubscriptionResponse> __Method_ValidateSubscriptionGoogle;

		private static readonly Method<ValidatePurchaseHuaweiRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseHuawei;

		private static readonly Method<ValidatePurchaseFacebookInstantRequest, ValidatePurchaseResponse> __Method_ValidatePurchaseFacebookInstant;

		private static readonly Method<WriteLeaderboardRecordRequest, LeaderboardRecord> __Method_WriteLeaderboardRecord;

		private static readonly Method<WriteStorageObjectsRequest, StorageObjectAcks> __Method_WriteStorageObjects;

		private static readonly Method<WriteTournamentRecordRequest, LeaderboardRecord> __Method_WriteTournamentRecord;

		public static ServiceDescriptor Descriptor
		{
			get
			{
				throw null;
			}
		}

		private static void __Helper_SerializeMessage(IMessage message, SerializationContext context)
		{
			throw null;
		}

		private static T __Helper_DeserializeMessage<T>(DeserializationContext context, MessageParser<T> parser) where T : IMessage<T>
		{
			throw null;
		}

		static Nakama()
		{
			throw null;
		}
	}
	internal class NakamaGrpcClient : IClient
	{
		[StructLayout((LayoutKind)3)]
		private struct <AddFriendsAsync>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateAppleAsync>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public string token;

			public string username;

			public bool create;

			public Dictionary<string, string> vars;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private AuthenticateAppleRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateCustomAsync>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public string id;

			public string username;

			public bool create;

			public Dictionary<string, string> vars;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private AuthenticateCustomRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateDeviceAsync>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public string id;

			public string username;

			public bool create;

			public Dictionary<string, string> vars;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private AuthenticateDeviceRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateEmailAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public string email;

			public string password;

			public string username;

			public bool create;

			public Dictionary<string, string> vars;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private AuthenticateEmailRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateFacebookAsync>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public string token;

			public string username;

			public bool create;

			public Dictionary<string, string> vars;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private AuthenticateFacebookRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateGameCenterAsync>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AuthenticateGoogleAsync>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public string token;

			public string username;

			public bool create;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private AuthenticateGoogleRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DeleteNotificationsAsync>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public IEnumerable<string> ids;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private DeleteNotificationsRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DeleteStorageObjectsAsync>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public StorageObjectId[] ids;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private DeleteStorageObjectsRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetAccountAsync>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiAccount> <>t__builder;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private Empty <request>5__2;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Account> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetRequestCallOptions>d__132 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<CallOptions> <>t__builder;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private UniTask<Metadata>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetRequestMetadata>d__131 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<Metadata> <>t__builder;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private TaskAwaiter<ISession> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LinkAppleAsync>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string token;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountApple <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LinkCustomAsync>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string id;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountCustom <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LinkDeviceAsync>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string id;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountDevice <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LinkFacebookAsync>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string token;

			public bool? import;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private LinkFacebookRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LinkGoogleAsync>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string token;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountGoogle <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ListChannelMessagesAsync>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiChannelMessageList> <>t__builder;

			public string channelId;

			public int limit;

			public bool forward;

			public string cursor;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private ListChannelMessagesRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<ChannelMessageList> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ListNotificationsAsync>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiNotificationList> <>t__builder;

			public int limit;

			public string cacheableCursor;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private ListNotificationsRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<NotificationList> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ListSubscriptionsAsync>d__95 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiSubscriptionList> <>t__builder;

			public int limit;

			public string cursor;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private ListSubscriptionsRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<SubscriptionList> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ReadStorageObjectsAsync>d__103 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiStorageObjects> <>t__builder;

			public IApiReadStorageObjectId[] ids;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private ReadStorageObjectsRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<StorageObjects> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RpcAsync>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiRpc> <>t__builder;

			public string id;

			public string payload;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private Rpc <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Rpc> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SessionLogoutAsync>d__108 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public ISession session;

			public NakamaGrpcClient <>4__this;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private SessionLogoutRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SessionRefreshAsync>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<ISession> <>t__builder;

			public ISession session;

			public Dictionary<string, string> vars;

			public NakamaGrpcClient <>4__this;

			public CancellationToken canceller;

			private TaskAwaiter<Session> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnlinkAppleAsync>d__111 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string token;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountApple <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnlinkCustomAsync>d__112 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string id;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountCustom <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnlinkDeviceAsync>d__113 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string id;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountDevice <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnlinkEmailAsync>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string email;

			public string password;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountEmail <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnlinkFacebookAsync>d__115 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string token;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountFacebook <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UnlinkGoogleAsync>d__117 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string token;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private AccountGoogle <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateAccountAsync>d__119 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public string username;

			public string displayName;

			public string avatarUrl;

			public string langTag;

			public string location;

			public string timezone;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private UpdateAccountRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<Empty> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WriteStorageObjectsAsync>d__128 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<IApiStorageObjectAcks> <>t__builder;

			public IApiWriteStorageObject[] objects;

			public NakamaGrpcClient <>4__this;

			public ISession session;

			public RetryConfiguration retryConfiguration;

			public CancellationToken canceller;

			private WriteStorageObjectsRequest <request>5__2;

			private DateTime <startTime>5__3;

			private StatusCode <statusCode>5__4;

			private UniTask<CallOptions>.Awaiter <>u__1;

			private TaskAwaiter<StorageObjectAcks> <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string SCHEME = "grpc";

		private readonly Nakama.NakamaClient _client;

		private readonly Nakama.NakamaClient _clientWithRetryPolicy;

		private Action<ISession> m_ReceivedSessionUpdated;

		private IReadOnlyList<string> _excludedRetryRpcRequests;

		public bool AutoRefreshSession
		{
			get
			{
				throw null;
			}
		}

		public RetryConfiguration GlobalRetryConfiguration
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Host
		{
			get
			{
				throw null;
			}
		}

		public int Port
		{
			get
			{
				throw null;
			}
		}

		public string Scheme
		{
			get
			{
				throw null;
			}
		}

		public string ServerKey
		{
			get
			{
				throw null;
			}
		}

		public int Timeout
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ILogger Logger
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public LoadBalancerSession LoadBalancerSession
		{
			get
			{
				throw null;
			}
		}

		public INetworkTimeTracker TimeTracker
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string LoginToken
		{
			get
			{
				throw null;
			}
		}

		public event Action<ISession> ReceivedSessionUpdated
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public NakamaGrpcClient(SayKitNetworkConfig settings, LoadBalancerSession loadBalancerSession, string loginToken, bool autoRefreshSession = true)
		{
			throw null;
		}

		public Task AddFriendsAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task AddGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateAppleAsync(string token, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateCustomAsync(string id, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateDeviceAsync(string id, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateEmailAsync(string email, string password, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateFacebookAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateGameCenterAsync(string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateGoogleAsync(string token, string username = null, bool create = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> AuthenticateSteamAsync(string token, string username = null, bool create = true, bool import = true, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task BanGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task BlockFriendsAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiGroup> CreateGroupAsync(ISession session, string name, string description = "", string avatarUrl = null, string langTag = null, bool open = true, int maxCount = 100, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteFriendsAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteLeaderboardRecordAsync(ISession session, string leaderboardId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteNotificationsAsync(ISession session, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteStorageObjectsAsync(ISession session, StorageObjectId[] ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DeleteTournamentRecordAsync(ISession session, string tournamentId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task DemoteGroupUsersAsync(ISession session, string groupId, IEnumerable<string> userIds, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task EventAsync(ISession session, string name, Dictionary<string, string> properties, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiAccount> GetAccountAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidatedSubscription> GetSubscriptionAsync(ISession session, string productId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiUsers> GetUsersAsync(ISession session, IEnumerable<string> ids, IEnumerable<string> usernames = null, IEnumerable<string> facebookIds = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task ImportFacebookFriendsAsync(ISession session, string token, bool? reset = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task ImportSteamFriendsAsync(ISession session, string token, bool? reset = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task JoinGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task JoinTournamentAsync(ISession session, string tournamentId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task KickGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LeaveGroupAsync(ISession session, string groupId, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkEmailAsync(ISession session, string email, string password, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkFacebookAsync(ISession session, string token, bool? import, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkGameCenterAsync(ISession session, string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task LinkSteamAsync(ISession session, string token, bool import, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, IChannel channel, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiChannelMessageList> ListChannelMessagesAsync(ISession session, string channelId, int limit = 1, bool forward = true, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiFriendList> ListFriendsAsync(ISession session, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiGroupUserList> ListGroupUsersAsync(ISession session, string groupId, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiGroupList> ListGroupsAsync(ISession session, string name = null, int limit = 1, string cursor = null, string langTag = null, int? members = null, bool? open = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiLeaderboardRecordList> ListLeaderboardRecordsAsync(ISession session, string leaderboardId, IEnumerable<string> ownerIds = null, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiLeaderboardRecordList> ListLeaderboardRecordsAroundOwnerAsync(ISession session, string leaderboardId, string ownerId, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiMatchList> ListMatchesAsync(ISession session, int min, int max, int limit, bool authoritative, string label, string query, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiNotificationList> ListNotificationsAsync(ISession session, int limit = 1, string cacheableCursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiStorageObjectList> ListStorageObjects(ISession session, string collection, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiStorageObjectList> ListStorageObjectsAsync(ISession session, string collection, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiSubscriptionList> ListSubscriptionsAsync(ISession session, int limit, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiTournamentRecordList> ListTournamentRecordsAroundOwnerAsync(ISession session, string tournamentId, string ownerId, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiTournamentRecordList> ListTournamentRecordsAsync(ISession session, string tournamentId, IEnumerable<string> ownerIds = null, long? expiry = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiTournamentList> ListTournamentsAsync(ISession session, int categoryStart, int categoryEnd, int? startTime = null, int? endTime = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiUserGroupList> ListUserGroupsAsync(ISession session, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiUserGroupList> ListUserGroupsAsync(ISession session, string userId, int? state = null, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiStorageObjectList> ListUsersStorageObjectsAsync(ISession session, string collection, string userId, int limit = 1, string cursor = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task PromoteGroupUsersAsync(ISession session, string groupId, IEnumerable<string> ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiStorageObjects> ReadStorageObjectsAsync(ISession session, IApiReadStorageObjectId[] ids, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiRpc> RpcAsync(ISession session, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiRpc> RpcAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiRpc> RpcAsync(string httpKey, string id, string payload, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiRpc> RpcAsync(string httpKey, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task SessionLogoutAsync(ISession session, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task SessionLogoutAsync(string authToken, string refreshToken, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<ISession> SessionRefreshAsync(ISession session, Dictionary<string, string> vars = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkAppleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkCustomAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkDeviceAsync(ISession session, string id, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkEmailAsync(ISession session, string email, string password, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkFacebookAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkGameCenterAsync(ISession session, string bundleId, string playerId, string publicKeyUrl, string salt, string signature, string timestamp, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkGoogleAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UnlinkSteamAsync(ISession session, string token, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UpdateAccountAsync(ISession session, string username, string displayName = null, string avatarUrl = null, string langTag = null, string location = null, string timezone = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task UpdateGroupAsync(ISession session, string groupId, string name, bool open, string description = null, string avatarUrl = null, string langTag = null, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidatePurchaseResponse> ValidatePurchaseAppleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidatePurchaseResponse> ValidatePurchaseFacebookInstantAsync(ISession session, string signedRequest, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidatePurchaseResponse> ValidatePurchaseGoogleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidatePurchaseResponse> ValidatePurchaseHuaweiAsync(ISession session, string receipt, string signature, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidateSubscriptionResponse> ValidateSubscriptionAppleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiValidateSubscriptionResponse> ValidateSubscriptionGoogleAsync(ISession session, string receipt, bool persist = true, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiLeaderboardRecord> WriteLeaderboardRecordAsync(ISession session, string leaderboardId, long score, long subScore = 0L, string metadata = null, ApiOperator apiOperator = ApiOperator.NO_OVERRIDE, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiStorageObjectAcks> WriteStorageObjectsAsync(ISession session, IApiWriteStorageObject[] objects, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		public Task<IApiLeaderboardRecord> WriteTournamentRecordAsync(ISession session, string tournamentId, long score, long subScore = 0L, string metadata = null, ApiOperator apiOperator = ApiOperator.NO_OVERRIDE, RetryConfiguration retryConfiguration = null, CancellationToken canceller = default(CancellationToken))
		{
			throw null;
		}

		private Metadata GetAuthMetadata()
		{
			throw null;
		}

		private UniTask<Metadata> GetRequestMetadata(ISession session, RetryConfiguration retryConfiguration, CancellationToken canceller)
		{
			throw null;
		}

		private UniTask<CallOptions> GetRequestCallOptions(ISession session, RetryConfiguration retryConfiguration, CancellationToken canceller)
		{
			throw null;
		}

		private string GetStatus(StatusCode statusCode)
		{
			throw null;
		}

		private ApiResponseException ToApiResponseException(RpcException e)
		{
			throw null;
		}

		private long GetHttpStatusCode(StatusCode statusCode)
		{
			throw null;
		}
	}
	internal class NakamaGrpcSession : ISession
	{
		public static readonly DateTime Epoch;

		public string AuthToken
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool Created
		{
			get
			{
				throw null;
			}
		}

		public long CreateTime
		{
			get
			{
				throw null;
			}
		}

		public long ExpireTime
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsExpired
		{
			get
			{
				throw null;
			}
		}

		public bool IsRefreshExpired
		{
			get
			{
				throw null;
			}
		}

		public long RefreshExpireTime
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string RefreshToken
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IDictionary<string, string> Vars
		{
			get
			{
				throw null;
			}
		}

		public string Username
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool HasExpired(DateTime offset)
		{
			throw null;
		}

		public bool HasRefreshExpired(DateTime offset)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		internal NakamaGrpcSession(string authToken, string refreshToken, bool created)
		{
			throw null;
		}

		public void Update(string authToken, string refreshToken)
		{
			throw null;
		}

		public static ISession Restore(string authToken, string refreshToken = null)
		{
			throw null;
		}

		private static string JwtUnpack(string jwt)
		{
			throw null;
		}

		static NakamaGrpcSession()
		{
			throw null;
		}
	}
	internal static class Extensions
	{
		public static string ToStr(Timestamp timestamp)
		{
			throw null;
		}
	}
}
namespace BlackDeck.Network
{
	public class NetworkEventReceivedChannelMessage : INetworkEventReceivedChannelMessage, IEventBase
	{
		public IApiChannelMessage Message
		{
			get
			{
				throw null;
			}
		}

		public NetworkEventReceivedChannelMessage(IApiChannelMessage message)
		{
			throw null;
		}
	}
	public class NetworkEventReceivedChannelPresence : INetworkEventReceivedChannelPresence, IEventBase
	{
		public IChannelPresenceEvent Presence
		{
			get
			{
				throw null;
			}
		}

		public NetworkEventReceivedChannelPresence(IChannelPresenceEvent presence)
		{
			throw null;
		}
	}
	public class NetworkEventSocketClosed : INetworkEventSocketClosed, IEventBase
	{
		public NetworkEventSocketClosed()
		{
			throw null;
		}
	}
	public class NetworkEventSocketConnected : INetworkEventSocketConnected, IEventBase
	{
		public NetworkEventSocketConnected()
		{
			throw null;
		}
	}
	public class NakamaLoggerDebug : Nakama.ILogger
	{
		public void DebugFormat(string format, object[] args)
		{
			throw null;
		}

		public void ErrorFormat(string format, object[] args)
		{
			throw null;
		}

		public void InfoFormat(string format, object[] args)
		{
			throw null;
		}

		public void WarnFormat(string format, object[] args)
		{
			throw null;
		}

		public NakamaLoggerDebug()
		{
			throw null;
		}
	}
	public class NakamaEmptyLogger : Nakama.ILogger
	{
		public void DebugFormat(string format, object[] args)
		{
			throw null;
		}

		public void ErrorFormat(string format, object[] args)
		{
			throw null;
		}

		public void InfoFormat(string format, object[] args)
		{
			throw null;
		}

		public void WarnFormat(string format, object[] args)
		{
			throw null;
		}

		public NakamaEmptyLogger()
		{
			throw null;
		}
	}
	public sealed class NetworkNakamaAdapterUnityWebRequestAdvance : IHttpAdapter
	{
		private sealed class LoggerUnity : Nakama.ILogger
		{
			public void DebugFormat(string format, object[] args)
			{
				throw null;
			}

			public void ErrorFormat(string format, object[] args)
			{
				throw null;
			}

			public void InfoFormat(string format, object[] args)
			{
				throw null;
			}

			public void WarnFormat(string format, object[] args)
			{
				throw null;
			}

			public LoggerUnity()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Send>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public NetworkNakamaAdapterUnityWebRequestAdvance <>4__this;

			public IDictionary<string, string> headers;

			public string method;

			public Uri uri;

			public byte[] body;

			public CancellationToken? cancellationToken;

			private UnityWebRequest <www>5__2;

			private CancellationToken <token>5__3;

			private DateTime <startTime>5__4;

			private UniTask.Awaiter <>u__1;

			private UniTask<UnityWebRequest>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly INetworkTimeTracker _timeTracker;

		private readonly LoadBalancerSession _loadBalancerSession;

		private readonly LoggerUnity _logger;

		public TransientExceptionDelegate TransientExceptionDelegate
		{
			get
			{
				throw null;
			}
		}

		public Nakama.ILogger Logger
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkNakamaAdapterUnityWebRequestAdvance(INetworkTimeTracker timeTracker, LoadBalancerSession loadBalancerSession)
		{
			throw null;
		}

		private static ApiResponseException GenerateTimeout()
		{
			throw null;
		}

		private static ApiResponseException GenerateReport(UnityWebRequestException exception)
		{
			throw null;
		}

		private static ApiResponseException GenerateReport(UnityWebRequest request, Exception requestException = null)
		{
			throw null;
		}

		private UniTask<string> Send(string method, Uri uri, IDictionary<string, string> headers, byte[] body, CancellationToken? cancellationToken)
		{
			throw null;
		}

		public Task<string> SendAsync(string method, Uri uri, IDictionary<string, string> headers, byte[] body, int timeout = 3, CancellationToken? cancellationToken = null)
		{
			throw null;
		}

		private static string GetStepName(Uri uri)
		{
			throw null;
		}

		private void TrackTime(Uri uri, DateTime startTime, HttpStatusCode code)
		{
			throw null;
		}

		private static UnityWebRequest BuildRequest(string method, Uri uri, IDictionary<string, string> headers, byte[] body)
		{
			throw null;
		}

		private static bool IsTransientException(Exception e)
		{
			throw null;
		}
	}
	public sealed class NetworkNakamaApi : NetworkBackendApi, INetworkBackendMailApi, INetworkBackendGuildsApi
	{
		[Serializable]
		private class NotificationPushParams : NetworkParametersBase
		{
			public string targetUser;

			public string pushType;

			public bool doChecks;

			public bool withDelay;

			public NotificationPushParams()
			{
				throw null;
			}
		}

		[Serializable]
		private class NotificationSettingsParams : NetworkParametersBase
		{
			public bool disableNotifications;

			public int timeZoneShiftMinutes;

			public NotificationSettingsParams()
			{
				throw null;
			}
		}

		[Serializable]
		private class NotificationTokenParams : NetworkParametersBase
		{
			public string token;

			public NotificationTokenParams()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <CheckSession>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkContext networkContext;

			public NetworkNakamaApi <>4__this;

			public CancellationToken cancellationToken;

			private NetworkNakamaContext <nakamaContext>5__2;

			private (DateTime, TimeSpan, bool) <serverTime>5__3;

			private UniTask<(DateTime, TimeSpan, bool)>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetServerTime>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<(DateTime, TimeSpan, bool)> <>t__builder;

			public NetworkNakamaApi <>4__this;

			public NetworkContext networkContext;

			public CancellationToken token;

			private DateTime <time>5__2;

			private UnityWebRequest <request>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnDestroy>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskVoidMethodBuilder <>t__builder;

			public NetworkContext networkContext;

			public NetworkNakamaApi <>4__this;

			private NetworkNakamaContext <nakamaContext>5__2;

			private UniTask<(DateTime, TimeSpan, bool)>.Awaiter <>u__1;

			private TaskAwaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RefreshSession>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkContext networkContext;

			public CancellationToken cancellationToken;

			public NetworkNakamaApi <>4__this;

			private NetworkNakamaContext <nakamaContext>5__2;

			private bool <needRelogin>5__3;

			private TaskAwaiter<ISession> <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SendWebRequest>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public UnityWebRequest webRequest;

			public CancellationToken cancellationToken;

			private UniTask<UnityWebRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SessionReLogin>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaContext nakamaContext;

			public CancellationToken cancellationToken;

			private TaskAwaiter<ISession> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <UpdateLoadBalancerSession>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkContext networkContext;

			public NetworkNakamaApi <>4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private TimeSpan _delta;

		private float _realtimePreviousRequest;

		private static string _guid;

		public override string Name
		{
			get
			{
				throw null;
			}
		}

		public static string NetworkSession
		{
			get
			{
				throw null;
			}
		}

		public override UniTask<(DateTime, TimeSpan, bool)> GetServerTime(NetworkContext networkContext, CancellationToken token)
		{
			throw null;
		}

		public override void SetContext(NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<TResult> CallBackend<TResult>(string functionName, NetworkParametersBase parameters, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultLogin> RequestLogin(ConfigEnums.LoginProviderType type, string token, bool createAccount, LoadBalancerSession loadBalancerSession)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestLink(ConfigEnums.LoginProviderType type, string token, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(ConfigEnums.LoginProviderType type, string token, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string itemId, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(string[] tags, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkMailResponse> RequestMailCheck(NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestMailDelete(List<string> mailIds, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context)
		{
			throw null;
		}

		public override UniTaskVoid OnDestroy(NetworkContext networkContext)
		{
			throw null;
		}

		private UniTask SessionReLogin(NetworkNakamaContext nakamaContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		public override UniTask CheckSession(NetworkContext networkContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		public override UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		public override UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		public override UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildSearch> RequestGuildSearch(string nameFilter, bool? isOpen, string language, int limit, string cursor, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildCreate> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, int shard, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildInfo(string guildId, List<NetworkGuildBossRevision> revisions, bool disableSendWars, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildAutoJoin> RequestGuildAutoJoin(string language, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildJoin> RequestGuildJoinRequest(string guildId, string requestMessage, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinAccept(string userId, string messageId, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinReject(string userId, string messageId, long banDuration, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserPromote(string userId, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserDemote(string userId, long banDuration, bool clearMessages, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildLeave(NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultUserInfo> RequestGuildNextLeaderInfo(NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildAnnouncementUpdate(string message, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultJoinChat> RequestJoinChat(string guildId, NetworkContext context)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession)
		{
			throw null;
		}

		public override NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultListChannelMessages> RequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestSendChatMessage(string message, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultFragmentsHelp> RequestFragmentsHelp(int maxFragmentsCount, string cardId, string currentMessageId, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultFragmentsSendHelp> RequestFragmentsSendHelp(string targetUser, string messageId, int count, int addExp, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultRemoveFragmentsHelp> RequestRemoveFragmentsHelp(string messageId, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildBossAddDamage> RequestGuildBossAddDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, long damage, int maxHp, int revision, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildBossUsersDamage> RequestGuildBossUsersDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, int revision, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildAddExp(int addExp, int maxExp, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarGodBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult> RequestGuildWarBattleEmpty(string warId, List<NetworkGuildWarAction> actions, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> RequestGuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultGetGuildLeaderboard> RequestGetGuildLeaderboard(int week, string guildShard, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionsUpdate(List<string> userIds, bool autoChampions, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionUpdatePosition(int deckPosition0, int deckPosition1, int deckPosition2, int deckPositionGod0, NetworkContext context)
		{
			throw null;
		}

		private UnityWebRequest CreateTimeRequest(NetworkContext networkContext)
		{
			throw null;
		}

		private UniTask SendWebRequest(UnityWebRequest webRequest, CancellationToken cancellationToken)
		{
			throw null;
		}

		public NetworkNakamaApi()
		{
			throw null;
		}

		private bool <UpdateLoadBalancerSession>b__38_0()
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaConfigsGetStartup : NetworkNakamaRequestNoContext<NetworkResultConfigsGetStartup>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaConfigsGetStartup <>4__this;

			public CancellationToken token;

			private SayKitNetworkConfig <settings>5__2;

			private int <count>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SendRequest>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaConfigsGetStartup <>4__this;

			public SayKitNetworkConfig settings;

			public CancellationToken token;

			private string <json>5__2;

			private UnityWebRequest <request>5__3;

			private UniTask<UnityWebRequest>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		private NetworkParametersBase Parameters
		{
			get
			{
				throw null;
			}
		}

		private LoadBalancerSession LoadBalancerSession
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}

		private UniTask SendRequest(SayKitNetworkConfig settings, CancellationToken token)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkNakamaContext : NetworkContext, IDisposable
	{
		private NakamaRealtimeSubsystem _realtimeSubsystem;

		private bool _isExpired;

		private bool _isExpiredRefresh;

		public IClient Client
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public INetworkRealtimeSubsystem RealtimeSubsystem
		{
			get
			{
				throw null;
			}
		}

		private NetworkNakamaTimeTracker TimeTracker
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ISession Session
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public override NetworkMode Mode
		{
			get
			{
				throw null;
			}
		}

		public string MailCursor
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public void OnUpdateSession(ISession session)
		{
			throw null;
		}

		public override void OnSessionExpired()
		{
			throw null;
		}

		public bool IsExpired(DateTime serverTime)
		{
			throw null;
		}

		public bool IsExpiredRefresh(DateTime serverTime)
		{
			throw null;
		}

		public NetworkNakamaContext(ConfigEnums.LoginProviderType type, string token, NetworkNakamaTimeTracker timeTracker, IClient client, ISession session, IApiAccount account, JObject pfLink, LoadBalancerSession loadBalancerSession)
		{
			throw null;
		}

		public override void TrackTime()
		{
			throw null;
		}

		public void Dispose()
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaCheckMail : NetworkNakamaRequest<NetworkMailResponse>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaCheckMail <>4__this;

			public CancellationToken token;

			private NetworkMailResponse <result>5__2;

			private int <limit>5__3;

			private float <time>5__4;

			private TaskAwaiter<IApiNotificationList> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaCheckMail(NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaDeleteMail : NetworkNakamaRequest<NetworkResultEmpty>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaDeleteMail <>4__this;

			public CancellationToken token;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private List<string> mailIds;

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaDeleteMail(List<string> mailIds, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkNakamaPlayer : NetworkPlayer
	{
		public NetworkNakamaPlayer(IApiAccount account, JObject pfLink)
		{
			throw null;
		}
	}
	public class NakamaRealtimeSubsystem : INetworkRealtimeSubsystem
	{
		[StructLayout((LayoutKind)3)]
		private struct <ConnectAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool isLocksGuilds;

			public NakamaRealtimeSubsystem <>4__this;

			public CancellationToken token;

			public int tryNumber;

			private UniTask.Awaiter <>u__1;

			private int <nextTryNumber>5__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <DisconnectAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NakamaRealtimeSubsystem <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly NetworkNakamaContext _context;

		private bool _isAnySetEnable;

		private bool _isEnable;

		private UniTask _connectTask;

		private UniTask _disconnectTask;

		public ISocket Socket
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsConnected
		{
			get
			{
				throw null;
			}
		}

		public NakamaRealtimeSubsystem(NetworkNakamaContext context)
		{
			throw null;
		}

		private void EnsureSocketExists()
		{
			throw null;
		}

		private void CreateCallbacks()
		{
			throw null;
		}

		public void Dispose()
		{
			throw null;
		}

		public void SetEnable(bool isEnable, bool isLocksGuilds)
		{
			throw null;
		}

		public void Connect(bool isLocksGuilds)
		{
			throw null;
		}

		public void Disconnect()
		{
			throw null;
		}

		private UniTask ConnectAsync(CancellationToken token, int tryNumber, bool isLocksGuilds)
		{
			throw null;
		}

		private UniTask DisconnectAsync(CancellationToken token)
		{
			throw null;
		}

		private void OnSocketConnected()
		{
			throw null;
		}

		private void OnSocketClosed()
		{
			throw null;
		}

		private void OnReceivedChannelMessage(IApiChannelMessage message)
		{
			throw null;
		}

		private void OnReceivedChannelPresence(IChannelPresenceEvent presence)
		{
			throw null;
		}

		private ISocket CreateSocket(bool alternativeWebSocket, int keepAlive, int sendTimeout, int maxMessageSize)
		{
			throw null;
		}

		private bool <ConnectAsync>b__18_0()
		{
			throw null;
		}

		private bool <ConnectAsync>b__18_1()
		{
			throw null;
		}

		private bool <DisconnectAsync>b__19_0()
		{
			throw null;
		}
	}
	internal abstract class NetworkNakamaRequest<TResult> : NetworkNakamaRequestNoContext<TResult> where TResult : INetworkResult
	{
		protected readonly NetworkNakamaContext context;

		protected NetworkNakamaRequest(NetworkNakamaContext context)
		{
			throw null;
		}
	}
	internal abstract class NetworkNakamaRequestNoContext<TResult> : NetworkRequestBase2<TResult> where TResult : INetworkResult
	{
		protected readonly ILogger logger;

		protected NetworkNakamaRequestNoContext()
		{
			throw null;
		}

		protected virtual void Retry(int retryNumber, Retry retryInfo)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestAccount : NetworkNakamaRequest<NetworkResultAccountInfo>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestAccount <>4__this;

			public CancellationToken token;

			private IClient <client>5__2;

			private ISession <session>5__3;

			private IApiAccount <account>5__4;

			private TaskAwaiter<IApiAccount> <>u__1;

			private UniTask<JObject>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestAccount(NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestAccountUpdate : NetworkNakamaRequest<NetworkResultEmpty>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestAccountUpdate <>4__this;

			public CancellationToken token;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly string _displayName;

		private readonly string _avatarUrl;

		private readonly string _langTag;

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestAccountUpdate(string displayName, string avatarUrl, string langTag, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestBackendLink : NetworkNakamaRequest<NetworkResultEmpty>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestBackendLink <>4__this;

			public CancellationToken token;

			private IClient <client>5__2;

			private ISession <session>5__3;

			private IApiAccount <account>5__4;

			private TaskAwaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private TaskAwaiter<IApiAccount> <>u__3;

			private UniTask<JObject>.Awaiter <>u__4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private string Id
		{
			get
			{
				throw null;
			}
		}

		private string Token
		{
			get
			{
				throw null;
			}
		}

		private bool Delete
		{
			get
			{
				throw null;
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestBackendLink(string id, string token, bool delete, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal class NetworkNakamaRequestJoinChat : NetworkNakamaRequest<NetworkResultJoinChat>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestJoinChat <>4__this;

			public CancellationToken token;

			private UniTask<IChannel>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly string _guildId;

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestJoinChat(string guildId, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestLink : NetworkNakamaRequest<NetworkResultEmpty>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestLink <>4__this;

			public CancellationToken token;

			private IClient <client>5__2;

			private ISession <session>5__3;

			private IApiAccount <account>5__4;

			private TaskAwaiter <>u__1;

			private TaskAwaiter<IApiAccount> <>u__2;

			private UniTask<JObject>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestLink(ConfigEnums.LoginProviderType type, string token, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestListChannelMessages : NetworkNakamaRequest<NetworkResultListChannelMessages>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestListChannelMessages <>4__this;

			public CancellationToken token;

			private TaskAwaiter<IApiChannelMessageList> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly string _channelId;

		private readonly int _limit;

		private readonly bool _forward;

		private readonly string _cursor;

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class NetworkNakamaRequestLogin : NetworkNakamaRequestNoContext<NetworkResultLogin>
	{
		[StructLayout((LayoutKind)3)]
		private struct <RequestAccount>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<IApiAccount> <>t__builder;

			public IClient client;

			public ISession session;

			public CancellationToken cancellationToken;

			private TaskAwaiter<IApiAccount> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestUpdateAccount>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public ISession session;

			public bool create;

			public IClient client;

			public string displayName;

			public string lang;

			public CancellationToken cancellationToken;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Send>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestLogin <>4__this;

			public CancellationToken token;

			private IClient <client>5__2;

			private ISession <session>5__3;

			private NetworkNakamaTimeTracker <timeTracker>5__4;

			private TaskAwaiter<ISession> <>u__1;

			private UniTask<(IApiAccount, JObject, bool)>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public LoadBalancerSession LoadBalancerSession
		{
			get
			{
				throw null;
			}
		}

		public bool CreateAccount
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestLogin(ConfigEnums.LoginProviderType type, string token, LoadBalancerSession loadBalancerSession, bool createAccount)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}

		private static UniTask<IApiAccount> RequestAccount(IClient client, ISession session, CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask<bool> RequestUpdateAccount(IClient client, ISession session, bool create, string displayName, string lang, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestProfileDelete : NetworkNakamaRequest<NetworkResultEmpty>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestProfileDelete <>4__this;

			public CancellationToken cancellationToken;

			private IClient <client>5__2;

			private ISession <session>5__3;

			private IApiAccount <account>5__4;

			private TaskAwaiter<IApiAccount> <>u__1;

			private TaskAwaiter <>u__2;

			private TaskAwaiter<IApiRpc> <>u__3;

			private IEnumerator<IApiAccountDevice> <>7__wrap4;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestProfileDelete(NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestRpc<TResult> : NetworkNakamaRequest<TResult> where TResult : NetworkBackendResult
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestRpc<TResult> <>4__this;

			public CancellationToken token;

			private SayKitNetworkConfig <settings>5__2;

			private bool <isSuccess>5__3;

			private IApiRpc <response>5__4;

			private TResult <result>5__5;

			private TaskAwaiter<IApiRpc> <>u__1;

			private string[] <split>5__6;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private NetworkParametersBase Parameters
		{
			get
			{
				throw null;
			}
		}

		private string RpcName
		{
			get
			{
				throw null;
			}
		}

		public override bool IsCheck
		{
			get
			{
				throw null;
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestRpc(string rpcName, NetworkParametersBase parameters, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}

		protected override void Retry(int retryNumber, Retry retryInfo)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestSubscriptions : NetworkNakamaRequest<NetworkResultSubscriptions>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestSubscriptions <>4__this;

			public CancellationToken token;

			private HashSet<string> <activeSubscriptions>5__2;

			private TaskAwaiter<IApiSubscriptionList> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestSubscriptions(NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal sealed class NetworkNakamaRequestUnlink : NetworkNakamaRequest<NetworkResultEmpty>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestUnlink <>4__this;

			public CancellationToken token;

			private IClient <client>5__2;

			private ISession <session>5__3;

			private IApiAccount <account>5__4;

			private TaskAwaiter <>u__1;

			private TaskAwaiter<IApiAccount> <>u__2;

			private UniTask<JObject>.Awaiter <>u__3;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
		}

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestUnlink(ConfigEnums.LoginProviderType type, string token, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	internal class NetworkNakamaRequestWriteChatMessage : NetworkNakamaRequest<NetworkResultWriteChatMessage>
	{
		[StructLayout((LayoutKind)3)]
		private struct <Send>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkNakamaRequestWriteChatMessage <>4__this;

			private TaskAwaiter<IChannelMessageAck> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly string _channelId;

		private readonly string _message;

		private readonly int _type;

		private readonly int _protocol;

		public override string AnalyticsName
		{
			get
			{
				throw null;
			}
		}

		public NetworkNakamaRequestWriteChatMessage(string channelId, string message, int type, int protocol, NetworkNakamaContext context)
		{
			throw null;
		}

		public override UniTask Send(CancellationToken token)
		{
			throw null;
		}
	}
	public struct AnalyticsExecutionTime
	{
		public string scheme;

		public string step;

		public float time;

		public string status;

		public AnalyticsExecutionTime(string scheme, string step, float time, string status)
		{
			throw null;
		}
	}
	public interface INetworkTimeTracker
	{
		void TrackTime(string scheme, string step, DateTime startTime, string status);
	}
	public class NetworkNakamaTimeTracker : INetworkTimeTracker
	{
		private readonly List<AnalyticsExecutionTime> analytics;

		public IReadOnlyList<AnalyticsExecutionTime> Analytics
		{
			get
			{
				throw null;
			}
		}

		public void TrackTime(string scheme, string step, DateTime startTime, string status)
		{
			throw null;
		}

		public void AnalyticsClear()
		{
			throw null;
		}

		public NetworkNakamaTimeTracker()
		{
			throw null;
		}
	}
	public static class NetworkNakamaUtils
	{
		[StructLayout((LayoutKind)3)]
		private struct <RequestPlayFabLink>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<JObject> <>t__builder;

			public ISession session;

			public IClient client;

			public CancellationToken cancellationToken;

			private string <key>5__2;

			private TaskAwaiter<IApiStorageObjects> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <WritePlayFabLink>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string id;

			public string token;

			public bool delete;

			public ISession session;

			public IClient client;

			public CancellationToken cancellationToken;

			private string <json>5__2;

			private string <key>5__3;

			private TaskAwaiter<IApiStorageObjectAcks> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string KEY_LINK_PF = "pf_link_{0}";

		internal static readonly Utf16PreparedFormat<string, string, string> FormatForHash;

		internal static readonly Utf16PreparedFormat<string, string> FormatSecure;

		internal static UniTask WritePlayFabLink(IClient client, ISession session, string id, string token, bool delete, CancellationToken cancellationToken)
		{
			throw null;
		}

		internal static UniTask<JObject> RequestPlayFabLink(IClient client, ISession session, CancellationToken cancellationToken)
		{
			throw null;
		}

		internal static Dictionary<string, string> CreateSessionVars(string token)
		{
			throw null;
		}

		internal static void UpdateParameters(NetworkParametersBase parametersBase, NetworkNakamaContext context = null)
		{
			throw null;
		}

		static NetworkNakamaUtils()
		{
			throw null;
		}
	}
}
