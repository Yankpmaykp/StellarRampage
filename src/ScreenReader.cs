using System.Text;
using SRAL;

namespace StellarRampage;

/// <summary>
/// Static wrapper around the SRAL accessibility library.
/// All on-screen text must also be passed through this class.
/// </summary>
public static class ScreenReader
{
    private static bool _initialized = false;

    public static void Initialize()
    {
        if (_initialized) return;
        Methods.SRAL_Initialize(0);
        _initialized = true;
    }

    public static void Uninitialize()
    {
        if (!_initialized) return;
        Methods.SRAL_Uninitialize();
        _initialized = false;
    }

    /// <summary>
    /// Speaks and brailles the given text.
    /// </summary>
    /// <param name="text">Text to read aloud.</param>
    /// <param name="interrupt">If true, interrupts any currently spoken text.</param>
    public static unsafe void Speak(string text, bool interrupt = true)
    {
        if (!_initialized || string.IsNullOrEmpty(text)) return;
        byte[] bytes = Encoding.UTF8.GetBytes(text + "\0");
        fixed (byte* ptr = bytes)
            Methods.SRAL_Output((sbyte*)ptr, interrupt ? (byte)1 : (byte)0);
    }

    public static void StopSpeech()
    {
        if (!_initialized) return;
        Methods.SRAL_StopSpeech();
    }

    public static bool IsSpeaking()
    {
        if (!_initialized) return false;
        return Methods.SRAL_IsSpeaking() != 0;
    }
}
