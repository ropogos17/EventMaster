# Final Exam Project - EventMaster - Event Organizer Project

### **Team Members**: [Géczi Kornél(T)](https://github.com/Konlll), [Pálóczi Imre(T)](https://github.com/palocziimi) 13.C
### *Mentor:* [Rácz Csaba János](https://github.com/csracz)

This project is an event management application consisting of several different technological layers. The goal of the project is to help users organize events, manage invoices, manage user accounts, and provide a mobile application for communication. The project is implemented by two team members using different technology platforms, including the React frontend, the ASP.NET backend, WPF user management, and the Flutter mobile application.

### **Teamwork Management:** [Jira](https://mechwart-team.atlassian.net/jira/software/projects/EM/boards/4)
### **Database Design:** [dbdiagram.io](https://dbdiagram.io/d/Event-Organizer-67628e9384c74107270f8163)
*image*
### **User Interface Design:** [Figma](https://www.figma.com/design/nN2ggudMfqWdP9EiRYJvqk/Event-Organizer)

### **Colors:** [Coolors](https://coolors.co/1a5276-2980b9-e74c3c-f1c40f-2ecc71) [Coolors Blue Colors](https://coolors.co/2b638b-cce5ff-d9ecff-e6f2ff-ffffff-d4e4f6-98ccf9-f7f9ff-ebeef3) [New Colors](https://coolors.co/133c55-386fa4-59a5d8-84d2f6-91e5f6)

## Table of Contents
1. [Project Structure](#project-structure)
2. [Tasks](#team-members)
   - [Géczi Kornél: Frontend (React)](#géczi-kornél-frontend-react)
   - [Pálóczi Imre: Backend (ASP.NET), WPF, Flutter](#pálóczi-imre-backend-aspnet-wpf-flutter)
3. [Functionality](#functionality)
   - [Web Frontend](#1-web-frontend)
   - [Backend](#2-backend)
   - [WPF (User Management)](#3-wpf-user-management)
   - [Flutter (Mobile Application)](#4-flutter-mobile-application)
4. [Installation](#installation)
   - [Frontend (React)](#1-frontend-react)
   - [Backend (ASP.NET Core)](#2-backend-aspnet-core)
   - [WPF](#3-wpf)
   - [Flutter Mobile Application](#4-flutter-mobile-application)
5. [Development Environment](#development-environment)
6. [License](#license)

## Project Structure

The project consists of several components that are developed using different technologies. The technological choices and their respective roles are described below:

- **Frontend (React)**
  - The frontend application uses the React library, which is responsible for the user interface.
  - This is where events are displayed, invoices are managed, and user interactions are handled.

- **Backend (ASP.NET Core)**
  - ASP.NET Core provides the backend functionality, offering REST APIs for the frontend and the mobile application.
  - This is where data management, database connections, and authentication systems are handled.

- **User Management (WPF)**
  - The WPF-based application is responsible for user management, including registration, login, and permission management.
  - WPF uses the Windows application platform.

- **Mobile Application (Flutter)**
  - Using Flutter, we are developing a mobile application that enables users to chat with each other and use other mobile features.

## Team Members

### Géczi Kornél: Frontend (React)
- **Tasks:**
  - Designing and developing the frontend application using React.
  - Developing user interfaces, managing events, and displaying invoices and events.
  - Communicating with the backend APIs.

### Pálóczi Imre: Backend (ASP.NET), WPF, Flutter
- **Tasks:**
  - Developing APIs using ASP.NET Core, providing backend logic and data management.
  - Implementing user authentication and permission management, including JWT tokens and session-based authentication.
  - Developing the WPF application for user management, including registration and login.
  - Developing the Flutter mobile application, which provides users with the ability to chat.

## Functionality

### 1. Web Frontend
- **Event Management:** Users can create, modify, and delete events.
- **Invoice Management:** Managing and viewing invoices associated with events, as well as providing payment options.
- **Authentication:** Logging into and registering within the application. Managing user permissions.

### 2. Backend
- **API:** The backend provides data and communicates with the frontend and the mobile application.
- **User Data Management:** Storing user data, user permissions, and information related to events.
- **Authentication:** User login and registration, as well as the use of JWT tokens.

### 3. WPF (User Management)
- **User Interface:** Managing administrators and users, managing permissions, and changing passwords.
- **Authentication System:** Handling registration and login within the WPF application.

### 4. Flutter (Mobile Application)
- **Chat Feature:** Communication between users, messaging, and chat windows.
- **Push Notifications:** Mobile notifications about events and new messages.

## Installation

### 1. Frontend (React)
1. Clone the repository:
   ```bash
   git clone https://github.com/Konlll/EventOrganizer
   ```
2. Install the dependencies:
   ```bash
   cd frontend
   npm install
   ```
3. Start the development server:
   ```bash
   npm start
   ```

### 2. Backend (ASP.NET Core)
1. Clone the repository:
   ```bash
   git clone https://github.com/Konlll/EventOrganizer
   ```
2. Open the project in Visual Studio.
3. Configure the database connection and run the application.

### 3. WPF
1. Clone the repository:
   ```bash
   git clone https://github.com/Konlll/EventOrganizer
   ```
2. Open the WPF project in Visual Studio.
3. Configure the project and run it.

### 4. Flutter Mobile Application
1. Clone the repository:
   ```bash
   git clone https://github.com/Konlll/EventOrganizer
   ```
2. Install the required Flutter packages:
   ```bash
   flutter pub get
   ```
3. Run the application:
   ```bash
   flutter run
   ```

## Development Environment

- **Frontend:** Node.js, React
- **Backend:** ASP.NET Core, SQL Server
- **User Management:** WPF, .NET Framework
- **Mobile Application:** Flutter, Dart

## License

This project is NOT licensed under the MIT License. If you have any questions, do NOT contact us!
