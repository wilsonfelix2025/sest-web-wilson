#!/bin/bash
set -e

echo "Substituindo variáveis no main.*.js com SERVER_URL=${SERVER_URL} e APP_URL=${APP_URL}"

# Caminho onde estão os arquivos Angular compilados
TARGET_DIR=ClientApp/dist

find "$TARGET_DIR" -type f -name "main.*.js" -exec \
  sed -i "s|serverUrl: *'[^']*'|serverUrl: '${SERVER_URL}'|g; s|appUrl: *'[^']*'|appUrl: '${APP_URL}'|g" {} \;

# Inicia a aplicação
exec dotnet SestWeb.Api.dll
