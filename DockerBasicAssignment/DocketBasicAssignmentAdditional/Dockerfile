
#Base layer
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

WORKDIR /app

#Bild layer
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY . .

#Restore dependencies

RUN dotnet restore

#build image

RUN dotnet build -c Release -o /app/build 

RUn dotnet publish -c Release -o /app/publish


#Final Image

FROM base AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet" , "DocketBasicAssignmentAdditional.dll"]


