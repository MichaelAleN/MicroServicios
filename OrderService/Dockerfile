FROM mcr.microsoft.com/dotnet/sdk:8.0
COPY . .
RUN dotnet publish OrderService -c Release -o /app
WORKDIR /app
EXPOSE 8083
ENTRYPOINT ["dotnet", "OrderService.dll"]