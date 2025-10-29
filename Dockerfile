#Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app


#Copiar todo el codigo y restaurar dependencias
COPY *.csproj .
RUN dotnet restore


COPY . .
RUN dotnet publish -c Release -o out 


#Etapa 2: Runtime
FROM  mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime 
WORKDIR /app
COPY --from=build /app/out .


#Puerto donde escucha la app (ajustarlo si se usa otro puerto)
EXPOSE 5000

ENTRYPOINT ["dotnet", "AppLogin.dll"]
