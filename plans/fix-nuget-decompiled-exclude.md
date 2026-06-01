# План: Убрать NuGet/MSB4006 ошибки от decompiled

## Проблема

C# Dev Kit автоматически обнаруживает `FontChanger\decompiled\` и находит там:
- `FontChanger\decompiled\System\System.csproj`
- `FontChanger\decompiled\System.Configuration\System.Configuration.csproj`
- и десятки других старых `.csproj` файлов

Эти файлы — декомпилированные сборки Mono/Unity, которые **не должны** участвовать в сборке мода. Они содержат `ProjectReference` друг на друга, что приводит к круговым зависимостям и ошибке `MSB4006`.

Рабочий проект использует `FontChanger\FontChanger.slnx`, где подключён только `FontChanger.csproj`. `dotnet build` через терминал уже работает корректно.

## Решение

Создать `.vscode\settings.json` с четырьмя настройками, которые заставят VS Code и C# Dev Kit игнорировать папку `decompiled`:

### 1. `dotnet.defaultSolution`
Указывает C# Dev Kit, какое решение использовать по умолчанию:
```json
"dotnet.defaultSolution": "FontChanger/FontChanger.slnx"
```

### 2. `files.exclude`
Скрывает папку `decompiled` из проводника VS Code (Explorer):
```json
"files.exclude": {
    "**/FontChanger/decompiled": true
}
```

### 3. `search.exclude`
Исключает файлы `decompiled` из глобального поиска:
```json
"search.exclude": {
    "**/FontChanger/decompiled": true
}
```

### 4. `files.watcherExclude`
Отключает слежение за изменениями в `decompiled` (watcher), что снижает нагрузку на процессор:
```json
"files.watcherExclude": {
    "**/FontChanger/decompiled/**": true
}
```

## Что НЕ делаем

- Не переименовываем и не удаляем `decompiled` — он остаётся доступным для чтения через `rg`/`dnSpy` при отладке.
- Не трогаем `FontChanger.csproj` — в нём уже есть `<Compile Remove="decompiled\**\*.cs" />`.
- Не трогаем `FontChanger.slnx` — он уже корректно указывает только на `FontChanger.csproj`.

## Тест-план

1. Создать `.vscode\settings.json` с указанными выше настройками.
2. Выполнить `Developer: Reload Window` в VS Code.
3. Проверить, что в PROBLEMS больше нет ошибок:
   - `MSBuild : круговая зависимость между целями...`
   - `Не удалось восстановить пакеты NuGet для решения.`
4. Выполнить в терминале:
   ```
   dotnet build FontChanger\FontChanger.csproj -c Release
   ```
   Ожидаемый результат: `0 errors, 0 warnings`.
5. Если C# Dev Kit закэшировал старое временное решение — выполнить `Developer: Reload Window` повторно.

## Архитектура решения

```mermaid
flowchart TD
    A[VS Code Workspace] --> B[C# Dev Kit]
    A --> C[File Watcher]
    A --> D[Search Provider]
    A --> E[Explorer View]

    B --> F[dotnet.defaultSolution]
    F --> G[FontChanger/FontChanger.slnx]
    G --> H[FontChanger.csproj only]

    C --> I[files.watcherExclude]
    I --> J[Игнорировать decompiled/**]

    D --> K[search.exclude]
    K --> L[Игнорировать decompiled]

    E --> M[files.exclude]
    M --> N[Скрыть decompiled]

    style G fill:#4CAF50,color:#fff
    style H fill:#4CAF50,color:#fff
    style J fill:#f44336,color:#fff
    style L fill:#f44336,color:#fff
    style N fill:#f44336,color:#fff
```

## Файл `.vscode\settings.json` (полное содержимое)

```json
{
    "dotnet.defaultSolution": "FontChanger/FontChanger.slnx",
    "files.exclude": {
        "**/FontChanger/decompiled": true
    },
    "search.exclude": {
        "**/FontChanger/decompiled": true
    },
    "files.watcherExclude": {
        "**/FontChanger/decompiled/**": true
    }
}