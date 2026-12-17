using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes;

[Serializable]
public struct ObscuredVector2 : IObscuredType
{
	[Serializable]
	public struct RawEncryptedVector2
	{
		public int x;

		public int y;
	}

	private static readonly Vector2 Zero;

	[SerializeField]
	private int currentCryptoKey = 0;

	[SerializeField]
	private RawEncryptedVector2 hiddenValue = default;

	[SerializeField]
	private bool inited = false;

	[SerializeField]
	private Vector2 fakeValue = default;

	[SerializeField]
	private bool fakeValueActive = false;

	public float x
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float y
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float this[int index]
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private ObscuredVector2(Vector2 value)
	{
	}

	public ObscuredVector2(float x, float y)
	{
	}

	public static RawEncryptedVector2 Encrypt(Vector2 value, int key)
	{
		return default;
	}

	public static RawEncryptedVector2 Encrypt(float x, float y, int key)
	{
		return default;
	}

	public static Vector2 Decrypt(RawEncryptedVector2 value, int key)
	{
		return default;
	}

	public static ObscuredVector2 FromEncrypted(RawEncryptedVector2 encrypted, int key)
	{
		return default;
	}

	public static int GenerateKey()
	{
		return 0;
	}

	private static bool CompareVectorsWithTolerance(Vector2 vector1, Vector2 vector2)
	{
		return false;
	}

	public RawEncryptedVector2 GetEncrypted(out int key)
	{
		key = default;
		return default;
	}

	public void SetEncrypted(RawEncryptedVector2 encrypted, int key)
	{
	}

	public Vector2 GetDecrypted()
	{
		return default;
	}

	public void RandomizeCryptoKey()
	{
	}

	private Vector2 InternalDecrypt()
	{
		return default;
	}

	public static implicit operator ObscuredVector2(Vector2 value)
	{
		return default;
	}

	public static implicit operator Vector2(ObscuredVector2 value)
	{
		return default;
	}

	public static implicit operator Vector3(ObscuredVector2 value)
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format)
	{
		return null;
	}

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey)
	{
	}

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey()
	{
	}

	[Obsolete("Please use new Encrypt(value, key) API instead.", true)]
	public static RawEncryptedVector2 Encrypt(Vector2 value)
	{
		return default;
	}

	[Obsolete("Please use new Decrypt(value, key) API instead.", true)]
	public static Vector2 Decrypt(RawEncryptedVector2 value)
	{
		return default;
	}

	[Obsolete("Please use new GetEncrypted(out key) API instead.", true)]
	public RawEncryptedVector2 GetEncrypted()
	{
		return default;
	}

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", true)]
	public void SetEncrypted(RawEncryptedVector2 encrypted)
	{
	}
}
