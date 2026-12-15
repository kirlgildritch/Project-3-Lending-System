# Lending System documentation

This folder contains the project description and design diagrams prepared from the current C# source code and SQL migration scripts.

- [Project description](project-description.md)
- [Class diagram](class-diagram.md)
- [Use case diagram](use-case-diagram.md)
- [Entity relationship diagram](entity-relationship-diagram.md)

## Reading the ERD

The repository currently includes incremental SQL migration scripts, but not the initial database creation script or a database backup. The ERD therefore documents the entities and foreign-key relationships represented by the C# models and repository queries. Confirm table names, constraints, nullability, data types, and cardinalities against the actual `LendingSystemDB` before treating it as the final physical schema.
