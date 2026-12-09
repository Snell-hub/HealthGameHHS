# HealthGameHHS
This game is an interactive, text-based educational experience which explores the effects of substance abuse on academic achievement and employment performance.

Developed as a high school health education PSA.
## Overview
Players navigate a series of decisions involving school, employment, social pressure, and substance use. Each decision affects four player statistics:

Focus

Grade point average (GPA)

Job performance

Substance dependence

Player statistics influence available choices, conditional events, and eventual outcomes.

The game emphasizes the consequences of substance misuse while highlighting the importance of seeking support and recovery.

## Educational References

The educational facts presented throughout the game
are based on the following sources:

1. Bugbee, B. A., Beck, K. H., Fryer, C. S., & Arria, A. M. (2019).
   [Substance Use, Academic Performance, and Academic Engagement Among High School Seniors](https://doi.org/10.1111/josh.12723).
   *Journal of School Health, 89*(2), 145–156.

2. National Safety Council.
   [Substance Use](https://www.nsc.org/workplace/workplace-wellbeing-hub/risk-based-education-resources/substance-use).

3. U.S. Drug Enforcement Administration.
   [How Does Drug Use Affect Your High School Grades?](https://www.justthinktwice.gov/how-does-drug-use-affect-your-high-school-grades).
   *Just Think Twice*.

4. Sugue, M. (2024).
   [The Relationship Between Substance Abuse and Academic Performance](https://www.addictiongroup.org/resources/academic-performance-statistics/).
   *Addiction Group*.

### Educational Disclaimer

Although the educational facts are based on published
research and educational resources, the game's statistics,
scenarios, consequences, and dependence mechanics are
fictional and simplified for educational purposes.
They are not intended to provide medical advice or
predict individual outcomes.
## Technical Details

| Component | Specification |
|-----------|---------------|
| Language | C# |
| Framework | .NET 10 |
| Audio | Raylib-cs |
| Interface | Console (CLI) |
| Architecture | x86-64 |
| Target platforms | Windows, Linux |
| License | The Unlicense |

### Requirements

- .NET 10 SDK
- Git
- Windows or Linux
- Compatible audio device (optional)

### Compilation

```sh
git clone https://github.com/Snell-hub/HealthGameHHS.git
cd HealthGameHHS/src
dotnet restore
dotnet build -c Release
```

### Running

```sh
dotnet run -c Release
```

To run without audio:

```sh
dotnet run -c Release -- --mute
```

To display help:

```sh
dotnet run -c Release -- --help
```

## Credits

- **Creator and developer:** D. Snell
- **AI development assistance:** ChatGPT (OpenAI), used for programming, debugging, interface development, and documentation.
- **Background music:** "Emotional Piano" by triangelx (CC0 1.0).
- **Audio library:** Raylib and Raylib-cs.
- **Application icon:** [Health Icons](https://healthicons.org/licenses), licensed under CC0 1.0 Universal.
- **UI sound effects:** [Kenney — UI Audio](https://kenney.nl/assets/ui-audio), licensed under CC0 1.0 Universal.

Additional asset licensing information is available in
[src/assets/LICENSES.txt](src/assets/LICENSES.txt).

## License

The original source code is licensed under the
The Unlicense.

Third-party assets and dependencies retain their respective licenses.

## Disclaimer

This software is intended for educational purposes.
Gameplay statistics are fictional abstractions and do not
represent clinical measurements or individual predictions.

## Support Resources

- SAMHSA National Helpline: 1-800-662-4357
- [FindTreatment.gov](https://findtreatment.gov)

![License](https://img.shields.io/badge/license-Unlicense-blue)
![Language](https://img.shields.io/badge/language-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/status-in_development-orange)
