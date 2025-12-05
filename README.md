# 🎓 School Management Console

![Code](https://img.shields.io/badge/CODE-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![API](https://img.shields.io/badge/API-REST-4CAF50?style=for-the-badge&logo=fastapi&logoColor=white)
![Database](https://img.shields.io/badge/SQL%20SERVER-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![APP](https://img.shields.io/badge/APP-Console-000000?style=for-the-badge&logo=windows-terminal&logoColor=white)
![Project](https://img.shields.io/badge/PROJECT-PUBLIC-555?style=for-the-badge&logo=github&logoColor=white)

---

## 💡 About the Project

This project implements a **student enrollment system** built in C# as a **console application**.  
It registers students, calculates their **current age**, classifies their **education level**, retrieves the **monthly tuition** from an external API and stores all data in a **SQL Server LocalDB** database.

The goal of the project is to simulate a simple **school back-office flow**, showing how to:

- read and validate user input in a console app;
- apply basic **business logic** (age calculation and education levels);
- consume a **REST API** using `HttpClient` and JSON models;
- persist data with **ADO.NET** (`SqlConnection`, `SqlCommand`);
- structure the application with **separate classes and enums** in a clean, maintainable way.

Although the solution is small, it puts together several important concepts that are common in real back-end systems.

> The code was created with the support of AI (ChatGPT), but all decisions about the structure, integration with SQL Server, API usage and project setup were made and implemented by me.

---

## 🧠 Main Features

- Student registration (name, registration number, birth date)  
- Education level selection using an enum  
- Automatic **age calculation**  
- Tuition price retrieval from an external **REST API**  
- Data persistence into **SQL Server LocalDB**  
- Console output with a complete **enrollment summary**

---

## 🛠 Tech Stack

- **Language:** C#  
- **Runtime:** .NET 8 (Console App)  
- **Database:** SQL Server LocalDB  
- **Data Access:** ADO.NET  
- **HTTP / JSON:** `HttpClient` + `GetFromJsonAsync<T>`  
- **Architecture:** Class-based, focused on readability and learning  



