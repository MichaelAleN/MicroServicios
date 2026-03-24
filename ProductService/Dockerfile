FROM mcr.microsoft.com/dotnet/sdk:8.0
COPY . .
RUN dotnet publish ProductService -c Release -o /app
WORKDIR /app
EXPOSE 8081
ENTRYPOINT ["dotnet", "ProductService.dll"]