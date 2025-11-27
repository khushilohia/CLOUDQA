# CloudQA Selenium Test Suite

Complete automated test solution for CloudQA developer internship application.

## Quick Start

```powershell
cd d:\CLoud\CloudQA-Selenium-Tests
dotnet restore
dotnet build
dotnet test
```

## What's Tested

✅ **Last Name** field - Text input validation  
✅ **Gender** field - Radio button selection (Male/Female/Other)  
✅ **Date of Birth** field - Date picker input validation  

## Resilience Features

Each test uses **5 fallback locator strategies** to keep working even if:
- Element IDs, classes, or names change
- Element positions in the DOM change
- Page structure is modified
- HTML attributes are updated

See [DOCUMENTATION.md](DOCUMENTATION.md) for full documentation.
