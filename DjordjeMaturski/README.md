# DjordjeMaturski

## Overview

DjordjeMaturski is a Windows Forms application built in C# as a school project about classical cryptography. It provides a simple desktop interface for experimenting with several encryption and decryption methods.

## Features

- Columnar transposition cipher
- Vigenere cipher
- One-Time Pad
- Hill cipher
- Caesar cipher
- Text input, key input, encryption and decryption output fields

## Requirements

- Windows operating system
- .NET Core 3.1 SDK
- Visual Studio 2019 or newer, or any compatible C# IDE with Windows Forms support

## How to Run

1. Open the solution file `DjordjeMaturski.sln` in Visual Studio.
2. Restore the NuGet dependencies if Visual Studio prompts you to do so.
3. Build and run the project.

You can also run it from the command line with:

```bash
dotnet run --project DjordjeMaturski.csproj
```

## Project Structure

- `Program.cs` - application entry point
- `Form1.cs` - main application logic and cipher implementations
- `Form1.Designer.cs` - WinForms designer code
- `Form1.resx` - form resources
- `Properties/Resources.resx` - embedded project resources

## Notes

- The application is designed for educational use and demonstrating how classical ciphers work.
- The UI text is in Serbian, while this README is provided in English for GitHub upload.