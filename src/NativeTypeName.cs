// Stub for the [NativeTypeName] attribute used in the SRAL P/Invoke bindings.
// The attribute is documentation-only metadata; it carries no runtime behaviour.
namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
internal sealed class NativeTypeNameAttribute : Attribute
{
    public NativeTypeNameAttribute(string name) { }
}
