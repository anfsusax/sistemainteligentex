@echo off
setlocal enabledelayedexpansion

REM ===================================================================
REM Script de scaffold para SistemaInteligenteX
REM Backend: .NET 7 (Clean Architecture)
REM Frontend: Angular 14 (routing + scss)
REM Caminho base: G:\projetos\sistemasinteligentex
REM ===================================================================

REM === CONFIGURAÇÕES ===
set BASE_PATH=G:\projetos\sistemasinteligentex
set SOLUTION_NAME=SistemaInteligenteX
set API_PROJ=%SOLUTION_NAME%.API
set APP_PROJ=%SOLUTION_NAME%.Application
set DOMAIN_PROJ=%SOLUTION_NAME%.Domain
set INFRA_PROJ=%SOLUTION_NAME%.Infrastructure
set FRONTEND_FOLDER=cidadania-inteligente-web
set ANGULAR_CLI_VERSION=@14

echo ------------------------------------------------------------
echo Criando diretorios em %BASE_PATH%
echo ------------------------------------------------------------
if not exist "%BASE_PATH%" (
    mkdir "%BASE_PATH%"
)
cd /d "%BASE_PATH%"

REM Criar pastas backend e frontend
mkdir backend
mkdir frontend

cd backend

REM Criar solution
echo ------------------------------------------------------------
echo Criando solution %SOLUTION_NAME%
echo ------------------------------------------------------------
dotnet new sln -n %SOLUTION_NAME%

REM Criar projetos .NET 7
echo ------------------------------------------------------------
echo Criando projetos .NET 7 (API, Application, Domain, Infrastructure)
echo ------------------------------------------------------------
dotnet new webapi -n %API_PROJ% -f net7.0
dotnet new classlib -n %APP_PROJ% -f net7.0
dotnet new classlib -n %DOMAIN_PROJ% -f net7.0
dotnet new classlib -n %INFRA_PROJ% -f net7.0

REM Adicionar projetos à solution
echo ------------------------------------------------------------
echo Adicionando projetos à solution
echo ------------------------------------------------------------
dotnet sln add "%API_PROJ%\%API_PROJ%.csproj"
dotnet sln add "%APP_PROJ%\%APP_PROJ%.csproj"
dotnet sln add "%DOMAIN_PROJ%\%DOMAIN_PROJ%.csproj"
dotnet sln add "%INFRA_PROJ%\%INFRA_PROJ%.csproj"

REM Adicionar referências (clean architecture)
echo ------------------------------------------------------------
echo Configurando referencias entre projetos (API -> Application, Infrastructure; Application/Infrastructure -> Domain)
echo ------------------------------------------------------------
dotnet add "%APP_PROJ%\%APP_PROJ%.csproj" reference "%DOMAIN_PROJ%\%DOMAIN_PROJ%.csproj"
dotnet add "%INFRA_PROJ%\%INFRA_PROJ%.csproj" reference "%DOMAIN_PROJ%\%DOMAIN_PROJ%.csproj"
dotnet add "%API_PROJ%\%API_PROJ%.csproj" reference "%APP_PROJ%\%APP_PROJ%.csproj"
dotnet add "%API_PROJ%\%API_PROJ%.csproj" reference "%INFRA_PROJ%\%INFRA_PROJ%.csproj"

REM Instalar pacotes NuGet essenciais
echo ------------------------------------------------------------
echo Instalando pacotes NuGet (EF Core, Npgsql, Hangfire, Swagger, Design)
echo ------------------------------------------------------------
cd "%INFRA_PROJ%"
dotnet add package Microsoft.EntityFrameworkCore --version 7.*
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 7.*
dotnet add package Hangfire --version 1.7.*
dotnet add package Hangfire.PostgreSql --version 1.7.*
cd ..

cd "%API_PROJ%"
dotnet add package Swashbuckle.AspNetCore --version 6.*
dotnet add package Microsoft.EntityFrameworkCore.Design --version 7.*
cd ..

REM Criar pastas iniciais em cada projeto e adicionar arquivos basicos
echo ------------------------------------------------------------
echo Criando pastas iniciais (Domain/Entities, Application/Services, Infrastructure/Persistence)
echo ------------------------------------------------------------
cd "%DOMAIN_PROJ%"
mkdir Entities
echo // Placeholder: Entidades do dominio > Entities\Readme.txt
cd ..

cd "%APP_PROJ%"
mkdir Services
echo // Placeholder: Services > Services\Readme.txt
cd ..

cd "%INFRA_PROJ%"
mkdir Persistence
echo // Placeholder: Persistence (DbContext etc) > Persistence\Readme.txt
cd ..

cd "%API_PROJ%"
mkdir Controllers
echo // Placeholder: Controllers > Controllers\Readme.txt
cd ..

REM Voltar para pasta backend
cd ..

REM Inicializar git (opcional)
echo ------------------------------------------------------------
echo Inicializando repositório Git (opcional)
echo ------------------------------------------------------------
git init >nul 2>&1
echo bin/ > .gitignore
echo obj/ >> .gitignore
echo node_modules/ >> .gitignore
echo .vs/ >> .gitignore
echo appsettings.*.json >> .gitignore

REM === FRONTEND ===
echo ------------------------------------------------------------
echo Criando frontend Angular 14 em %BASE_PATH%\frontend\%FRONTEND_FOLDER%
echo ------------------------------------------------------------
cd "%BASE_PATH%\frontend"

REM tenta usar npx com angular CLI v14 para criar o projeto (usa @14 explicitamente)
npx -y @angular/cli@14 new %FRONTEND_FOLDER% --routing=true --style=scss --skip-git

cd "%FRONTEND_FOLDER%"

REM Instalar dependencias npm
echo ------------------------------------------------------------
echo Instalando dependencias npm (pode demorar um pouco)
echo ------------------------------------------------------------
npm install

REM Criar estrutura sugerida dentro do Angular
echo ------------------------------------------------------------
echo Criando pastas core, shared, features
echo ------------------------------------------------------------
cd src\app
mkdir core
mkdir shared
mkdir features
cd ../../..

REM Voltar para base
cd "%BASE_PATH%"

echo ------------------------------------------------------------
echo Scaffold finalizado!
echo Solution criada em: %BASE_PATH%\backend\%SOLUTION_NAME%.sln
echo Frontend criada em: %BASE_PATH%\frontend\%FRONTEND_FOLDER%
echo ------------------------------------------------------------
echo Proximos passos recomendados:
echo 1) Abrir a solution:  %BASE_PATH%\backend\%SOLUTION_NAME%.sln
echo 2) Configurar string de conexao em: %BASE_PATH%\backend\%API_PROJ%\appsettings.json
echo 3) Implementar AppDbContext em %BASE_PATH%\backend\%INFRA_PROJ%\Persistence
echo 4) Executar migrations (dotnet ef migrations add Initial -p %INFRA_PROJ% -s %API_PROJ%)
echo 5) Rodar backend: cd %BASE_PATH%\backend\%API_PROJ% && dotnet run
echo 6) Rodar frontend: cd %BASE_PATH%\frontend\%FRONTEND_FOLDER% && ng serve
echo ------------------------------------------------------------
pause
endlocal
