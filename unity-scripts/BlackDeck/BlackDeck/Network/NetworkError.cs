using System;
using JetBrains.Annotations;
using Nakama;

namespace BlackDeck.Network;

public class NetworkError : IError
{
	private readonly string userReadableMessageKey;

	protected const string EMPTY_DESCRIPTION = "";

	public string UserReadableMessage => null;

	public string Message { get; }

	public string Description { get; }

	public override string ToString()
	{
		return null;
	}

	protected NetworkError(string message, string description, string userReadableMessageKey = null)
	{
	}

	public static NetworkError ConstructFrom(string message, string description)
	{
		return null;
	}

	public static NetworkError ConstructFrom(string message, string description, bool isFatal)
	{
		return null;
	}

	public static NetworkError ConstructFrom([NotNull] Exception e, string addDescription = "", ISession session = null)
	{
		return null;
	}

	public static NetworkError HttpCodeToError(int httpCode, int grpcStatusCode, string addDescription, ISession? session = null)
	{
		return null;
	}

	public static NetworkError ConstructFrom(NetworkCode networkCode, string description = "")
	{
		return null;
	}
}
