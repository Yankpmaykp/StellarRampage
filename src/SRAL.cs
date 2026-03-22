using System.Runtime.InteropServices;

namespace SRAL;

public enum SRAL_Engines
{
    SRAL_ENGINE_NONE = 0,
    SRAL_ENGINE_NVDA = 1 << 1,
    SRAL_ENGINE_JAWS = 1 << 2,
    SRAL_ENGINE_ZDSR = 1 << 3,
    SRAL_ENGINE_NARRATOR = 1 << 4,
    SRAL_ENGINE_UIA = 1 << 5,
    SRAL_ENGINE_SAPI = 1 << 6,
    SRAL_ENGINE_SPEECH_DISPATCHER = 1 << 7,
    SRAL_ENGINE_VOICE_OVER = 1 << 8,
    SRAL_ENGINE_AV_SPEECH = 1 << 9,
}

public enum SRAL_SupportedFeatures
{
    SRAL_SUPPORTS_SPEECH = 1 << 1,
    SRAL_SUPPORTS_BRAILLE = 1 << 2,
    SRAL_SUPPORTS_SPEECH_RATE = 1 << 3,
    SRAL_SUPPORTS_SPEECH_VOLUME = 1 << 4,
    SRAL_SUPPORTS_SELECT_VOICE = 1 << 5,
    SRAL_SUPPORTS_PAUSE_SPEECH = 1 << 6,
    SRAL_SUPPORTS_SSML = 1 << 7,
    SRAL_SUPPORTS_SPEAK_TO_MEMORY = 1 << 8,
    SRAL_SUPPORTS_SPELLING = 1 << 9,
}

public enum SRAL_EngineParams
{
    SRAL_PARAM_SPEECH_RATE,
    SRAL_PARAM_SPEECH_VOLUME,
    SRAL_PARAM_VOICE_INDEX,
    SRAL_PARAM_VOICE_PROPERTIES,
    SRAL_PARAM_VOICE_COUNT,
    SRAL_PARAM_SYMBOL_LEVEL,
    SRAL_PARAM_SAPI_TRIM_THRESHOLD,
    SRAL_PARAM_ENABLE_SPELLING,
    SRAL_PARAM_USE_CHARACTER_DESCRIPTIONS,
    SRAL_PARAM_NVDA_IS_CONTROL_EX,
}

public unsafe partial struct SRAL_VoiceInfo
{
    public int index;

    [NativeTypeName("const char *")]
    public sbyte* name;

    [NativeTypeName("const char *")]
    public sbyte* language;

    [NativeTypeName("const char *")]
    public sbyte* gender;

    [NativeTypeName("const char *")]
    public sbyte* vendor;
}

public static unsafe partial class Methods
{
    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void* SRAL_malloc([NativeTypeName("size_t")] nuint size);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SRAL_free(void* memory);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_Speak([NativeTypeName("const char *")] sbyte* text, [NativeTypeName("bool")] byte interrupt);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void* SRAL_SpeakToMemory([NativeTypeName("const char *")] sbyte* text, [NativeTypeName("uint64_t *")] ulong* buffer_size, int* channels, int* sample_rate, int* bits_per_sample);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_SpeakSsml([NativeTypeName("const char *")] sbyte* ssml, [NativeTypeName("bool")] byte interrupt);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_Braille([NativeTypeName("const char *")] sbyte* text);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_Output([NativeTypeName("const char *")] sbyte* text, [NativeTypeName("bool")] byte interrupt);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_StopSpeech();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_PauseSpeech();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_ResumeSpeech();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_IsSpeaking();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern int SRAL_GetCurrentEngine();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern int SRAL_GetEngineFeatures(int engine);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_SetEngineParameter(int engine, int param1, [NativeTypeName("const void *")] void* value);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_GetEngineParameter(int engine, int param1, void* value);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_Initialize(int engines_exclude);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SRAL_Uninitialize();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_SpeakEx(int engine, [NativeTypeName("const char *")] sbyte* text, [NativeTypeName("bool")] byte interrupt);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void* SRAL_SpeakToMemoryEx(int engine, [NativeTypeName("const char *")] sbyte* text, [NativeTypeName("uint64_t *")] ulong* buffer_size, int* channels, int* sample_rate, int* bits_per_sample);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_SpeakSsmlEx(int engine, [NativeTypeName("const char *")] sbyte* ssml, [NativeTypeName("bool")] byte interrupt);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_BrailleEx(int engine, [NativeTypeName("const char *")] sbyte* text);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_OutputEx(int engine, [NativeTypeName("const char *")] sbyte* text, [NativeTypeName("bool")] byte interrupt);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_StopSpeechEx(int engine);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_PauseSpeechEx(int engine);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_ResumeSpeechEx(int engine);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_IsSpeakingEx(int engine);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_IsInitialized();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SRAL_Delay(int time);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_RegisterKeyboardHooks();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern void SRAL_UnregisterKeyboardHooks();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern int SRAL_GetAvailableEngines();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern int SRAL_GetActiveEngines();

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("const char *")]
    public static extern sbyte* SRAL_GetEngineName(int engine);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    [return: NativeTypeName("bool")]
    public static extern byte SRAL_SetEnginesExclude(int engines_exclude);

    [DllImport("SRAL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    public static extern int SRAL_GetEnginesExclude();
}

