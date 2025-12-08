
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


COPY ["BlazorApp/BlazorApp.csproj", "BlazorApp/"]
COPY ["Lb2.DataBase/Lb2.DataBase.csproj", "Lb2.DataBase/"]


RUN dotnet restore "BlazorApp/BlazorApp.csproj"


COPY . .


WORKDIR "/src/BlazorApp"
RUN dotnet build "BlazorApp.csproj" -c Release -o /app/build


FROM build AS publish
RUN dotnet publish "BlazorApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 80

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_HTTPS_PORT=

ENTRYPOINT ["dotnet", "BlazorApp.dll"]