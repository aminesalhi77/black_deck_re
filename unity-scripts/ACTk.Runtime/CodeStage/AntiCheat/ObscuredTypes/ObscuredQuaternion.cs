using System;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes;

[Serializable]
public struct ObscuredQuaternion : IObscuredType
{
	[Serializable]
	public struct RawEncryptedQuaternion
	{
		public int x;

		public int y;

		public int z;

		public int w;
	}

	private static readonly Quaternion Identity;

	[SerializeField]
	private int currentCryptoKey = 0;

	[SerializeField]
	private RawEncryptedQuaternion hiddenValue = default;

	[SerializeField]
	private bool inited = false;

	[SerializeField]
	private Quaternion fakeValue = default;

	[SerializeField]
	private bool fakeValueActive = false;

	private ObscuredQuaternion(Quaternion value)
	{
	}

	public ObscuredQuaternion(float x, float y, float z, float w)
	{
	}

	public static RawEncryptedQuaternion Encrypt(Quaternion value, int key)
	{
		return default;
	}

	public static RawEncryptedQuaternion Encrypt(float x, float y, float z, float w, int key)
	{
		return default;
	}

	public static Quaternion Decrypt(RawEncryptedQuaternion value, int key)
	{
		return default;
	}

	public static ObscuredQuaternion FromEncrypted(RawEncryptedQuaternion encrypted, int key)
	{
		return default;
	}

	public static int GenerateKey()
	{
		return 0;
	}

	private static bool CompareQuaternionsWithTolerance(Quaternion q1, Quaternion q2)
	{
		return false;
	}

	public RawEncryptedQuaternion GetEncrypted(out int key)
	{
		key = default;
		return default;
	}

	public void SetEncrypted(RawEncryptedQuaternion encrypted, int key)
	{
	}

	public Quaternion GetDecrypted()
	{
		return default;
	}

	public void RandomizeCryptoKey()
	{
	}

	private Quaternion InternalDecrypt()
	{
		return default;
	}

	public static implicit operator ObscuredQuaternion(Quaternion value)
	{
		return default;
	}

	public static implicit operator Quaternion(ObscuredQuaternion value)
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
	public static RawEncryptedQuaternion Encrypt(Quaternion value)
	{
		return default;
	}

	[Obsolete("Please use new Decrypt(value, key) API instead.", true)]
	public static Quaternion Decrypt(RawEncryptedQuaternion value)
	{
		return default;
	}

	[Obsolete("Please use new GetEncrypted(out key) API instead.", true)]
	public RawEncryptedQuaternion GetEncrypted()
	{
		return default;
	}

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", true)]
	public void SetEncrypted(RawEncryptedQuaternion encrypted)
	{
	}
}
