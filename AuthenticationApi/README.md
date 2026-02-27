## First step
### Create docker SQL Server image with following command:
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Pass1" -p 1433:1433 -d mcr.microsoft.com/azure-sql-edge

## CURL Steps

# Store jwt token in a variable

TOKEN="YOUR_JWT_TOKEN"

# API Users

http://localhost:5113/api/users/profilewithtoken?token=

curl -X GET http://localhost:5113/api/users -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json"

# API Projects

GET /api/projects
curl -X GET "https://localhost:5113/api/projects" \
-H "Authorization: Bearer $TOKEN" \
-H "Content-Type: application/json"

GET /api/projects/{id}
curl -X GET "https://localhost:5113/api/projects/1" \
-H "Authorization: Bearer $TOKEN" \
-H "Content-Type: application/json"

curl -X GET "https://localhost:5113/api/projects/1?includeUsers=true" \
 -H "Authorization: Bearer $TOKEN" \
 -H "Content-Type: application/json"

POST /api/projects
curl -X POST "https://localhost:5113/api/projects" \
 -H "Authorization: Bearer $TOKEN" \
 -H "Content-Type: application/json" \
 -d '{
"name": "New Project",
"coordinates": "[[233,2323], [2323,2323]]]"
}'

PUT /api/projects/{id}
curl -X PUT "https://localhost:5113/api/projects/1" \
 -H "Authorization: Bearer $TOKEN" \
 -H "Content-Type: application/json" \
 -d '{
"name": "Updated Project Name",
"coordinates": "{\"lat\": 34.0522, \"lng\": -118.2437}"
}'

DELETE /api/projects/{id}
curl -X DELETE "https://localhost:5113/api/projects/1" \
 -H "Authorization: Bearer $TOKEN"

# API Status

GET /api/auth/status
curl -X GET "https://localhost:5113/api/auth/status" \
 -H "Content-Type: application/json"

# API Auth

GET /api/auth/users
curl -X GET "https://localhost:5113/api/auth/users" \
 -H "Authorization: Bearer $TOKEN" \
 -H "Content-Type: application/json"

POST /api/auth/register
curl -X POST "https://localhost:5113/api/auth/register" \
 -H "Content-Type: application/json" \
 -d '{
"email": "john@example.com",
"password": "P@ssw0rd123!",
"firstName": "John",
"lastName": "Doe"
}'

Response:

{
"token": "...",
"firstName": "John",
"lastName": "Doe",
"email": "john@example.com",
"message": "Registration successful"
}

POST /api/auth/login
curl -X POST "https://localhost:5113/api/auth/login" \
 -H "Content-Type: application/json" \
 -d '{
"email": "john@example.com",
"password": "P@ssw0rd123!"
}'
{
"token": "...",
"firstName": "John",
"lastName": "Doe",
"email": "john@example.com"
}

GET /api/auth/profile
curl -X GET "http://localhost:5113/api/auth/profile" \
 -H "Authorization: Bearer $TOKEN"

GET /api/auth/profilewithtoken?token=YOUR_JWT_TOKEN
curl -X GET "http://localhost:5113/api/auth/profilewithtoken?token=$TOKEN"

# API Project Users

POST /api/projectUsers
curl -X POST "http://localhost:5113/api/projectuUsers" \
-H "Authorization: Bearer $TOKEN" \
-H "Content-Type: application/json" \
-d '{
"UserId": "HASH",
"ProjectId": "1",
"Permission": 2
}'

curl -X DELETE "http://localhost:5113/api/projectUsers/userId/projectId" \
 -H "Authorization: Bearer $TOKEN"

curl -X GET "http://localhost:5113/api/projectUsers" \  
 -H "Authorization: Bearer $TOKEN"

curl -v -X PUT "http://localhost:5113/api/projectUsers/018dfb04-e753-42d4-8bfa-e07a59878f04/3" \
-H "Authorization: Bearer $TOKEN" \
-H "Content-Type: application/json" \
-d '{
"Permission": 1
}'


## Migration Steps

dotnet add package Microsoft.EntityFrameworkCore  
dotnet add package Microsoft.EntityFrameworkCore.SqlServer  
dotnet add package Microsoft.EntityFrameworkCore.Tools  
dotnet tool install --global dotnet-ef  
dotnet ef migrations add InitialCreate add first migration  
dotnet ef migrations add AddLoginTable #run this command after having Models/Login.cs class added  
dotnet ef migrations add MigrationName	Create migration  
dotnet ef database update	Apply migration  
dotnet ef migrations remove	Remove last migration  
dotnet ef database update PreviousMigrationName	Roll back  

## Packages added

dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 10.0.3  
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 10.0.3  
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.3  
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.3   
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.3  
dotnet add package AutoMapper --version 16.0.0  
dotnet add package Microsoft.AspNetCore.OpenApi --version 10.0.2  
dotnet add package Swashbuckle.AspNetCore --version 10.1.4  
dotnet add package AspNetCore.HealthChecks.SqlServer --version 9.0.0  
dotnet add package Microsoft.Data.SqlClient --version 6.1.1  

## Documentation API

http://localhost:5113/swagger/index.html  