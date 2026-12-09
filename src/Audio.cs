using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Raylib_cs;

/// <summary>
/// Audio class, runs the audio system and manages music,
/// sound effects and voiceovers
/// </summary>
public static class Audio
{
    //Variables here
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

    // Public methods

    /// <summary>
    /// Initializes the audio system and loads the audio files
    /// </summary>
    /// <returns>Does not return anything</returns>
    public static void Initialize()
    {
        if (initialized)
            return;

        Raylib.SetTraceLogLevel(TraceLogLevel.None);
        Raylib.InitAudioDevice();

        if (!Raylib.IsAudioDeviceReady())
            return;

        // Creates a temporary directory for the audio files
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

        // Allows audio to run independently of the game
        audioThread = new Thread(UpdateAudio);
        audioThread.IsBackground = true;
        audioThread.Start();
    }

    /// <summary>
    /// Plays the background music
    /// </summary>
    /// <returns>Does not return anything</returns>
    public static void PlayMusic()
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            Raylib.PlayMusicStream(music);
        }
    }

    /// <summary>
    /// Plays the click sound effect
    /// </summary>
    /// <returns>Does not return anything</returns>
    public static void PlayClick()
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            Raylib.PlaySound(click);
        }
    }

    /// <summary>
    /// Stops the background music
    /// </summary>
    /// <returns>Does not return anything</returns>
    public static void StopMusic()
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            Raylib.StopMusicStream(music);
        }
    }

    /// <summary>
    /// Plays the selected voiceover and lowers the music volume
    /// </summary>
    /// <param name="fileName">The name of the voiceover file.</param>
    /// <returns>Does not return anything</returns>
    public static void PlayVoice(string fileName)
    {
        if (!initialized)
            return;

        lock (audioLock)
        {
            StopVoice();

            Assembly assembly = typeof(Audio).Assembly;

            // Checks if the voiceover file exists
            bool exists = assembly.GetManifestResourceNames()
                .Any(name => name.EndsWith(".voice." + fileName));

            if (!exists)
                return;

            voice = Raylib.LoadSound(ExtractAsset(fileName));

            if (!Raylib.IsSoundValid(voice))
                return;

            voiceLoaded = true;

            // Lowers the music volume during the voiceover
            Raylib.SetSoundVolume(voice, VoiceVolume);
            Raylib.SetMusicVolume(music, DuckedVolume);
            Raylib.PlaySound(voice);
        }
    }

    /// <summary>
    /// Stops the voiceover and restores the music volume
    /// </summary>
    /// <returns>Does not return anything</returns>
    public static void StopVoice()
    {
        if (!initialized)
            return;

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

    /// <summary>
    /// Checks if a voiceover is currently playing
    /// </summary>
    /// <returns>True if a voiceover is playing, false if not.</returns>
    public static bool IsVoicePlaying()
    {
        lock (audioLock)
        {
            return initialized && voiceLoaded
                && Raylib.IsSoundPlaying(voice);
        }
    }

    /// <summary>
    /// Shuts down the audio system and deletes the temporary files
    /// </summary>
    /// <returns>Does not return anything</returns>
    public static void Shutdown()
    {
        if (!initialized)
            return;

        // Stops the audio thread
        running = false;
        audioThread?.Join();
        StopVoice();

        // Unloads the audio files and closes the audio device
        Raylib.StopMusicStream(music);
        Raylib.UnloadMusicStream(music);
        Raylib.UnloadSound(click);
        Raylib.CloseAudioDevice();

        initialized = false;

        // Deletes the temporary audio directory
        if (temporaryDirectory != null)
        {
            Directory.Delete(temporaryDirectory, true);
        }
    }

    // Private methods

    /// <summary>
    /// Updates the music and checks if the voiceover has ended
    /// </summary>
    /// <returns>Does not return anything</returns>
    private static void UpdateAudio()
    {
        while (running)
        {
            lock (audioLock)
            {
                Raylib.UpdateMusicStream(music);

                // Restores the music volume when the voiceover ends
                if (voiceLoaded && !Raylib.IsSoundPlaying(voice))
                {
                    StopVoice();
                }
            }

            Thread.Sleep(10);
        }
    }

    /// <summary>
    /// Extracts an embedded audio file into the temporary directory
    /// </summary>
    /// <param name="fileName">The name of the audio file.</param>
    /// <returns>The path to the extracted audio file.</returns>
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
}
