# SftDate/NET Samples

C# and VB.NET sample projects for **SftDate/NET 3.0**, Windows Forms date, time and range fields and a month calendar for .NET 10 and the .NET Framework.

![The SftDate/NET DemoSample](images/sftdate-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftDate%20NET%203%200?ProductId=3137)** · **[Documentation](https://softelvdm.com/Documentation/SftDate%20NET%203%200)**

## What SftDate/NET does

- `SftDate`, a field for a date, a time, a date and time or a range of dates, with a dropdown calendar and time selection
- `SftCalendar`, a calendar showing one or more months, with month, year, decade and century views
- Together they cover all functions of the Windows Forms DateTimePicker and MonthCalendar controls
- Empty fields with a placeholder text, an optional check box and a Clear button
- Free-form typing parsed in the culture, and a text parsing event for input such as "+7" for a week from today
- Week numbers according to ISO 8601 or the culture, and special dates such as holidays in bold, in their own colors, with images and tooltips
- Any culture and its calendar system, including the Japanese, Thai Buddhist, Hijri, Hebrew and Persian calendars
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI, right-to-left layouts, and UI Automation for screen readers
- .NET 10 (or later), with `DateOnly` and `TimeOnly` values, and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftDate/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | Fields of every kind and a calendar, with options that change their culture and calendar system, format, buttons, months, week numbers, special dates and other properties |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events of the fields and the calendar, with a validating and a text parsing event handler |

The documentation's [Samples](https://softelvdm.com/Documentation/SftDate%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftDate/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftDate%20NET%203%200?ProductId=3137); the free trial works. Setup installs the controls in `C:\Program Files (x86)\Softelvdm\SftDate NET 3.0\Bin`, where the sample projects look for them.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the controls are installed in another folder, set the `SftDateNETBin` environment variable to their `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftDateNET` NuGet package that Setup installs, as described in [Using SftDate/NET with .NET 10](https://softelvdm.com/Documentation/SftDate%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftDate/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftDate/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
