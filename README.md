# Design & Architecture Decisions
## Minimal APIs

This project uses ASP.NET Minimal APIs because the application requires only a small number of endpoints. Minimal APIs reduce boilerplate, improve readability, and allow faster development while remaining fully suitable for simple, focused services.

## Lightweight Clean Architecture

A lightweight clean architecture approach was chosen.
Separate projects for each layer (API, Application, Infrastructure) were intentionally not created because:
The application consists of a single repository. There is only one application service. Additional projects would introduce unnecessary complexity. Instead, logical separation is maintained through folders and clear responsibility boundaries, keeping the solution clean and easy to navigate without overengineering.

The project does not include a separate Domain layer. All models are located within the Application folder. This decision was made due to the low complexity of the domain and the limited scope of the application. The models primarily support application use cases and data flow rather than representing a rich or behavior-heavy domain. Separating a dedicated Domain layer would have introduced additional structural complexity without providing meaningful benefits at this stage. The current structure keeps the codebase simple, readable, and aligned with the actual needs of the application.

**Web / API (Composition Root)** -> depends on Application -> depends on Infrastructure

**Application** -> does NOT depend on Infrastructure or Web

**Infrastructure** -> depends on Application (implements interfaces)

### Fake Authentication Middleware

To avoid implementing a full authentication mechanism within limited time constraints, a FakeAuthenticationMiddleware was introduced. This middleware injects a predefined user into the request pipeline, allowing authorization and role-based logic to be tested without external dependencies.
