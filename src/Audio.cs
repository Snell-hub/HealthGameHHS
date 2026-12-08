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

    private static void UpdateAudio()
    {
        while (running)
        {
            lock (audioLock)
            {
                Raylib.UpdateMusicStream(music);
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
