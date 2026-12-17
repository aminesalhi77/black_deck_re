using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Api;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class HttpRule : IMessage<HttpRule>, IMessage, IEquatable<HttpRule>, IDeepCloneable<HttpRule>, IBufferMessage
{
	public enum PatternOneofCase
	{
		None = 0,
		Get = 2,
		Put = 3,
		Post = 4,
		Delete = 5,
		Patch = 6,
		Custom = 8
	}

	private static readonly MessageParser<HttpRule> _parser;

	private UnknownFieldSet _unknownFields;

	private string selector_;

	private string body_;

	private string responseBody_;

	private static readonly FieldCodec<HttpRule> _repeated_additionalBindings_codec;

	private readonly RepeatedField<HttpRule> additionalBindings_;

	private object pattern_;

	private PatternOneofCase patternCase_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HttpRule> Parser => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Selector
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
	public string Get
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
	public bool HasGet => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Put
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
	public bool HasPut => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Post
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
	public bool HasPost => false;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Delete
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
	public bool HasDelete => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string Patch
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
	public bool HasPatch => false;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CustomHttpPattern Custom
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
	public string Body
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
	public string ResponseBody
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
	public RepeatedField<HttpRule> AdditionalBindings => null;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PatternOneofCase PatternCase => PatternOneofCase.None;

	private MessageDescriptor pb_003A_003AGoogle_002EProtobuf_002EIMessage_002Eget_Descriptor()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HttpRule()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HttpRule(HttpRule other)
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HttpRule Clone()
	{
		return null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearGet()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearPut()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPost()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void ClearDelete()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatch()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPattern()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HttpRule other)
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HttpRule other)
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
