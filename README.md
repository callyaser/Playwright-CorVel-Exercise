# Playwright CorVel Exercise

A C# Playwright test automation framework created as part of a technical exercise.

The project focuses on creating a reusable test structure where Playwright browser setup, configuration, test resources, and common functionality are centralized rather than initialized independently within each test.

## Structure

```text
Base/
    Base test functionality

Config/
    Test configuration

Factories/
    Test object and dependency creation

Helpers/
    Reusable test helpers

ResourceManager/
    Test resources and shared resource handling

SetupFixture/
    Playwright and test environment initialization

Tests/
    Automated test cases
```

## Approach

The test setup separates framework concerns from individual test cases.

The `SetupFixture` is responsible for initializing the Playwright test environment, while configuration, resource management, factories, and reusable helpers are kept in their own components.

This allows individual tests to focus primarily on the scenario being validated rather than repeatedly handling browser initialization and common setup logic.

The general flow is:

```text
Test
  |
  v
SetupFixture
  |
  +----> Configuration
  |
  +----> Playwright Browser
  |
  +----> Browser Context / Page
  |
  +----> Resources & Helpers
  |
  v
Test Execution
```

## Technologies

* C#
* .NET
* Playwright
* NUnit

## Running the Tests

Clone the repository and restore the dependencies:

```bash
git clone https://github.com/callyaser/Playwright-CorVel-Exercise.git
cd Playwright-CorVel-Exercise
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the tests:

```bash
dotnet test
```

## Notes

This repository was created as part of a technical interview exercise to demonstrate test automation design, Playwright integration, reusable test infrastructure, and separation of test setup from test scenarios.
