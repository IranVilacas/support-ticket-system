FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY SupportTicket.Api/SupportTicket.Api.csproj SupportTicket.Api/
RUN dotnet restore SupportTicket.Api/SupportTicket.Api.csproj
COPY SupportTicket.Api/ SupportTicket.Api/
RUN dotnet publish SupportTicket.Api/SupportTicket.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SupportTicket.Api.dll"]
