// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4JpegEnc : object
	{
		public PS4JpegEnc() { }
		public static int LoadModule()
		{
			return 0;
		}
		public static int UnloadModule()
		{
			return 0;
		}
		public static int Create(global::System.IntPtr memoryAddress, uint memorySize, ref global::System.IntPtr handle)
		{
			handle = new global::System.IntPtr(1); return 0;
		}
		public static int Delete(global::System.IntPtr handle)
		{
			return 0;
		}
		public static int Encode(global::System.IntPtr handle, global::System.IntPtr param, global::System.IntPtr outputInfo, byte[] imageMemAddr, byte[] jpegMemAddr, uint imageMemSize, uint jpegMemSize)
		{
			SceJpegEncEncodeParam p = (SceJpegEncEncodeParam)global::System.Runtime.InteropServices.Marshal.PtrToStructure(param, typeof(SceJpegEncEncodeParam));
			byte[] jpg = PortJpeg.Encode(imageMemAddr, (int)p.imageWidth, (int)p.imageHeight, p.pixelFormat, 75);
			if (jpg == null || jpg.Length > jpegMemSize || jpg.Length > jpegMemAddr.Length) { return unchecked((int)0x80650001); }
			global::System.Array.Copy(jpg, jpegMemAddr, jpg.Length);
			SceJpegEncOutputInfo oi = default(SceJpegEncOutputInfo);
			oi.dataSize = (uint)jpg.Length; oi.processedHeight = p.imageHeight;
			global::System.Runtime.InteropServices.Marshal.StructureToPtr(oi, outputInfo, false);
			return 0;
		}
		public static int QueryMemorySize()
		{
			return 16;
		}
		public enum SceJpegEncEncodeMode : int
		{
			SCE_JPEG_ENC_ENCODE_MODE_NORMAL = 0,
			SCE_JPEG_ENC_ENCODE_MODE_MJPEG = 1,
		}

		public enum SceJpegEncColorSpace : int
		{
			SCE_JPEG_ENC_COLOR_SPACE_YCC = 1,
			SCE_JPEG_ENC_COLOR_SPACE_GRAYSCALE = 2,
		}

		public enum SceJpegEncSamplingType : int
		{
			SCE_JPEG_ENC_SAMPLING_TYPE_FULL = 0,
			SCE_JPEG_ENC_SAMPLING_TYPE_422 = 1,
			SCE_JPEG_ENC_SAMPLING_TYPE_420 = 2,
		}

		public enum SceJpegEncPixelFormat : int
		{
			SCE_JPEG_ENC_PIXEL_FORMAT_R8G8B8A8 = 0,
			SCE_JPEG_ENC_PIXEL_FORMAT_B8G8R8A8 = 1,
			SCE_JPEG_ENC_PIXEL_FORMAT_Y8U8Y8V8 = 10,
			SCE_JPEG_ENC_PIXEL_FORMAT_Y8 = 11,
		}

		public struct SceJpegEncCreateParam
		{
			public uint thisSize;
			public uint attribute;
		}

		public struct SceJpegEncEncodeParam
		{
			public global::System.IntPtr imageMemAddr;
			public global::System.IntPtr jpegMemAddr;
			public uint imageMemSize;
			public uint jpegMemSize;
			public uint imageWidth;
			public uint imageHeight;
			public uint imagePitch;
			public ushort pixelFormat;
			public ushort encodeMode;
			public ushort colorSpace;
			public byte samplingType;
			public byte compressionRatio;
			public int restartInterval;
		}

		public struct SceJpegEncOutputInfo
		{
			public uint dataSize;
			public uint processedHeight;
		}
	}
}
