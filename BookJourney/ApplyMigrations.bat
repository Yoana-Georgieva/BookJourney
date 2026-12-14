@echo off
chcp 65001 >nul
cd /d "%~dp0BookJourney"
echo Прилагане на миграции...
dotnet ef database update
if %errorlevel% equ 0 (
    echo Миграциите са приложени успешно!
) else (
    echo Грешка при прилагане на миграциите. Проверете конфигурацията.
)
pause
