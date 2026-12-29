using System;
using System.Runtime.InteropServices;

namespace WinThumbsPreloader
{
    //Preloads thumbnails one at a time. The thumbnail cache object belongs to the thread that calls Preload,
    //so an instance must be used and disposed on that same thread.
    class ThumbnailPreloader : IThumbnailWorker
    {
        private const uint ThumbnailSize = 128;
        private static readonly Guid shellItemInterfaceId = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
        private static readonly Guid localThumbnailCacheClassId = new Guid("50ef4544-ac9f-4a8e-b21b-8a26180db13f");

        private readonly WTS_FLAGS extractionFlags;
        private IThumbnailCache thumbnailCache;

        //forceExtraction reads the source file even when the thumbnail is already in the cache
        public ThumbnailPreloader(bool forceExtraction = false)
        {
            extractionFlags = WTS_FLAGS.WTS_EXTRACTINPROC;
            if (forceExtraction) extractionFlags |= WTS_FLAGS.WTS_FORCEEXTRACTION;
        }

        public static bool PreloadThumbnail(string filePath, bool forceExtraction = false)
        {
            using (ThumbnailPreloader thumbnailPreloader = new ThumbnailPreloader(forceExtraction))
            {
                return thumbnailPreloader.Preload(filePath);
            }
        }

        //Returns false when Windows cannot create a thumbnail for the file
        public bool Preload(string filePath)
        {
            IShellItem shellItem = null;
            ISharedBitmap thumbnailBitmap = null;
            WTS_CACHEFLAGS cacheFlags;
            WTS_THUMBNAILID thumbnailId;
            try
            {
                if (thumbnailCache == null)
                {
                    thumbnailCache = (IThumbnailCache)Activator.CreateInstance(Type.GetTypeFromCLSID(localThumbnailCacheClassId));
                }
                SHCreateItemFromParsingName(filePath, IntPtr.Zero, shellItemInterfaceId, out shellItem);
                thumbnailCache.GetThumbnail(shellItem, ThumbnailSize, extractionFlags, out thumbnailBitmap, out cacheFlags, out thumbnailId);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                if (thumbnailBitmap != null) Marshal.ReleaseComObject(thumbnailBitmap);
                if (shellItem != null) Marshal.ReleaseComObject(shellItem);
            }
        }

        public void Dispose()
        {
            if (thumbnailCache != null) Marshal.ReleaseComObject(thumbnailCache);
            thumbnailCache = null;
        }

        //Import native functions
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern void SHCreateItemFromParsingName(
            [In][MarshalAs(UnmanagedType.LPWStr)] string pszPath,
            [In] IntPtr pbc,
            [In][MarshalAs(UnmanagedType.LPStruct)] Guid riid,
            [Out][MarshalAs(UnmanagedType.Interface, IidParameterIndex = 2)] out IShellItem ppv);

        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("F676C15D-596A-4ce2-8234-33996F445DB1")]
        interface IThumbnailCache
        {
            uint GetThumbnail(
                [In] IShellItem pShellItem,
                [In] uint cxyRequestedThumbSize,
                [In] WTS_FLAGS flags /*default:  WTS_FLAGS.WTS_EXTRACT*/,
                [Out][MarshalAs(UnmanagedType.Interface)] out ISharedBitmap ppvThumb,
                [Out] out WTS_CACHEFLAGS pOutFlags,
                [Out] out WTS_THUMBNAILID pThumbnailID
            );

            void GetThumbnailByID(
                [In, MarshalAs(UnmanagedType.Struct)] WTS_THUMBNAILID thumbnailID,
                [In] uint cxyRequestedThumbSize,
                [Out][MarshalAs(UnmanagedType.Interface)] out ISharedBitmap ppvThumb,
                [Out] out WTS_CACHEFLAGS pOutFlags
            );
        }

        [Flags]
        enum WTS_FLAGS : uint
        {
            WTS_EXTRACT = 0x00000000,
            WTS_INCACHEONLY = 0x00000001,
            WTS_FASTEXTRACT = 0x00000002,
            WTS_FORCEEXTRACTION = 0x00000004,
            WTS_SLOWRECLAIM = 0x00000008,
            WTS_EXTRACTDONOTCACHE = 0x00000020,
            WTS_SCALETOREQUESTEDSIZE = 0x00000040,
            WTS_SKIPFASTEXTRACT = 0x00000080,
            WTS_EXTRACTINPROC = 0x00000100
        }

        [Flags]
        enum WTS_CACHEFLAGS : uint
        {
            WTS_DEFAULT = 0x00000000,
            WTS_LOWQUALITY = 0x00000001,
            WTS_CACHED = 0x00000002
        }

        [StructLayout(LayoutKind.Sequential, Size = 16), Serializable]
        struct WTS_THUMBNAILID
        {
            [MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 16)]
            byte[] rgbKey;
        }

        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
        public interface IShellItem
        {
            void BindToHandler(IntPtr pbc,
                [MarshalAs(UnmanagedType.LPStruct)]Guid bhid,
                [MarshalAs(UnmanagedType.LPStruct)]Guid riid,
                out IntPtr ppv);

            void GetParent(out IShellItem ppsi);

            void GetDisplayName(SIGDN sigdnName, out IntPtr ppszName);

            void GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);

            void Compare(IShellItem psi, uint hint, out int piOrder);
        };

        public enum SIGDN : uint
        {
            NORMALDISPLAY = 0,
            PARENTRELATIVEPARSING = 0x80018001,
            PARENTRELATIVEFORADDRESSBAR = 0x8001c001,
            DESKTOPABSOLUTEPARSING = 0x80028000,
            PARENTRELATIVEEDITING = 0x80031001,
            DESKTOPABSOLUTEEDITING = 0x8004c000,
            FILESYSPATH = 0x80058000,
            URL = 0x80068000
        }

        [ComImportAttribute()]
        [GuidAttribute("091162a4-bc96-411f-aae8-c5122cd03363")]
        [InterfaceTypeAttribute(ComInterfaceType.InterfaceIsIUnknown)]
        public interface ISharedBitmap
        {
            uint Detach(
                [Out] out IntPtr phbm
            );

            uint GetFormat(
                [Out]  out WTS_ALPHATYPE pat
            );

            uint GetSharedBitmap(
                [Out] out IntPtr phbm
            );

            uint GetSize(
                [Out, MarshalAs(UnmanagedType.Struct)] out SIZE pSize
            );

            uint InitializeBitmap(
                [In]  IntPtr hbm,
                [In]  WTS_ALPHATYPE wtsAT
            );
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;

            public SIZE(int cx, int cy)
            {
                this.cx = cx;
                this.cy = cy;
            }
        }

        public enum WTS_ALPHATYPE : uint
        {
            WTSAT_UNKNOWN = 0,
            WTSAT_RGB = 1,
            WTSAT_ARGB = 2
        }
    }
}