# Assignment 2 – Simple Temperature Converter (C#)

A C# console application that converts temperatures between Celsius and Fahrenheit.  
This assignment introduces conditional statements, user input handling, and numeric formatting in C#.

---

## Description
The program prompts the user to enter a temperature unit (`C` for Celsius or `F` for Fahrenheit) followed by a numeric value.  
It then converts the input temperature to the other unit using standard conversion formulas and displays the result.

---

## Features
- Accepts both uppercase and lowercase input for units.
- Performs two-way conversion:
  - Celsius → Fahrenheit: `(C × 9 / 5) + 32`
  - Fahrenheit → Celsius: `(F − 32) × 5 / 9`
- Uses formatted string interpolation to print results clearly.
- Handles invalid input gracefully by displaying an error message.
- Reinforces the use of conditionals, variables, and arithmetic operations in C#.

---

## Core Logic
1. Displays instructions for the user.
2. Prompts for the temperature unit (`C` or `F`).
3. Converts the input to uppercase for consisten
