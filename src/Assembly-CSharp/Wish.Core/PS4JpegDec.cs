// PS4 native layer replaced by a managed no-op stand-in (desktop port).
namespace Wish.Core
{
	public class PS4JpegDec : object
	{
		public PS4JpegDec() { }
		public static int LoadModule()
		{
			return 0;
		}
		public static int UnloadModule()
		{
			return 0;
		}
		public static int Create(global::System.IntPtr param, global::System.IntPtr memoryAddress, uint memorySize, ref global::System.IntPtr handle)
		{
			handle = new global::System.IntPtr(1); return 0;
		}
		public static int Decode(global::System.IntPtr handle, global::System.IntPtr param, global::System.IntPtr imageInfo, byte[] jpegMemAddr, uint jpegMemSize, byte[] imageMemAddr, uint imageMemSize)
		{
			PortJpeg.Image img = PortJpeg.s_parsed;
			if (img == null || imageMemAddr == null) { return unchecked((int)0x80650001); }
			SceJpegDecDecodeParam p = (SceJpegDecDecodeParam)global::System.Runtime.InteropServices.Marshal.PtrToStructure(param, typeof(SceJpegDecDecodeParam));
			int n = img.width * img.height;
			byte[] s = img.rgbaTopDown;
			if (p.pixelFormat == 11) { if (imageMemAddr.Length < n) { return unchecked((int)0x80650001); } for (int i = 0; i < n; i++) { imageMemAddr[i] = (byte)((s[i * 4] * 77 + s[i * 4 + 1] * 150 + s[i * 4 + 2] * 29) >> 8); } return 0; }
			if (imageMemAddr.Length < n * 4) { return unchecked((int)0x80650001); }
			bool bgra = p.pixelFormat == 1;
			for (int i = 0; i < n; i++) { int o = i * 4; imageMemAddr[o] = s[o + (bgra ? 2 : 0)]; imageMemAddr[o + 1] = s[o + 1]; imageMemAddr[o + 2] = s[o + (bgra ? 0 : 2)]; imageMemAddr[o + 3] = (byte)(p.alphaValue == 0 ? 255 : p.alphaValue); }
			return 0;
		}
		public static int Delete(global::System.IntPtr handle)
		{
			return 0;
		}
		public static int ParseHeader(global::System.IntPtr param, global::System.IntPtr imageInfo, byte[] jpegMemAddr, uint jpegMemSize)
		{
			PortJpeg.s_parsed = PortJpeg.Decode(jpegMemAddr, (int)jpegMemSize);
			if (PortJpeg.s_parsed == null) { return unchecked((int)0x80650001); }
			SceJpegDecImageInfo info = default(SceJpegDecImageInfo);
			info.imageWidth = (uint)PortJpeg.s_parsed.width; info.imageHeight = (uint)PortJpeg.s_parsed.height;
			info.outputImageWidth = info.imageWidth; info.outputImageHeight = info.imageHeight;
			info.colorSpace = 1; info.componentNumber = 3; info.coefficientMemSize = 16; info.suitableCscAttribute = 1;
			global::System.Runtime.InteropServices.Marshal.StructureToPtr(info, imageInfo, false);
			return 0;
		}
		public static int QueryMemorySize(global::System.IntPtr param)
		{
			return 16;
		}
		public struct SceJpegDecCreateParam
		{
			public uint thisSize;
			public uint attribute;
			public uint maxImageWidth;
		}

		public struct SceJpegDecDecodeParam
		{
			public global::System.IntPtr jpegMemAddr;
			public global::System.IntPtr imageMemAddr;
			public global::System.IntPtr coefficientMemAddr;
			public uint jpegMemSize;
			public uint imageMemSize;
			public uint coefficientMemSize;
			public ushort decodeMode;
			public ushort downScale;
			public ushort pixelFormat;
			public ushort alphaValue;
			public uint imagePitch;
		}

		public struct SceJpegDecImageInfo
		{
			public uint imageWidth;
			public uint imageHeight;
			public ushort colorSpace;
			public ushort componentNumber;
			public byte componentId_0;
			public byte componentId_1;
			public byte componentId_2;
			public byte componentId_3;
			public byte samplingFactor_0;
			public byte samplingFactor_1;
			public byte samplingFactor_2;
			public byte samplingFactor_3;
			public uint coefficientMemSize;
			public uint suitableCscAttribute;
			public uint outputImageWidth;
			public uint outputImageHeight;
		}

		public struct SceJpegDecParseParam
		{
			public global::System.IntPtr jpegMemAddr;
			public uint jpegMemSize;
			public ushort decodeMode;
			public ushort downScale;
		}

		public enum SceJpegDecAttribute : int
		{
			SCE_JPEG_DEC_ATTRIBUTE_CSC_STD_SAMPLING = 1,
			SCE_JPEG_DEC_ATTRIBUTE_CSC_FULL_SAMPLING = 2,
		}

		public enum SceJpegDecDecodeMode : int
		{
			SCE_JPEG_DEC_DECODE_MODE_NORMAL = 0,
			SCE_JPEG_DEC_DECODE_MODE_MJPEG = 1,
		}

		public enum SceJpegDecColorSpace : int
		{
			SCE_JPEG_DEC_COLOR_SPACE_UNKNOWN = 0,
			SCE_JPEG_DEC_COLOR_SPACE_YCC = 1,
			SCE_JPEG_DEC_COLOR_SPACE_GRAYSCALE = 2,
		}

		public enum SceJpegDecPixelFormat : int
		{
			SCE_JPEG_DEC_PIXEL_FORMAT_R8G8B8A8 = 0,
			SCE_JPEG_DEC_PIXEL_FORMAT_B8G8R8A8 = 1,
			SCE_JPEG_DEC_PIXEL_FORMAT_Y8U8Y8V8 = 10,
			SCE_JPEG_DEC_PIXEL_FORMAT_Y8 = 11,
		}
	}
}
