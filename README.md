# DotNetApiTemplate

## Description
A template that can easily be cloned and modified to quickly stand-up an application consisting of an API and a website. The application uses concepts such as an eventbus to facilitate ease of system expansion and architecture.

## Infrastruction Components

* **[Db](./Db/README.md)** - Database
* **[Auth](./Auth/README.md)** - Authentication
* **[EventBus](./EventBus/README.md)** - Event bus (transmits and listens for application events)

## Application Components
This template consists of the following components:

* **[Ddd.App](Ddd.App/README.md)** - The application business logic
* **[Ddd.App.Events](Ddd.App.Events/README.md)** - The events emitted from the application
* **[Ddd.App.Api](Ddd.App.Api/README.md)** - The application REST API
* **[Ddd.App.Api.Client](./Ddd.App.Api.Client/README.md)** - The application API REST client
* **[Ddd.App.Presentation](./Ddd.App.Presentation/README.md)** - Generic methods and objects used at the presentaiton level (Web, API). 
* **[Ddd.App.Web](./Ddd.App.Web/Ddd.App.Web/README.md)** - The web interface of the application
* **[Ddd.App.Web.Client](./Ddd.App.Web/Ddd.App.Web.Client/README.md)** - The web client interface of the application

## Code Evaluation
Code evaluation is defined as methods of evaluating the correctness of the application and it's logic. Code evaluation is furthere discuss [here](./CodeEvaluation/README.md).

### Unit Tests
The following are unit test projects used in code evaluation. The standard pattern is that the unit test projects get a suffix of **.UnitTests** and the prefix is the original project that is being unit tested.  The following are the unit tests projects:

* **[Ddd.App.UnitTests](Ddd.App.UnitTests/README.md)** - Unit tests for the application
* **[Ddd.Api.UnitTests](Ddd.Api.UnitTests/README.md)** - Unit tests for the REST API
* **[Ddd.App.Presentation.UnitTests](Ddd.App.Presentation.UnitTests/README.md)** - Unit tests for the application presentation layer 

## Procedures

| Procedure | Description |
| - | - | 
| [Setup](./Docs/Procedures/Setup/README.md) | Steps to run post clone of the template to setup and run the application |
| [Running The App](./Docs/Procedures/RunningTheApp/README.md) | Steps necessary to run the application |
| [Code Evaluation](./Docs/Procedures/CodeEvaluation/README.md) | Metrics to evaluate the code |
| [Db Backup](./Docs/Procedures/DbBackup/README.md) | Steps to backup the database |
| [Db Restore](./Docs/Procedures//DbBackup/README.md) | Steps to restore a backup to the database |
| [Get A API Token](./Docs/Procedures/GetAApiToken/README.md) | Steps to get a API token |