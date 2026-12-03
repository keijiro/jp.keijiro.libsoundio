// libsoundio C# thin wrapper class library
// https://github.com/keijiro/jp.keijiro.libsoundio

namespace SoundIO
{
    static class Unsafe
    {
        public unsafe static ref T AsRef<T>(void* p) where T : struct
          => ref Unity.Collections.LowLevel.Unsafe.UnsafeUtility.AsRef<T>(p);
    }
}
