using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatedSubscription> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string UserId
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
	public string ProductId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OriginalTransactionId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StoreProvider Store
	{
		get
		{
			return StoreProvider.AppleAppStore;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp PurchaseTime
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp CreateTime
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp UpdateTime
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StoreEnvironment Environment
	{
		get
		{
			return StoreEnvironment.Unknown;
		}
		set
		{
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Timestamp ExpiryTime
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp RefundTime
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProviderResponse
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProviderNotification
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
	public bool Active
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	string IApiValidatedSubscription.CreateTime => null;

	string IApiValidatedSubscription.UpdateTime => null;

	string IApiValidatedSubscription.ExpiryTime => null;

	string IApiValidatedSubscription.PurchaseTime => null;

	string IApiValidatedSubscription.RefundTime => null;

	ApiStoreEnvironment IApiValidatedSubscription.Environment => ApiStoreEnvironment.UNKNOWN;

	ApiStoreProvider IApiValidatedSubscription.Store => ApiStoreProvider.APPLE_APP_STORE;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatedSubscription()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidatedSubscription(ValidatedSubscription other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidatedSubscription Clone()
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
	public bool Equals(ValidatedSubscription other)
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
	public void MergeFrom(ValidatedSubscription other)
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
