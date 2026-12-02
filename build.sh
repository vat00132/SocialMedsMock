#!/usr/bin/env bash
set -euo pipefail

echo "=========================================="
echo "  Сборка проекта SocialMedsMock (.NET Core 3.1)"
echo "=========================================="
echo

PROJECT_PATH="./SocialMedsMock/SocialMedsMock.csproj"
CONFIG="Release"
OUTPUT_DIR="./publish"

if ! command -v dotnet >/dev/null 2>&1; then
    echo "[ОШИБКА] .NET SDK не найден!"
    echo "Установите .NET Core 3.1 SDK и убедитесь, что dotnet добавлен в PATH."
    exit 1
fi

echo "[1/4] Очистка предыдущих сборок..."
dotnet clean "$PROJECT_PATH" --configuration "$CONFIG" --verbosity quiet

echo "[2/4] Восстановление NuGet-пакетов..."
dotnet restore "$PROJECT_PATH" --verbosity quiet

echo "[3/4] Сборка проекта..."
dotnet build "$PROJECT_PATH" --configuration "$CONFIG" --no-restore --verbosity quiet

echo "[4/4] Публикация проекта в папку '$OUTPUT_DIR'..."
dotnet publish "$PROJECT_PATH" --configuration "$CONFIG" --no-build --output "$OUTPUT_DIR" --verbosity quiet

echo
echo "=========================================="
echo "  Сборка успешно завершена!"
echo "  Готовые файлы находятся в папке: $OUTPUT_DIR"
echo "=========================================="
