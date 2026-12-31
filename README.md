# Unit Converter Application

A simple, menu-driven **C# Console Application** built on **.NET 8.0** for converting common length, weight, and distance units with input validation.

## Features

- **Length Conversions**
  - Metre ↔ Centimetre
  - Metre ↔ Kilometre
- **Weight Conversions**
  - Kilogram ↔ Gram
  - Kilogram ↔ Pound
- **Distance Conversions**
  - Kilometre ↔ Mile
- **Menu-Driven Navigation** — Clear interactive console menu with loop until exit.
- **Input Validation** — Safely handles invalid menu options, negative numbers, non-numeric inputs, `NaN`, and infinity values.
- **Formatted Output** — Displays results neatly up to 4 decimal places using invariant culture parsing.

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Project Structure

```text
UnitConverterApplication/
├── Program.cs                        # Main application logic and conversion menus
├── UnitConverterApplication.csproj   # .NET 8.0 project configuration
├── README.txt                        # Original plain-text notes
├── README.md                         # Project documentation
└── .gitignore                        # Git ignore rules for .NET builds
```

## Getting Started

1. Clone this repository:
   ```bash
   git clone https://github.com/Ayanansari84/UnitConverter.git
   ```
2. Navigate into the project directory:
   ```bash
   cd UnitConverter
   ```
3. Run the application:
   ```bash
   dotnet run
   ```

## Sample Menu

```text
====================================
       UNIT CONVERTER APPLICATION
====================================
1. Length conversion
2. Weight conversion
3. Distance conversion (km and miles)
4. Exit

Choose an option:
```

## Conversion Factors Used

| Category | Conversion | Factor |
| --- | --- | --- |
| Length | Metre → Centimetre | `× 100` |
| Length | Centimetre → Metre | `× 0.01` |
| Length | Metre → Kilometre | `× 0.001` |
| Length | Kilometre → Metre | `× 1000` |
| Weight | Kilogram → Gram | `× 1000` |
| Weight | Gram → Kilogram | `× 0.001` |
| Weight | Kilogram → Pound | `× 2.20462262` |
| Weight | Pound → Kilogram | `÷ 2.20462262` |
| Distance | Kilometre → Mile | `× 0.621371` |
| Distance | Mile → Kilometre | `× 1.609344` |

## Author

- **Ayan Ansari** — [@Ayanansari84](https://github.com/Ayanansari84)
