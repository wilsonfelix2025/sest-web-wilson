#Projeto sem nome

##Dependências de software

1. Baixar o Node.js 20.19.2 zip (Windows x64)

	node -v (Execute esse comando para ver se já possui a instalação do Node.js. Caso não tenha siga esses comandos abaixo) 

	Invoke-WebRequest -Uri "https://nodejs.org/dist/v20.19.2/node-v20.19.2-win-x64.zip" -OutFile "$env:USERPROFILE\Downloads\node-v20.19.2-win-x64.zip"


2. Extrair o ZIP para uma pasta (ex: C:\NodeJS)

	Expand-Archive -Path "$env:USERPROFILE\Downloads\node-v20.19.2-win-x64.zip" -DestinationPath "C:\NodeJS"


3. Adicionar o Node.js ao PATH (para uso global)

	$nodePath = "C:\NodeJS\node-v20.19.2-win-x64"[Environment]::SetEnvironmentVariable("Path", $env:Path + ";$nodePath", [EnvironmentVariableTarget]::Machine)

4. Reinicie o PowerShell ou execute este comando para carregar a nova variável

	$env:Path += ";C:\NodeJS\node-v20.19.2-win-x64"

5. Verifique a instalação

	node -v
	npm -v
	
	
	

	Saídas esperadas:
	
	v20.19.2
	<versão do npm correspondente>

6. Instalando o angular cli/9.1.13

	✅ Passo 1 — Verificar se o Angular CLI está instalado
	  
	  ng version
	 	
	 	🔹 Se aparecer algo como ng : O termo 'ng' não é reconhecido..., então o Angular CLI não está instalado.
	 
	 	🔹 Se aparecer a versão, você verá algo assim:
	 	
	 		Ex.: Angular CLI: 19.2.2
	 			 Node: 20.19.2
	 			 
	✅ Passo 2 — Instalar o Angular CLI globalmente (caso não esteja)
	
	  npm install -g @angular/cli@9.1.13
	
	✅ Passo 3 — Verificar se foi instalado corretamente
	
	  ng version
	  
7. Instalando as dependências do Projeto

	✅ Passo 1 — Dentro da pasta do projeto que no meu caso fica em "C:\Temp\git-puc\sestweb\src\SestWeb.Api\ClientApp" e execute o seguinte comando:

	  npm install --legacy-peer-deps
	
8. Configurando a conexão com o MongoDB

    ✅ Passo 1 — Nessa etapa você precisa definir onde esta o DB do sistema. Pode ser um montado em containner ou em outro lugar. Dentro da Solution/Projeto.Api existe um arquivo chamado "autofac.Development.json", edite a linha colocando "ConnectionString": "mongodb://host.docker.internal:27017,". Nesse exemplo ele está configurado 				para usar um banco rodando no meu Docker Desktop, altere de acordo com sua necessidade!
	
9. Definindo projeto de inicialização

	Agora com o visual studio aberto no projeto, click com o botão direito do mouse no "Projeto.Api". Procure a opção "Definir como Projeto de Inicialização". Pronto!!! Só escolher qual o Build deseja executar no Visual Studio e mandar rodar...