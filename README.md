SODV2202 – Assignment 2: Data Access
Student: Ime Iquoho
Student Number:460765
Program: Software Development Diploma
Course: SODV2202 – Object-Oriented Programming
Assignment: Assignment 2 – Data Access
===============================================

Overview
========

This console application loads, displays, and analyzes NHL player statistics from a CSV dataset.
The software is designed with a modular, maintainable architecture inspired by my earlier projects:

Password Generator

Fluent Queries

EventLesson

The application demonstrates clean separation of logic, LINQ-based data manipulation, and a color-enhanced console interface.

Features
========

	CSV Parsing

Converts the CSV dataset into Player objects

Handles numeric conversion safely

Ignores malformed rows gracefully


	Filtering (LINQ-powered)

Supports expressions such as:

G >= 50
GP < 20, A > 10
Team == TOR
Pos == C

Including bonus operators:

GP > 10 && P > 20
Team == EDM || Team == CGY

	Sorting

Sort on one or multiple keys:

G desc
Team asc, GP desc

	Combined Filter + Sort

Users may enter both:

Filter: G >= 30
Sort: A desc, GP asc

	Console Table Display

Clean readable table layout

Column-aligned player statistics

	Colored Console Output

Using the ConsoleColorizer helper class:

Info → cyan

Success → green

Warnings → yellow

Errors → red

Improves usability and visual clarity.

	Preset Queries

Prebuilt menu options such as:

Top 10 scorers

Players with most assists

Highest shooting percentage

(Useful for instructors testing functionality.)

Testing Strategy Summary
========================

The application was thoroughly tested to ensure correctness and robustness.

	CSV Parsing

Verified row count

Ensured proper numeric conversions

Validated team/position string fields

	Filtering

Single-condition filters

Multiple chained filters

Mixed operators (>=, <=, ==, <, >)

Complex expressions using && and ||

Handling invalid fields or operators gracefully

	Sorting

Single-key sort

Multi-key sort (e.g., ascending + descending combinations)

Sorting after filtering

	Combined Operations

Filter → then Sort

Sort → then Filter

Empty result handling

	Invalid Input Handling

Wrong field names

Invalid numbers

Blank filter expressions

Extra spaces or malformed expressions

All errors display safe, color-coded messages instead of crashing.