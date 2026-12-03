# Speak Pad

Speak Pad is a Windows desktop text-to-speech portfolio demo built with WPF and .NET 10. It reads text aloud using voices installed on Windows.

## Features

- Enter text or open a text file to read aloud.
- Start, pause, resume, or stop speech.
- Choose an installed voice and adjust the speaking rate.
- Follow speech progress as words are highlighted.
- Collapse the editor for a compact view.

If the clipboard contains text when Speak Pad starts, the app loads it and starts reading it aloud.

## Requirements

- Windows x64 for the provided installer.
- .NET 10 Desktop Runtime (x64) for the framework-dependent application.
- At least one installed Windows speech voice.

Run the installer's `setup.exe` to install prerequisites and Speak Pad. Prerequisite installation has not been tested on a machine without the .NET 10 Desktop Runtime.

## Building from source

Open `Guumbo.SpeakPad\SpeakPad\Guumbo.SpeakPad.sln` in Visual Studio with the .NET desktop development workload and a .NET SDK that supports .NET 10. Build the solution or run the Speak Pad project. The solution includes the Guumbo.Controls and Guumbo.Generics projects. Building the installer also requires the Visual Studio Installer Projects extension.
