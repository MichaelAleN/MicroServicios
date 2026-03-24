FROM mcr.microsoft.com/dotnet/sdk:8.0
COPY . .
RUN dotnet publish CustomerService -c Release -o /app
WORKDIR /app
EXPOSE 8082
ENTRYPOINT ["dotnet", "CustomerService.dll"]