# MyWebsite Application

A multi-page personal/portfolio web application built with **ASP.NET Core MVC**. This application demonstrates modular UI architecture using nested Razor layouts, custom routing, active navigation link highlighting, and organized content areas.

This project showcases clean separation of concerns between main site pages (Home, About, Contact) and dedicated sub-sections (such as a Help or Tutorial section) using ASP.NET Core Areas or custom controller routing.

## 📋 Table of Contents

* [Features](#-features)
* [Technologies Used](#-technologies-used)
* [Prerequisites](#-prerequisites)
* [Getting Started](#-getting-started)
* [Usage](#-usage)
* [Project Structure](#-project-structure)
* [Future Improvements](#-future-improvements)
* [License](#-license)

## ✨ Features

* **Multi-Page Navigation:** Seamless navigation across core pages including **Home**, **About**, **Contact**, and a dedicated **Help / Tutorials** section.
* **Nested Razor Layouts:** Utilizes a primary layout (`_Layout.cshtml`) for global site structure and nested layouts (e.g., `_HelpLayout.cshtml`) for sub-section navigation tabs.
* **Dynamic Active Link Styling:** Automatically highlights the active navigation bar link and tab based on the user's current controller, action, or area.
* **Modular Routing / Areas:** Configured with clean routing (and/or ASP.NET Core Areas) to isolate distinct sections of the website cleanly.
* **Responsive Design:** Built with Bootstrap 5 to ensure consistent formatting and mobile-friendly navigation across all screen sizes.

## 🛠 Technologies Used

* **Framework:** ASP.NET Core MVC (.NET 8.0 / .NET 9.0)
* **Language:** C#
* **Frontend:** Razor Views (`.cshtml`), Nested Layouts, ViewStarts (`_ViewStart.cshtml`), ViewImports (`_ViewImports.cshtml`), HTML5, CSS3, Bootstrap 5

## 📦 Prerequisites

Before running this project locally, ensure you have the following installed:

* [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)
* An IDE such as [Visual Studio 2022](https://visualstudio.microsoft.com/), [JetBrains Rider](https://www.jetbrains.com/rider/), or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit extension.

## 🚀 Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com/shagiya17/MyWebsite.git
   cd MyWebsite
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```
   *(Alternatively, open the `.sln` file in Visual Studio and press `F5` or `Ctrl + F5` to run).*

4. **Access the app:**
   Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000` (check your terminal output for the exact port number).

## 💻 Usage

* **Main Navigation:** Use the top Bootstrap navbar to switch between **Home**, **About**, and **Contact** pages.
* **Help / Tutorial Section:** Navigate to the **Help** section via the navbar to explore multi-page tutorials using the secondary tabbed navigation bar.
* **Contact Page:** View contact details and social/professional links configured via `ViewBag` or strongly-typed view models.

## 📁 Project Structure

```text
MyWebsite/
├── Areas/
│   └── Help/                      # Isolated area for Help and Tutorial pages
│       ├── Controllers/
│       │   ├── HomeController.cs  # Handles Help section landing page
│       │   └── TutorialController.cs # Handles multi-page tutorial steps
│       └── Views/
│           ├── Home/
│           │   └── Index.cshtml   # Help overview page
│           ├── Tutorial/
│           │   ├── Page1.cshtml   # Tutorial step 1
│           │   ├── Page2.cshtml   # Tutorial step 2
│           │   └── Page3.cshtml   # Tutorial step 3
│           ├── Shared/
│           │   └── _HelpLayout.cshtml # Nested layout with tutorial tabs
│           └── _ViewStart.cshtml  # Sets _HelpLayout as default for the Help area
├── Controllers/
│   └── HomeController.cs          # Handles main Home, About, and Contact actions
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml           # Main landing page
│   │   ├── About.cshtml           # About page
│   │   └── Contact.cshtml         # Contact information page
│   ├── Shared/
│   │   └── _Layout.cshtml         # Master layout wrapper (Navbar, Header, Footer)
│   ├── _ViewImports.cshtml        # Global tag helpers and namespaces
│   └── _ViewStart.cshtml          # Sets master _Layout for main views
├── wwwroot/
│   ├── css/                       # Custom stylesheets
│   └── lib/                       # Client-side libraries (Bootstrap, jQuery)
├── appsettings.json               # Application configuration settings
└── Program.cs                     # Routing configuration (Areas and default routes)
```

## 🔮 Future Improvements

* [ ] Add a functional Contact form with server-side validation and email notifications (SMTP/SendGrid).
* [ ] Implement a Blog or Portfolio Projects showcase backed by Entity Framework Core.
* [ ] Add dark/light theme toggling using Bootstrap 5 color modes.
* [ ] Integrate unit tests for controller actions and routing rules.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
