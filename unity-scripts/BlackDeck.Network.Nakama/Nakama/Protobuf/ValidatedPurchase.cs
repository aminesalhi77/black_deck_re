using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatedPurchase> Parser => null;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public string TransactionId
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public bool SeenBefore
	{
		get
		{
			return false;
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
	public ValidatedPurchase()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidatedPurchase(ValidatedPurchase other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ValidatedPurchase Clone()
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
	public bool Equals(ValidatedPurchase other)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ValidatedPurchase other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
	}
}
