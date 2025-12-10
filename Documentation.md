SODV2202 – Assignment 2 Technical Documentation
Author: Ime Iquoho
Program: Software Development Diploma
Course: SODV2202 – Object-Oriented Programming
===============================================

Purpose of the Application
==========================

This application demonstrates advanced data access, LINQ filtering, multi-key sorting, and CSV parsing within a clean, maintainable architecture.

Users can browse NHL player statistics through a color-enhanced console interface that supports:

-Flexible filtering

-Multi-column sorting

-Combined filter + sort expressions

-Bonus logical operators (&&, ||)

Architecture Summary
====================

    The system follows a layered architecture modeled after professional software structures.


+---------------------------+
|        Program.cs         | ← Application Entry Point
+---------------------------+
            ↓
+---------------------------+
|            UI             | ← Table display, colored output
+---------------------------+
            ↓
+---------------------------+
|           Logic           | ← Filtering, sorting, parsing
+---------------------------+
            ↓
+---------------------------+
|           Data            | ← CSV loading and parsing
+---------------------------+
            ↓
+---------------------------+
|          Models           | ← Player object
+---------------------------+

    Why This Structure?

Encourages single responsibility

Improves testability and readability

Mimics real-world MVC-style patterns

Makes future features easier to add

Core Algorithms
===============

    Filtering Engine

Handles expressions like:

G >= 50
GP < 10, A > 20
G > 20 && A > 15

    How It Works

Splits filters by comma or &&

Detects operator (>=, <=, ==, <, >)

Uses reflection to dynamically get the property

Converts values to numeric types

Applies each filter sequentially

    Sorting Engine

Supports multi-key sorting:

G desc
Team asc, GP desc


Built with:

OrderBy

OrderByDescending

ThenBy

ThenByDescending

Sorting is layered: the first key initializes ordering, additional keys refine it.

    Logical Operator Parser

Operator precedence:

Operator	Meaning	    Priority
&&	        AND	        High
`		`

Examples:
(G > 20 && A > 20) || P > 60
Team == TOR || Team == EDM && GP > 40

Error Handling
==============

This application is built to be fault-tolerant and user-friendly.

    CSV Protection

Bad rows are skipped safely

Missing fields do NOT crash the parser

    User Input Validation

Invalid operators → warning message

Unknown properties → ignored gracefully

Empty filter expressions → no crash

    Reflection Fallback

If a property is missing or mistyped:

Program continues safely

User receives guidance

User Interface Choices
======================

The interface is kept simple, readable, and clean.

    UI Features

-Color-coded console output

-Column-aligned stats table

-Menu-driven navigation

-Clear prompts for filters/sorts

    Example Color Guide (via ConsoleColorizer)
\u001b[36mINFO: CSV Loaded.\u001b[0m
\u001b[32mSUCCESS: Filter applied.\u001b[0m
\u001b[33mWARNING: Unknown field detected.\u001b[0m
\u001b[31mERROR: Invalid operator.\u001b[0m

Bonus Feature Highlights
========================

    Advanced Logical Expressions (&&, ||)

Allows complex expressions such as:

(G > 20 && A > 20) || P > 60
(GP >= 40 && Team == TOR) || Pos == "C"


Adds real-world flexibility similar to SQL WHERE clauses.

    Preset Data Insights

Useful for instructors testing the program.
Examples include:

Top 10 scorers

Best assist leaders

Highest shooting percentages

Players with GP < 10 and P > 10

These demonstrate the practical power of LINQ + CSV.

Summary
=======

This documentation outlines the design principles, algorithms, and interface considerations behind the NHL statistics browser.

The project showcases:

-Professionally structured architecture

-Strong OOP principles

-LINQ mastery

-Reflection-based filtering

-Enhanced console UX

-Robust user input handling