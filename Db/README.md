## Db
Database related documentation and scripts.

## Design Guidelines
The following guidelines were followed:

* Follow a code first database implementation.
* Data should be easy to store and retried from the database
* Databaes should allow for rollbacks
* Based on the above guidelines MongoDB was initially selected as the database for this project. After attempting to use MongoDB locally implementing rollbacks was problematic so an alternative database was choosen called DocumentDB.