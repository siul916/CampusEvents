FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY . .
RUN test -f /app/CampusEvents.dll
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "CampusEvents.dll"]
