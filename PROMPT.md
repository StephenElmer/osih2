

An empty Visual Studio 2026 solution (osih2.sln) has been created and is at the root of the specified directory structure.  Per the requirements, the `backend`, `fontend`, and `data` subdirectories have also been created.  Additionally, a `model` subdirectory has also been created.  An empty README.md file resides in the root directory along with a requirements.md file.

Please read and understand the requirements specified in the requirements.md file.

Additional technological requirements:

Model: Create a .NET Core Class Library named "osih2.model" and store it in the `model` subfolder.  This should contain shared model classes (e.g. Order) and interfaces that can be used by the data, backend, & frontend layers.  Associated unit tests for the model layer should also be placed in the 'model` subfolder.

Data:  Create a .NET Core Class Library to serve as the data access layer and name it "osih2.data".  Associated unit tests should be placed in the `data` folder.  The two sample data files are in the `data` subdirectory.  The data access layer does not need an actual database.  It would be nice to abstract the two different system types (A & B) such that additional systems can be added easily.  The data access layer should present a unified Orders object to the API layer.  For the Status Code mappings use "Pending", "Processing", "Shipped", "Completed", and "Cancelled".  Date formats presented by the Data Access layer should be standardized to ISO date format (YYYY-MM-DD) regardless of the date format in the underlying data files.  Create functionality to capture the basic CRUD operations.

Backend: Create an ASP.NET Core Web API project named "osih2.api" and place it in the `backend` subfolder along with an associated unit test project.  For API Documentation, configure the API application to use OpenAPI with Scalar API Reference.

Frontend:  Create an ASP.net Core Web App (MVC) named "osih2.web" and place it in the `frontend` subfolder along with an associated unit test project.  For templating use ASP.NET Core Razor Pages with HTML5 and Bootstrap 5 for styling.  Client-side validation can use jQuery Unobtrusive validation.  Use IHttpClientFactory for communicating with the API layer.

All code should be .NET 10 / C# 14


After having considered the requirements.md file and the above technical requirements, put steps in place for each of the feature implementations.  Generate a summary of the project plan and anything you think you need to accomplish.  Do Test Driven Development on every feature and run all tests after each iteration.  Ask me any questions you have and then we will iterate until we are satisified the plan is complete.  Put the plan in a PLAN.md file and store it in the root directory beside with the README.md and requirements.md files.
