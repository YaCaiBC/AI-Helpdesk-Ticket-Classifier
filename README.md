# AI-Style Helpdesk Ticket Classifier
A C# Windows Forms desktop application that classifies internal helpdesk tickets using rule-based logic. The app analyzes a user's support issue, assigns a category and priority level, recommends the correct support team, generates a confidence score, provides a suggested response, and stores ticket history in a CSV file.
This project demonstrates practical software development skills including event-driven programming, Windows Forms UI development, file handling, data persistence, input validation, and rule-based automation.

## Features
- Classifies user-submitted helpdesk issues
- Generates a unique ticket ID for each ticket
- Records ticket creation time
- Assigns ticket category
- Assigns priority level
- Generates confidence score
- Recommends the appropriate support team
- Creates a short ticket summary
- Provides a suggested support response
- Displays ticket history in a DataGridView
- Saves ticket data to a CSV file
- Loads saved ticket history when the application starts
- Prevents duplicate saves for the same ticket
- Includes clear/reset functionality while preserving ticket history

## Supported Ticket Categories
- Login / Account Access
- Network Issue
- Email / Outlook Issue
- Hardware Issue
- Software Installation Issue
- Payroll / HR System Issue
- Security / Phishing Issue
- General Support

## Tech Stack
- C#
- .NET
- Windows Forms
- DataGridView
- CSV file storage
- File I/O
- Event-driven programming

## How It Works
The user enters a support issue into the application. When the user clicks Classify Ticket, the app checks the issue text for predefined keywords and assigns the appropriate ticket details.

Example input:
my password is not working

Example output:
Ticket ID: TCK-20260517160405
Created Time: 05/17/2026 04:04 PM
Category: Login / Account Access
Priority: Medium
Confidence: 90%
Suggested Team: IT Support
Summary: User cannot log into an account or system and may need password or session troubleshooting.
Suggested Response: Please try resetting your password or clearing your browser session.

The classified ticket is added to the ticket history table. When the user saves the ticket, the data is written to a CSV file. Saved tickets are automatically loaded back into the table when the application starts.

## Project Workflow 
1. User enters a support issue
2. User clicks Classify Ticket
3. Application analyzes keywords
4. Ticket details are generated
5. Ticket appears in the result box
6. Ticket appears in the history table
7. User saves the ticket to CSV
8. Saved tickets reload when the app opens

## Key Implementation Details:

### Rule-Based Classification
The app uses conditional logic to classify tickets based on keywords found in the user input. This approach simulates a basic intelligent helpdesk automation system without relying on an external AI API.

### CSV Persistence
Tickets are saved to a CSV file using C# file handling. When the application starts, saved tickets are loaded back into the DataGridView so users can view previous ticket history.

### Duplicate Save Prevention
The app tracks whether the current ticket has already been saved. This prevents users from accidentally saving the same ticket multiple times.

## What I Learned: 
- Through this project, I practiced:
- Building a desktop application with C# Windows Forms
- Handling button click events
- Processing and validating user input
- Using rule-based logic for classification
- Managing application state with class-level variables
- Displaying structured data in a DataGridView
- Saving and loading data using CSV files
- Preventing duplicate user actions
- Debugging common Windows Forms issues
- Designing a complete workflow from user input to data persistence

## Why This Project Matters: 
Helpdesk teams often receive repetitive support tickets. This application demonstrates how software can automate part of the ticket triage process by quickly identifying issue types, assigning priority, recommending support teams, and storing ticket history.
Although this version uses rule-based logic instead of a machine learning model, it follows the same general workflow used in many real-world ticket classification and support automation systems.

## Future Improvements:
- Add a search feature for ticket history
- Add filter options by category or priority
- Export ticket history to Excel
- Add ticket status tracking, such as Open, In Progress, and Closed
- Add a database instead of CSV storage
- Create a separate Ticket class for cleaner object-oriented design
- Add unit tests for classification logic
- Optional future version: integrate an AI API for natural language classification

## Project Summary
Built a C# Windows Forms rule-based helpdesk ticket classifier that categorizes support issues, assigns priority levels, generates confidence scores, recommends support teams, saves tickets to CSV, prevents duplicate saves, and displays persistent ticket history using DataGridView.
