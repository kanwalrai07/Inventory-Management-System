# Git Repository Setup Guide

## Repository Description (for GitHub)

Use this description when creating your repository on GitHub:

```
A comprehensive Windows Forms desktop application for inventory management with features including purchase management, sales tracking, bill generation, and Crystal Reports integration. Built with C# .NET Framework 4.7.2 and SQL Server LocalDB.
```

## Short Description (160 characters max)

```
Inventory Management System - Windows Forms app for managing inventory, purchases, sales, and generating reports. Built with C# and SQL Server LocalDB.
```

## Topics/Tags (for GitHub)

Add these topics to your repository for better discoverability:

- `csharp`
- `windows-forms`
- `inventory-management`
- `sql-server`
- `crystal-reports`
- `dotnet-framework`
- `desktop-application`
- `business-management`

## Initial Git Setup Commands

Run these commands in your project root directory to initialize and push to GitHub:

```bash
# Initialize Git repository
git init

# Add all files
git add .

# Create initial commit
git commit -m "Initial commit: Inventory Management System"

# Add remote repository (replace with your GitHub repository URL)
git remote add origin https://github.com/yourusername/inventory-management-system.git

# Rename main branch to main (if needed)
git branch -M main

# Push to GitHub
git push -u origin main
```

## Before Pushing - Important Notes

### 1. Database Files
The `.gitignore` file is configured to **include** database files (`inventory.mdf` and `inventory_log.ldf`) by default. 

**If your database contains sensitive data:**
- Uncomment the database file exclusions in `.gitignore`
- Or create a fresh/empty database for the repository
- Consider adding a database schema script instead

**If you want to exclude database files:**
Edit `.gitignore` and uncomment these lines:
```
*.mdf
*.ldf
*.ndf
```

### 2. NuGet Packages
The `packages/` folder is excluded by default (recommended). NuGet packages will be restored automatically when someone clones the repository.

### 3. Build Output
The `bin/` and `obj/` folders are excluded by default (recommended).

## Recommended Repository Structure

Your repository should look like this:

```
inventory-management-system/
├── README.md
├── .gitignore
├── inventory Mangement System/
│   ├── inventory Mangement System.sln
│   ├── inventory Mangement System/
│   │   ├── *.cs files
│   │   ├── *.csproj
│   │   ├── app.config
│   │   ├── packages.config
│   │   ├── inventory.mdf (optional - if including database)
│   │   └── ...
│   └── packages/ (excluded via .gitignore)
└── .gitignore
```

## GitHub Repository Settings

When creating the repository on GitHub:

1. **Repository name**: `inventory-management-system` (or your preferred name)
2. **Description**: Use the description provided above
3. **Visibility**: Choose Public or Private based on your preference
4. **Initialize with README**: ❌ No (you already have one)
5. **Add .gitignore**: ❌ No (you already have one)
6. **Choose a license**: Add MIT License or your preferred license

## License File (Optional)

If you want to add a license, create a `LICENSE` file. For MIT License, you can use:

```
MIT License

Copyright (c) 2024 [Your Name]

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

