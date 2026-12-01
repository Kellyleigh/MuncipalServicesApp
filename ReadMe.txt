# 🏛️ Municipal Services Desktop Application

A C# Windows Forms application developed to demonstrate how a municipal services platform can help residents report local issues, explore community events and view service request information.

The project combines a graphical desktop interface with practical implementations of data structures and algorithms, including AVL trees, priority queues, graphs and minimum spanning trees.

> **Project type:** Academic desktop application  
> **Framework:** .NET Framework 4.8  
> **Language:** C#

---

## ✨ Features

### Issue reporting
- Submit municipal service-related issues.
- Capture the issue location.
- Select an issue category.
- Provide a written description.
- Attach supporting files or images.
- Display submitted issue information.
- Show a progress indicator while completing the report.

### Events and announcements
- Browse community events and announcements.
- View event dates, categories, descriptions and locations.
- Filter events by category.
- Search using date selections.
- Receive event recommendations based on previous search activity.

The current event records are hardcoded sample data rather than information retrieved from a live municipal events database.

### Service request status
- Display example municipal service requests.
- Search for a request using its ID.
- View request status and submission date.
- Demonstrate relationships between service requests.
- Visualise request dependencies.

The current implementation uses sample requests stored in memory. It does not provide a persistent, live service-request tracking system.

---

## 🧰 Technology stack

| Component | Technology |
|---|---|
| Programming language | C# |
| Desktop interface | Windows Forms |
| Runtime framework | .NET Framework 4.8 |
| Development environment | Visual Studio |
| Data structures | AVL Tree, Binary Search Tree, Priority Queue, Graph |
| Algorithms | Tree balancing, graph traversal, Prim's Minimum Spanning Tree |
| File handling | .NET file and directory APIs |

---

## 🏗️ Application structure

The application is organised around separate Windows Forms for its main functions.

```text
MuncipalServicesApp/
│
├── Program.cs
├── mainMenuForm.cs
│
├── reportIssueForm.cs
├── displayAllIssuesForm.cs
├── Issues.cs
│
├── eventsAndAnnouncementsForm.cs
├── EventsAndAnnouncements.cs
│
├── ServiceRequestStatusForm.cs
├── ServiceRequests.cs
├── ServiceRequestGraph.cs
│
├── AVLTree.cs
├── TreeNode.cs
├── PriorityQueue.cs
├── MinimumSpanningTree.cs
│
├── Images/
├── Properties/
│
├── MuncipalServicesApp_ST10088764_PROG7312.csproj
└── MuncipalServicesApp_ST10088764_PROG7312.sln
```

---

## 🧠 Data structures and algorithms

An important part of this project is the implementation and application of data structures.

| Data structure / algorithm | Purpose |
|---|---|
| AVL Tree | Store and search service requests by request ID while maintaining tree balance |
| Binary Search Tree | Demonstrate hierarchical service-request searching |
| Priority Queue | Organise service requests according to priority |
| Graph | Represent dependencies between service requests |
| Breadth-First Search | Traverse request dependencies |
| Minimum Spanning Tree (Prim's algorithm) | Demonstrate minimum spanning tree construction |

These implementations provide an academic demonstration of how different data structures and algorithms can support municipal service-management scenarios. They should not be interpreted as a fully integrated production workflow.

---

## 🚀 Getting started

### Prerequisites

- Windows 8.1, Windows 10 or Windows 11.
- Visual Studio 2017 or later.
- .NET Framework 4.8 Developer Pack.
- NuGet package restoration support.

### 1. Clone the repository

```bash
git clone https://github.com/Kellyleigh/MuncipalServicesApp.git
cd MuncipalServicesApp
```

### 2. Open the solution

Open the following solution file in Visual Studio:

```text
MuncipalServicesApp_ST10088764_PROG7312.sln
```

### 3. Restore dependencies

Allow Visual Studio to restore the NuGet dependencies listed in `packages.config`.

### 4. Build the application

In Visual Studio:

1. Select **Build**.
2. Select **Build Solution**.
3. Check the build output for errors.

### 5. Run the application

Press **F5** or select **Start Debugging**.

The application opens at its main menu.

---

## 🖥️ Using the application

### Main menu

The main menu provides navigation to the application's three primary areas:

1. Report Issues
2. Events and Announcements
3. Service Request Status

### Reporting an issue

1. Open the issue reporting form.
2. Enter the issue location.
3. Select a category.
4. Describe the issue.
5. Select and upload an attachment if required.
6. Submit the report.
7. Review the displayed issue information.

Attachments are copied into an `Uploads` folder under the current Windows user's Downloads directory.

### Exploring events

1. Open Events and Announcements.
2. Browse the available sample events.
3. Select a category or date range.
4. Search for matching events.
5. View recommendations based on search activity.

---

## 📚 Project documentation and demonstration

The repository includes supporting academic documentation and project materials.

**Video demonstration:** [Watch the application demonstration](https://youtu.be/yNVQ579M-jw)

---

## ⚠️ Current limitations

The repository represents an academic desktop application rather than a production-ready municipal platform.

Known limitations include:

- Event and announcement records are hardcoded.
- Issue submissions are held in application memory rather than stored in a persistent database.
- Service request examples are sample data.
- No live municipal service integration is included.
- The earlier SQL Server setup instructions do not reflect the final application's complete implementation.
- Date filtering and recommendation behaviour should be tested and refined.
- The repository requires cleanup of generated Visual Studio files and compiled output.

---

## 🎯 Learning outcomes

This project demonstrates practical experience with:

- C# desktop application development.
- Windows Forms and event-driven programming.
- Object-oriented programming.
- File handling and user input.
- Implementing common data structures.
- Applying searching, sorting and graph algorithms.
- Connecting algorithmic concepts to a real-world problem domain.
- Designing a multi-form desktop application.

---

## 👩‍💻 Author

**Kelly-Leigh England(Fourie)**

GitHub: [@Kellyleigh](https://github.com/Kellyleigh)

---

*This README describes the available source code and its current implementation. Features are documented according to the repository rather than assumed production capabilities.*
