FROM mcr.microsoft.com/dotnet/sdk:8.0
COPY . .
RUN dotnet publish Gateway -c Release -o /app
WORKDIR /app
EXPOSE 8080
ENTRYPOINT ["dotnet", "Gateway.dll"]