#!/usr/bin/env bash
set -euo pipefail

echo "=========================================="
echo "  Запуск SocialMedsMock (.NET Core 3.1)"
echo "=========================================="
echo

DLL_PATH="./publish/SocialMedsMock.dll"

if ! command -v dotnet >/dev/null 2>&1; then
    echo "[ОШИБКА] .NET Runtime не найден!"
    echo "Установите .NET Core 3.1 Runtime и убедитесь, что dotnet добавлен в PATH."
    exit 1
fi

if [ ! -f "$DLL_PATH" ]; then
    echo "[ОШИБКА] Файл '$DLL_PATH' не найден!"
    echo "Сначала выполните сборку проекта: ./build.sh"
    exit 1
fi

echo "Запуск приложения..."
echo "Swagger UI: http://localhost:5000/"
echo "Для остановки нажмите Ctrl+C"
echo "=========================================="
echo

dotnet "$DLL_PATH"
