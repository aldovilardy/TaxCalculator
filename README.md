# TaxCalculator

A simple and intuitive income tax calculator built using the MVVM pattern and WPF style with AvaloniaUI.
This application provides a quick way to estimate your net pay after taxes, supporting multiple countries and income frequencies.

<img width="1082" height="752" alt="Windows image" src="https://github.com/user-attachments/assets/6a9d0580-6b86-4a9a-8ff9-234025f26c8f" />
<img width="1093" height="752" alt="Linux image" src="https://github.com/user-attachments/assets/a0b63a35-0767-4572-b469-d327061b956a" />

## Features

- **Multi-Country Support:** Calculate taxes for the USA, Canada, and Colombia.
- **Regional Calculations:** State- and province-specific tax calculations.
- **Flexible Income Input:** Enter your income as hourly, weekly, monthly, or annual.
- **Variable Pay Periods:** View your net pay across different pay periods (weekly, monthly, etc.).
- **Tax Breakdown:** See a detailed breakdown of deductions, including federal and regional taxes.
- **Responsive UI:** A responsive interface that adapts to different window sizes.

## How to Use

1. Clone this repository.
2. Open the `TaxCalculator.slnx` solution file in your preferred .NET IDE (e.g., Visual Studio or JetBrains Rider).
3. Build and run the `TaxCalculator` project.
4. Enter your gross income, select your country and region, and the calculator will display your net pay and tax breakdown.

## How to Build

This project is built with .NET and AvaloniaUI.

### Using an IDE

Open the `TaxCalculator.slnx` solution file in Visual Studio or JetBrains Rider, then use the built-in build and run tools.

### Using the Command Line

1. Install the .NET SDK.
2. Navigate to the root directory of the project.
3. Build the project:

   ```bash
   dotnet build
   ```


4.  To run the application, execute the following command:

    ```bash
    dotnet run --project TaxCalculator
    ```

## Technologies Used

*   [.NET](https://dotnet.microsoft.com/)
*   [AvaloniaUI](https://avaloniaui.net/)
*   [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm)

## Disclaimer

This tool provides estimates only and should not be considered financial or tax advice. Tax calculations may vary based on individual circumstances and local regulations.
