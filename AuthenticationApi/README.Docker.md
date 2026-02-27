### Building and running your application

When you're ready, start your application by running:
`docker compose up --build`.

Your application will be available at http://localhost:8080.

### Deploying your application to the cloud

First, build your image, e.g.: `docker build -t myapp .`.
If your cloud uses a different CPU architecture than your development
machine (e.g., you are on a Mac M1 and your cloud provider is amd64),
you'll want to build the image for that platform, e.g.:
`docker build --platform=linux/amd64 -t myapp .`.

Then, push it to your registry, e.g. `docker push myregistry.com/myapp`.

Consult Docker's [getting started](https://docs.docker.com/go/get-started-sharing/)
docs for more detail on building and pushing.

### References
* [Docker's .NET guide](https://docs.docker.com/language/dotnet/)
* The [dotnet-docker](https://github.com/dotnet/dotnet-docker/tree/main/samples)
  repository has many relevant samples and docs.

## Steps:

# it will watch all changes in the folder defined in docker-compose.yml
docker compose watch

# this command will create a new sql server docker image on your macbook so you can connect using localhost
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Pass1" -p 1433:1433 -d mcr.microsoft.com/azure-sql-edge

# these packages are required to create migration on .net core
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design

# run sql command into docker sql server
first docker ps to get the docker server image id
docker exec -it docker_image_id bash #this command will log you to the shell as a standard user
docker exec -it -u root docker_image_id bash #this command will log you as a root


# below command will run sql script inside your sql server docker image or local mssql server
sqlcmd -S localhost,1433 -U sa -P 'YourStrong@Pass1' -C -Q "SELECT name FROM sys.databases" 

# insert values to login table
sqlcmd -S localhost,1433 -U sa -P 'YourStrong@Pass1' -C -Q "USE apidatabase;INSERT INTO logins(email, password) values('gerson', '123')"
