using System.Runtime.InteropServices;

namespace HelloWpf;

internal sealed class SafeGreetingHandle : SafeHandle
{
    public SafeGreetingHandle() : base(IntPtr.Zero, ownsHandle: true) { }
    public override bool IsInvalid => handle == IntPtr.Zero;
    public string Read() => Marshal.PtrToStringUTF8(handle)!;

    protected override bool ReleaseHandle()
    {
        NativeMethods.HelloFree(handle);
        return true;
    }
}

internal static partial class NativeMethods
{
    [LibraryImport("hello", EntryPoint = "hello", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial SafeGreetingHandle Hello(string name);

    [LibraryImport("hello", EntryPoint = "hello_free")]
    internal static partial void HelloFree(IntPtr greeting);
}