using System.IO;

namespace Spine;

public class SkeletonBinary : SkeletonLoader
{
	internal class Vertices
	{
		public int[] bones;

		public float[] vertices;
	}

	internal class SkeletonInput
	{
		private byte[] chars;

		private byte[] bytesBigEndian;

		internal string[] strings;

		private Stream input;

		public SkeletonInput(Stream input)
		{
		}

		public int Read()
		{
			return 0;
		}

		public byte ReadByte()
		{
			return 0;
		}

		public sbyte ReadSByte()
		{
			return 0;
		}

		public bool ReadBoolean()
		{
			return false;
		}

		public float ReadFloat()
		{
			return 0f;
		}

		public int ReadInt()
		{
			return 0;
		}

		public long ReadLong()
		{
			return 0L;
		}

		public int ReadInt(bool optimizePositive)
		{
			return 0;
		}

		public string ReadString()
		{
			return null;
		}

		public string ReadStringRef()
		{
			return null;
		}

		public void ReadFully(byte[] buffer, int offset, int length)
		{
		}
	}

	public static readonly TransformMode[] TransformModeValues;

	public SkeletonBinary(AttachmentLoader attachmentLoader)
		: base(null)
	{
	}

	public SkeletonData ReadSkeletonData(Stream file)
	{
		return null;
	}

	private Skin ReadSkin(SkeletonInput input, SkeletonData skeletonData, bool defaultSkin, bool nonessential)
	{
		return null;
	}

	private Attachment ReadAttachment(SkeletonInput input, SkeletonData skeletonData, Skin skin, int slotIndex, string attachmentName, bool nonessential)
	{
		return null;
	}

	private Sequence ReadSequence(SkeletonInput input)
	{
		return null;
	}

	private Vertices ReadVertices(SkeletonInput input, int vertexCount)
	{
		return null;
	}

	private float[] ReadFloatArray(SkeletonInput input, int n, float scale)
	{
		return null;
	}

	private int[] ReadShortArray(SkeletonInput input)
	{
		return null;
	}

	private Animation ReadAnimation(string name, SkeletonInput input, SkeletonData skeletonData)
	{
		return null;
	}

	private Timeline ReadTimeline(SkeletonInput input, CurveTimeline1 timeline, float scale)
	{
		return null;
	}

	private Timeline ReadTimeline(SkeletonInput input, CurveTimeline2 timeline, float scale)
	{
		return null;
	}

	private void SetBezier(SkeletonInput input, CurveTimeline timeline, int bezier, int frame, int value, float time1, float time2, float value1, float value2, float scale)
	{
	}
}
