# Inventory Management System

A comprehensive Windows Forms desktop application for managing inventory, purchases, sales, and generating reports. Built with C# and SQL Server LocalDB.

## 📋 Table of Contents

- [Features](#features)
- [Technologies Used](#technologies-used)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Database Setup](#database-setup)
- [Usage](#usage)
- [Project Structure](#project-structure)
- [Screenshots](#screenshots)
- [Contributing](#contributing)
- [License](#license)

## ✨ Features

- **User Authentication**: Secure login system with user registration
- **Product Management**: Add and manage product names and details
- **Inventory Management**: Track stock levels and product information
- **Purchase Management**: Record and manage purchase orders
- **Sales Management**: Process sales transactions and generate bills
- **Dealer Management**: Maintain dealer/supplier information
- **Unit Management**: Manage product units of measurement
- **Reporting**: Generate purchase reports using Crystal Reports
- **Bill Generation**: Create and print invoices/bills
- **MDI Interface**: Multi-Document Interface for better user experience

## 🛠 Technologies Used

- **.NET Framework**: 4.7.2
- **Programming Language**: C#
- **UI Framework**: Windows Forms
- **Database**: SQL Server LocalDB
- **Reporting**: Crystal Reports
- **Database Provider**: Microsoft.Data.SqlClient

## 📦 Prerequisites

Before running this application, ensure you have the following installed:

1. **.NET Framework 4.7.2** or higher
   - Download from: [Microsoft .NET Framework](https://dotnet.microsoft.com/download/dotnet-framework)

2. **SQL Server LocalDB**
   - Usually comes with Visual Studio or can be installed separately
   - Download from: [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

3. **Visual Studio 2017 or later** (for development)
   - Recommended: Visual Studio 2019/2022
   - Download from: [Visual Studio](https://visualstudio.microsoft.com/)

4. **Crystal Reports Runtime** (for report generation)
   - Required for viewing and printing reports
   - Download from: [SAP Crystal Reports](https://www.crystalreports.com/)

## 🚀 Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/inventory-management-system.git
   cd inventory-management-system
   ```

2. **Open the solution**
   - Navigate to `inventory Mangement System/inventory Mangement System.sln`
   - Open it with Visual Studio

3. **Restore NuGet packages**
   - Right-click on the solution in Solution Explorer
   - Select "Restore NuGet Packages"
   - Or use Package Manager Console: `nuget restore`

4. **Build the solution**
   - Press `Ctrl+Shift+B` or go to Build → Build Solution

5. **Run the application**
   - Press `F5` or click the Start button in Visual Studio

## 💾 Database Setup

The application uses SQL Server LocalDB with the database file (`inventory.mdf`) included in the project.

### Automatic Setup
The database files (`inventory.mdf` and `inventory_log.ldf`) are configured to copy to the output directory automatically when you build the project.

### Manual Setup (if needed)
1. Ensure SQL Server LocalDB is installed and running
2. The database connection string uses the following format:
   ```
   Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=[ApplicationPath]\inventory.mdf;Integrated Security=True
   ```
3. The database will be automatically attached when the application runs

### Database Tables
The application uses the following main tables:
- `registration` - User accounts and authentication
- `Stock` - Product inventory information
- Purchase-related tables
- Sales-related tables
- Dealer information tables

## 📖 Usage

### First Time Setup

1. **Run the application**
   - Launch the executable from `bin\Debug\` or run from Visual Studio

2. **Create a user account**
   - If no users exist, you may need to create one through the registration form
   - Navigate to User Management → Add New User

3. **Login**
   - Use your credentials to login to the system

### Main Features Usage

- **Adding Products**: Go to Product Management → Add Product Name
- **Managing Inventory**: Access inventory through the main menu
- **Recording Purchases**: Navigate to Purchase → Purchase Master
- **Processing Sales**: Go to Sales → Sales Product
- **Viewing Reports**: Access Purchase Reports from the Reports menu
- **Generating Bills**: Use the Bill Generation feature from Sales menu

## 📁 Project Structure

```
inventory Mangement System/
│
├── inventory Mangement System/          # Main project directory
│   ├── Login.cs                         # Login form
│   ├── MDIParent1.cs                    # Main MDI parent form
│   ├── add_new_user.cs                  # User registration
│   ├── Add_Product_name.cs              # Product management
│   ├── Purchase_Master.cs               # Purchase management
│   ├── Sales.cs                         # Sales management
│   ├── Dealer_info.cs                   # Dealer management
│   ├── Units.cs                         # Unit management
│   ├── Purchase_report.cs               # Purchase reports
│   ├── generate_Purchase_report.cs      # Report generation
│   ├── generrate_bill.cs                # Bill generation
│   ├── inventory.mdf                    # SQL Server LocalDB database
│   ├── inventory_log.ldf                # Database log file
│   └── Properties/                      # Application properties
│
├── packages/                            # NuGet packages
└── inventory Mangement System.sln       # Visual Studio solution file
```

## 🖼 Screenshots

_Add screenshots of your application here_

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

## 👤 Author

**Your Name**
- GitHub: [@yourusername](https://github.com/yourusername)

## 🙏 Acknowledgments

- SQL Server LocalDB for database functionality
- Crystal Reports for reporting capabilities
- Microsoft for .NET Framework and Windows Forms

## ⚠️ Known Issues

- Ensure SQL Server LocalDB is running before launching the application
- Crystal Reports runtime must be installed for report generation to work
- Database files must have proper read/write permissions

## 📞 Support

If you encounter any issues or have questions, please open an issue in the GitHub repository.

---

**Note**: This project uses SQL Server LocalDB, which requires proper setup. Make sure you have the necessary database runtime installed before running the application.

