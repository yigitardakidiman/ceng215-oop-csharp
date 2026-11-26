# Lab - 25.11.2026 (CENG 215 Lab Week 5) 🧪

This folder contains the 6 C# console applications assigned in the CENG 215 lab session on **25.11.2026** (Lab Week 5 / Course Week 9: *Methods (Functions) in C#*). Each question is implemented as an independent .NET 10.0 console project grouped under a single solution (`Lab_25_11_2026.slnx`), alongside standalone `.cs` files ready for LMS submission.

---

## 📂 Projects & Questions

| Question | Project / File | Method Type | Description |
| :---: | :--- | :--- | :--- |
| **Q1** | [Q1_WelcomeMessage](./Q1_WelcomeMessage/Program.cs) / [Q1.cs](./Q1.cs) | Type 1 (`void`, no params) | Defines `ShowWelcome()`, reads the user's name inside the method, and displays a personalized welcome message. |
| **Q2** | [Q2_PrintEvenNumbers](./Q2_PrintEvenNumbers/Program.cs) / [Q2.cs](./Q2.cs) | Type 2 (`void`, with params) | Reads a positive integer $N$ in `Main()` and calls `PrintEvenNumbers(int n)` to print all even numbers from $2$ to $N$. |
| **Q3** | [Q3_ReadValidGrade](./Q3_ReadValidGrade/Program.cs) / [Q3.cs](./Q3.cs) | Type 3 (returns `int`, no params) | Defines `ReadGrade()` using a `while` loop to validate an integer grade between `0` and `100` inclusive, returning it to `Main()`. |
| **Q4** | [Q4_RectangleCalculator](./Q4_RectangleCalculator/Program.cs) / [Q4.cs](./Q4.cs) | Type 4 (returns `double`, with params) | Validates positive rectangle dimensions and calls `CalculateArea(double width, double height)` and `CalculatePerimeter(double width, double height)`. |
| **Q5** | [Q5_CountDigits](./Q5_CountDigits/Program.cs) / [Q5.cs](./Q5.cs) | Type 4 (returns `int`, with params) | Defines `CountDigits(int number)` that repeatedly divides a positive integer by `10` in a `while` loop to count and return its digits. |
| **Q6** | [Q6_StudentGradeAnalysis](./Q6_StudentGradeAnalysis/Program.cs) / [Q6.cs](./Q6.cs) | Type 4 (array parameter) | Analyzes `{ 75, 40, 90, 60, 85 }` using `CalculateAverage(int[] grades)` and `CountPassed(int[] grades)` with `foreach` loops. |

---

## 📦 LMS Submission Package

In accordance with the lab assignment guidelines:
* **Folder:** `240208425_YigitArdaKidiman_Week5/`
  * Contains the 6 standalone source files: `Q1.cs`, `Q2.cs`, `Q3.cs`, `Q4.cs`, `Q5.cs`, `Q6.cs`
  * Contains [Outputs.pdf](./Outputs.pdf) compiled in English from high-resolution execution screenshots.
  * Contains `img/` folder with source execution captures (`q1.png`–`q6.png`).
* **ZIP Archive:** [240208425_YigitArdaKidiman_Week5.zip](./240208425_YigitArdaKidiman_Week5.zip) (Ready for direct LMS upload, contains `Q1.cs`–`Q6.cs` and `Outputs.pdf`).

---

## 📁 Directory Structure

```text
25.11.2026/
├── Q1.cs
├── Q2.cs
├── Q3.cs
├── Q4.cs
├── Q5.cs
├── Q6.cs
├── Q1_WelcomeMessage/
│   ├── Program.cs
│   └── Q1_WelcomeMessage.csproj
├── Q2_PrintEvenNumbers/
│   ├── Program.cs
│   └── Q2_PrintEvenNumbers.csproj
├── Q3_ReadValidGrade/
│   ├── Program.cs
│   └── Q3_ReadValidGrade.csproj
├── Q4_RectangleCalculator/
│   ├── Program.cs
│   └── Q4_RectangleCalculator.csproj
├── Q5_CountDigits/
│   ├── Program.cs
│   └── Q5_CountDigits.csproj
├── Q6_StudentGradeAnalysis/
│   ├── Program.cs
│   └── Q6_StudentGradeAnalysis.csproj
├── 240208425_YigitArdaKidiman_Week5/
│   ├── Q1.cs
│   ├── Q2.cs
│   ├── Q3.cs
│   ├── Q4.cs
│   ├── Q5.cs
│   ├── Q6.cs
│   ├── Outputs.pdf
│   └── img/
│       ├── q1.png
│       ├── q2.png
│       ├── q3.png
│       ├── q4.png
│       ├── q5.png
│       └── q6.png
├── 240208425_YigitArdaKidiman_Week5.zip
├── Outputs.pdf
├── Lab_25_11_2026.slnx
└── README.md
```

---

## 🚀 Running the Projects

### Visual Studio
Open `Lab_25_11_2026.slnx`, right-click the project you want to test, select **Set as Startup Project**, and press **F5**.

### .NET CLI
```bash
cd Lab/25.11.2026
dotnet run --project Q1_WelcomeMessage
dotnet run --project Q2_PrintEvenNumbers
dotnet run --project Q3_ReadValidGrade
dotnet run --project Q4_RectangleCalculator
dotnet run --project Q5_CountDigits
dotnet run --project Q6_StudentGradeAnalysis
```

Or run standalone files directly:
```bash
dotnet run Q1.cs
```
