# QuickMath CLI Calculator

A powerful command-line calculator built with C# that supports basic arithmetic, scientific operations, expression parsing, and statistical analysis.

## Features

✨ **Basic Calculator**
- Addition, Subtraction, Multiplication, Division
- Power (^) and Modulus (%) operations

🔬 **Scientific Calculator**
- Square Root
- Trigonometric functions (Sin, Cos, Tan)

🧮 **Expression Parser**
- Evaluate complex expressions: `(5 + 3) * 2`
- Supports parentheses and operator precedence
- Uses Shunting Yard Algorithm

📊 **Statistics Mode**
- Mean, Median, Standard Deviation
- Min, Max, Range calculations
- Works with multiple numbers

📝 **History Management**
- Auto-saves all calculations
- View previous calculations with timestamps
- Clear history when needed

🎨 **Beautiful Console UI**
- Color-coded output
- Clean menu system
- Error handling with friendly messages

## Screenshots
```
╔════════════════════════════════════╗
║     Welcome to QuickMath CLI!     ║
║   Advanced Calculator & Stats     ║
╚════════════════════════════════════╝

┌─ MENU ─────────────────────────────┐
│ 1. Basic Calculator                │
│ 2. Scientific Calculator           │
│ 3. Expression Parser (5+3*2)       │
│ 4. Statistics Mode                 │
│ 5. View History                    │
│ 6. Clear History                   │
│ 7. Exit                            │
└────────────────────────────────────┘
```

## Installation

### Prerequisites
- .NET 8.0 SDK or later
- Windows, macOS, or Linux

### Steps

1. Clone the repository:
```bash
git clone https://github.com/gocool-vijayakumar/QuickMath.git
```

2. Navigate to the project folder:
```bash
cd QuickMath
```

3. Build the project:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run
```

## Usage Examples

### Basic Calculation
```
> 1
Enter first number: 10
Enter operation (+, -, *, /, ^, %): *
Enter second number: 5
✓ Result: 10 * 5 = 50
```

### Expression Parser
```
> 3
Expression: (10 + 5) * 2 - 8
✓ Result: (10 + 5) * 2 - 8 = 22
```

### Statistics
```
> 4
Enter numbers separated by commas: 10, 20, 30, 40, 50

=== Statistical Analysis ===
Count: 5
Mean: 30.00
Median: 30.00
Std Dev: 14.14
Min: 10
Max: 50
Range: 40
===========================
```

## Project Structure
```
QuickMath/
├── Calculator.cs          # Basic and scientific operations
├── ExpressionParser.cs    # Shunting Yard algorithm implementation
├── Statistics.cs          # Statistical calculations
├── HistoryManager.cs      # File I/O for calculation history
├── Program.cs             # Main entry point and UI
└── README.md             # This file
```

## Technologies Used

- **Language**: C# 12
- **Framework**: .NET 8.0
- **Algorithms**: Shunting Yard (Expression Parsing)
- **Data Structures**: Stack, List, Dictionary

## Contributing

Contributions are welcome! Here's how you can help:

### Good First Issues

Check out our [Issues](https://github.com/gocool-vijayakumar/QuickMath/issues) page for beginner-friendly tasks labeled `good first issue`.

### How to Contribute

1. Fork the repository
2. Create a new branch:
```bash
   git checkout -b feature/your-feature-name
```
3. Make your changes and commit:
```bash
   git commit -m "Add: your feature description"
```
4. Push to your fork:
```bash
   git push origin feature/your-feature-name
```
5. Open a Pull Request

### Code Style
- Use meaningful variable names
- Add comments for complex logic
- Follow C# naming conventions
- Test your changes before submitting

## Roadmap

- [ ] Add logarithm functions (log, ln)
- [ ] Currency converter
- [ ] Temperature converter (Celsius/Fahrenheit/Kelvin)
- [ ] Export history to CSV/JSON
- [ ] Unit tests with xUnit
- [ ] Matrix operations
- [ ] Graphing calculator (ASCII art)
- [ ] Support for variables (x = 5, y = x + 2)

## License

MIT License - feel free to use this project for learning!

## Author

Created by GOKUL V

## Acknowledgments

- Inspired by classic calculator applications
- Shunting Yard algorithm by Edsger Dijkstra
- Built as a learning project for open source contribution

---

⭐ If you found this helpful, please star the repository!