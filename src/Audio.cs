using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Raylib_cs;

public static class Audio
{
    private static Music music;
    
    private static Sound click;
    private static Sound voice;
    private static bool voiceLoaded;
    private const float VoiceVolume = 1.0f;
    private const float DuckedVolume = 0.08f;


    private static bool initialized;
    private static volatile bool running;

    private static Thread? audioThread;
    private static string? temporaryDirectory;

    private static readonly object audioLock = new object();

    private const float MusicVolume = 0.25f;
    private const float ClickVolume = 0.50f;

    public static void Initialize()
    {
        if (initialized)
            return;

        Raylib.SetTraceLogLevel(TraceLogLevel.None);
        Raylib.InitAudioDevice();

        if (!Raylib.IsAudioDeviceReady())
            return;

        temporaryDirectory = Path.Combine(
            Path.GetTempPath(),
            "HealthGameHHS-" + Guid.NewGuid()
        );

        Directory.CreateDirectory(temporaryDirectory);

        music = Raylib.LoadMusicStream(
            ExtractAsset("music.mp3")
        );

        click = Raylib.LoadSound(
            ExtractAsset("click.ogg")
        );

        music.Looping = true;

        Raylib.SetMusicVolume(music, MusicVolume);
        Raylib.SetSoundVolume(click, ClickVolume);

        initialized = true;
        running = true;

        audioThread = new Thread(UpdateAudio);
        audioThread.IsBackground = true;
        audioThread.Start();
    }

    public static void PlayMusic()
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            Raylib.PlayMusicStream(music);
        }
    }

    public static void PlayClick()
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            Raylib.PlaySound(click);
        }
    }

    public static void StopMusic()
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            Raylib.StopMusicStream(music);
        }
    }

    
    public static void PlayVoice(string fileName)
    {
        if (!initialized) return;

        lock (audioLock)
        {
            StopVoice();

            Assembly assembly = typeof(Audio).Assembly;

            bool exists = assembly.GetManifestResourceNames()
                .Any(name => name.EndsWith(".voice." + fileName));

            if (!exists) return;

            voice = Raylib.LoadSound(ExtractAsset(fileName));

            if (!Raylib.IsSoundValid(voice)) return;

            voiceLoaded = true;

            Raylib.SetSoundVolume(voice, VoiceVolume);
            Raylib.SetMusicVolume(music, DuckedVolume);
            Raylib.PlaySound(voice);
        }
    }

    public static void StopVoice()
    {
        if (!initialized) return;

        lock (audioLock)
        {
            if (voiceLoaded)
            {
                Raylib.StopSound(voice);
                Raylib.UnloadSound(voice);
                voiceLoaded = false;
            }

            Raylib.SetMusicVolume(music, MusicVolume);
        }
    }

    public static bool IsVoicePlaying()
    {
        lock (audioLock)
        {
            return initialized && voiceLoaded
                && Raylib.IsSoundPlaying(voice);
        }
    }

    private static void UpdateAudio()
    {
        while (running)
        {
            lock (audioLock)
            {
                
                Raylib.UpdateMusicStream(music);

                if (voiceLoaded && !Raylib.IsSoundPlaying(voice))
                {
                    StopVoice();
                }

            }

            Thread.Sleep(10);
        }
    }

    private static string ExtractAsset(string fileName)
    {
        Assembly assembly = typeof(Audio).Assembly;

        string resourceName = assembly
            .GetManifestResourceNames()
            .Single(name => name.EndsWith("." + fileName));

        using Stream input =
            assembly.GetManifestResourceStream(resourceName)!;

        string outputPath = Path.Combine(
            temporaryDirectory!, fileName
        );

        using FileStream output = File.Create(outputPath);
        input.CopyTo(output);

        return outputPath;
    }

    public static void Shutdown()
    {
        if (!initialized)
            return;

        running = false;
        audioThread?.Join();
        StopVoice();

        Raylib.StopMusicStream(music);
        Raylib.UnloadMusicStream(music);
        Raylib.UnloadSound(click);
        Raylib.CloseAudioDevice();

        initialized = false;

        if (temporaryDirectory != null)
        {
            Directory.Delete(temporaryDirectory, true);
        }
    }
}
