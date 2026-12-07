@echo off
chcp 65001 >nul
setlocal enabledelayedexpansion

:: --- ПРОВЕРКА: ЕСТЬ ЛИ ФАЙЛ РЕШЕНИЯ (.sln) ---
set "SlnFound="
for %%f in (*.sln) do set "SlnFound=%%f"

if not defined SlnFound (
    echo [ОШИБКА] В текущей папке нет файла .sln!
    echo Запустите батник в папке вашего Спринта.
    pause
    exit /b
)

set "BaseName=Tyuiu.ShakinVV"

echo ========================================================
echo АВТОМАТИЧЕСКОЕ СОЗДАНИЕ ПРОЕКТОВ (SPRINT 6 / WINFORMS)
echo ========================================================
echo.
echo ВНИМАНИЕ! Убедитесь, что Visual Studio ЗАКРЫТА перед запуском!
echo.
pause

set /p Sprint="Введите номер Спринта (например, 6): "
set /p Task="Введите номер Задания (например, 0): "
set /p Variant="Введите номер Варианта (например, 19): "

set "SprintStr=Sprint%Sprint%"
set "TaskStr=Task%Task%"
set "VarStr=V%Variant%"

set "SolutionFolder=%TaskStr%"
set "ProjectName=%BaseName%.%SprintStr%.%TaskStr%.%VarStr%"

echo.
echo Создаем проекты для: %ProjectName% в папке %SolutionFolder%
echo.

:: --- СОЗДАЕМ ПРОЕКТЫ ---
dotnet new classlib -n "%ProjectName%.Lib" -f net8.0 --force >nul
dotnet new winforms -n "%ProjectName%" -f net8.0 --force >nul
dotnet new mstest -n "%ProjectName%.Test" -f net8.0 --force >nul

:: --- ДОБАВЛЯЕМ В SLN ---
echo Добавление проектов в решение...
dotnet sln ".\%SlnFound%" add "%ProjectName%.Lib\%ProjectName%.Lib.csproj" --solution-folder "%SolutionFolder%" >nul
dotnet sln ".\%SlnFound%" add "%ProjectName%\%ProjectName%.csproj" --solution-folder "%SolutionFolder%" >nul
dotnet sln ".\%SlnFound%" add "%ProjectName%.Test\%ProjectName%.Test.csproj" --solution-folder "%SolutionFolder%" >nul

:: --- ССЫЛКИ ---
echo Настройка ссылок между проектами...
dotnet add "%ProjectName%\%ProjectName%.csproj" reference "%ProjectName%.Lib\%ProjectName%.Lib.csproj" >nul
dotnet add "%ProjectName%.Test\%ProjectName%.Test.csproj" reference "%ProjectName%.Lib\%ProjectName%.Lib.csproj" >nul

:: --- ПЕРЕИМЕНОВАНИЕ LIB ---
echo Настройка библиотеки классов...
ren "%ProjectName%.Lib\Class1.cs" "DataService.cs"
powershell -Command "(Get-Content -Raw '%ProjectName%.Lib\DataService.cs') -replace 'class Class1', 'class DataService' | Set-Content '%ProjectName%.Lib\DataService.cs' -Encoding UTF8"

:: --- ПЕРЕИМЕНОВАНИЕ WINFORMS ---
echo Настройка главной формы (FormMain)...
ren "%ProjectName%\Form1.cs" "FormMain.cs"
ren "%ProjectName%\Form1.Designer.cs" "FormMain.Designer.cs"
ren "%ProjectName%\Form1.resx" "FormMain.resx"

:: Меняем код внутри файлов формы (добавлен -Raw для сохранения переносов строк)
powershell -Command "(Get-Content -Raw '%ProjectName%\FormMain.cs') -replace 'class Form1', 'class FormMain' | Set-Content '%ProjectName%\FormMain.cs' -Encoding UTF8"
powershell -Command "(Get-Content -Raw '%ProjectName%\FormMain.Designer.cs') -replace 'class Form1', 'class FormMain' | Set-Content '%ProjectName%\FormMain.Designer.cs' -Encoding UTF8"
powershell -Command "(Get-Content -Raw '%ProjectName%\Program.cs') -replace 'new Form1\(\)', 'new FormMain()' | Set-Content '%ProjectName%\Program.cs' -Encoding UTF8"

:: --- ПЕРЕИМЕНОВАНИЕ ТЕСТА ---
echo Настройка тестового модуля...
if exist "%ProjectName%.Test\UnitTest1.cs" (
    ren "%ProjectName%.Test\UnitTest1.cs" "DataServiceTest.cs"
    powershell -Command "(Get-Content -Raw '%ProjectName%.Test\DataServiceTest.cs') -replace 'class UnitTest1', 'class DataServiceTest' | Set-Content '%ProjectName%.Test\DataServiceTest.cs' -Encoding UTF8"
)
if exist "%ProjectName%.Test\Test1.cs" (
    ren "%ProjectName%.Test\Test1.cs" "DataServiceTest.cs"
    powershell -Command "(Get-Content -Raw '%ProjectName%.Test\DataServiceTest.cs') -replace 'class Test1', 'class DataServiceTest' | Set-Content '%ProjectName%.Test\DataServiceTest.cs' -Encoding UTF8"
)

echo.
echo ========================================================
echo ГОТОВО! Можно открывать Visual Studio.
echo ========================================================
pause