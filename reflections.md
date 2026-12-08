I have created a .net10 minimal api project to support the kyc aggregate service task.
The template is suitable as there are only one endpoint to be created.
For loggning I am using built in Ilogger, loggning common errors to the console, configured to not display ssn in the output.

The services are scoped in program.cs for use with dependency injection. 

For persistent storage I am using SQLite as it can preserve data even if the application is restarted. In a production environment it can easily be replaced with SQL Server. By using Entity Framework as an ORM to perform the database operations I can use the same code independent of the database.

The HTTP client is configured to fetch data from the external api.

The system uses a data mapper to map external data into the aggregated data model that is saved to database. The json options configured in program.cs handles the different propery namings. 
I am using Record instead of Class as it contains valuebased comparison and is made to hold data.

The KycAggregationService implements the funktionality requested, it will return the aggredated customer info from the database if it is already stored. Otherwise it will call the external api to get customer data before storing the aggregated customer inside its own SQLite database. 
Lösningen hanterar dubbla inserts till databasen men inte dubbla slagningar mot det externa api:et om sökning skulle ske efter samma ännu ej lagrade ssn/customer. För att hantera detta skulle man kunna införa en singelton med låsning av ssn så att endast första requesten hämtar externa data. 

The Test project is testning the KycDataMapper.
It does not depend on any external services or database calls and it contains central logic for customer data which makes it suitable for testning.

 


