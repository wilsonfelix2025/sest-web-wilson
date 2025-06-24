FROM mcr.microsoft.com/dotnet/core/aspnet:2.1

WORKDIR /app

COPY build/ ./

EXPOSE 80

# Copia o script de entrada
COPY entrypoint.sh /entrypoint.sh
RUN chmod +x /entrypoint.sh

# Define o script como ponto de entrada
ENTRYPOINT ["/entrypoint.sh"]

