# RunningHill-WordCollector

A full-stack web application that allows users to organize and build collections of words categorized by their word types (e.g., nouns, verbs, adjectives, etc). 

Built with a unified .NET stack, 
the application uses a **Blazor WebAssembly** frontend,
an **ASP.NET Core Web API** backend backed by **SQLite**, 
and a shared class library for domain models. 
The entire application is containerized with Docker and hosted on Render as a single web service that serves both the API and the static frontend files.

## Architecture & Project Structure

The solution is structured into three core projects to maintain separation of concerns while maximizing code reuse:

```text
├── WordCollector/
│   ├── wordCollector.Client/    # Blazor WebAssembly frontend (UI & client logic)
│   ├── WordCollector.Api/       # ASP.NET Core Web API (REST endpoints, SQLite EF Core & static file hosting)
│   └── WordCollector.Shared/    # Class library containing shared DTOs, models, and enums
├── Dockerfile                   # Multi-stage Docker build for single-server deployment
└── RunningHill-WordCollector.slnx # Visual Studio / .NET Solution file|


#How to run
Open project is Visual Studio.
Start up has already being configured to run both the client and API


#Hosting
https://runninghill-wordcollector.onrender.com/
