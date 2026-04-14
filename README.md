# Технологии разработки приложений на базе фреймворков. Задание № 3.
## Выполнил: Еремин Кирилл Денисович, ЭФБО-10-23

### Запуск
```bash
cd Task3

// Если решение еще не собрано
dotnet build

// Если решение собрано
dotnet restore

dotnet run
```
```bash
// Запуск тестов
cd Task3.Tests

dotnet test
```

В данном проекте реализована веб-служба на ASP.NET Core с поддержкой гибкой конфигурации и базовой защитой от некорректных и вредоносных запросов.

Проект демонстрирует:
1. загрузку конфигурации из нескольких источников
2. управление приоритетом настроек
3. раннюю валидацию конфигурации (fail fast)
4. защиту от несанкционированных источников (CORS)
5. ограничение частоты запросов (rate limiting)
6. использование защитных HTTP-заголовков
7. поддержку двух режимов работы (dev / prod)

### Рабочий цикл:
При запуске выполняются следующие шаги:
1. Читается конфигурация из appsettings.json
2. Переопределяются значения из переменных окружения
3. Переопределяются значения из аргументов командной строки
4. Выполняется валидация конфигурации
5. При ошибке конфигурации приложение завершает работу
6. Регистрируются сервисы в DI контейнере
7. Запускается веб-сервер
8. Каждый запрос проходит через middleware:
* проверка rate limit
* проверка origin
* добавление защитных заголовков

### Паттерны:
1. Configuration Pattern
Где используется:
```
ConfigService
```

Суть:

Централизованное управление настройками приложения.

2. Factory
Где используется:
```
ConfigService.Load()
```

Суть:

Создание объекта конфигурации с инкапсуляцией логики.

3. Middleware Pattern
Где используется:
```
SecurityMiddleware
```

Суть:

Обработка запросов через цепочку промежуточных обработчиков.

4. Dependency Injection (DI)
Где используется:
```
builder.Services.AddSingleton(...)
```

Суть:

Зависимости передаются через контейнер.

5. Singleton
Где используется:
```
Config и RateLimiterService
```

Суть:

Один экземпляр используется во всём приложении.

6. Guard / Fail Fast
Где используется:
```
Validate()
```

Суть:

Приложение сразу завершает работу при некорректной конфигурации.

Решает:

* запуск в небезопасном состоянии

7. Separation of Concerns
```
ConfigService - конфигурация  
Middleware - безопасность  
Controllers - API  
Services - логика  
Tests - проверка  
```

### Пример запуска:
```bash
PS C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3.Tests> cd ../Task3      
PS C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3> dotnet run 
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(10,19): warning CS8618: свойство
 "Mode", не допускающий значения NULL, должен содержать значение, отличное от NULL, при выходе из конструктора. Рассмотри
те возможность добавления модификатора "required" или объявления значения свойство, допускающего значение NULL. [C:\Users
\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(11,25): warning CS8618: свойство
 "AllowedOrigins", не допускающий значения NULL, должен содержать значение, отличное от NULL, при выходе из конструктора.
 Рассмотрите возможность добавления модификатора "required" или объявления значения свойство, допускающего значение NULL.
 [C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(23,13): warning CS8602: Разымено
вание вероятной пустой ссылки. [C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(27,13): warning CS8602: Разымено
вание вероятной пустой ссылки. [C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(32,17): warning CS8602: Разымено
вание вероятной пустой ссылки. [C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(35,17): warning CS8602: Разымено
вание вероятной пустой ссылки. [C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(38,18): warning CS8604: Возможно
, аргумент-ссылка, допускающий значение NULL, для параметра "config" в "void ConfigService.Validate(AppConfig config)". [
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Middleware\SecurityMiddleware.cs(22,37): warning CS8604: В
озможно, аргумент-ссылка, допускающий значение NULL, для параметра "ip" в "bool RateLimiterService.IsAllowed(string ip)".
 [C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Task3.csproj]
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5000/ - - -
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5000/ - 404 0 - 72.1418ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[16]
      Request reached the end of the middleware pipeline without being handled by application code. Request path: GET http://localhost:5000/, Response status code: 404
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5000/items - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'ItemsController.Get (Task3)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Get", controller = "Items"}. Executing controller action with signature Microsoft.AspNetCore.Mvc.IActionResult Get() on controller ItemsController (Task3).
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type '<>f__AnonymousType0`1[[System.String[], System.Private.CoreLib, Version=8.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action ItemsController.Get (Task3) in 78.2251ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'ItemsController.Get (Task3)'
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      Connection id "0HNKPUTRGREVU", Request id "0HNKPUTRGREVU:00000002": An unhandled exception was thrown by the application.
      System.InvalidOperationException: Headers are read-only, response has already started.
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpHeaders.ThrowHeadersReadOnlyException()
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpHeaders.Microsoft.AspNetCore.Http.IHeaderDictionary.set_Item(String key, StringValues value)
         at SecurityMiddleware.Invoke(HttpContext context) in C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Middleware\SecurityMiddleware.cs:line 39
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpProtocol.ProcessRequests[TContext](IHttpApplication`1 application)
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5000/items - 200 - application/json;+charset=utf-8 235.5242ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5000/services - - -
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5000/services - 404 0 - 6.0886ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[16]
      Request reached the end of the middleware pipeline without being handled by application code. Request path: GET http://localhost:5000/services, Response status code: 404
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5000/items - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'ItemsController.Get (Task3)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Get", controller = "Items"}. Executing controller action with signature Microsoft.AspNetCore.Mvc.IActionResult Get() on controller ItemsController (Task3).
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type '<>f__AnonymousType0`1[[System.String[], System.Private.CoreLib, Version=8.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action ItemsController.Get (Task3) in 2.8487ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'ItemsController.Get (Task3)'
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      Connection id "0HNKPUTRGREVT", Request id "0HNKPUTRGREVT:00000002": An unhandled exception was thrown by the application.
      System.InvalidOperationException: Headers are read-only, response has already started.
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpHeaders.ThrowHeadersReadOnlyException()
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpHeaders.Microsoft.AspNetCore.Http.IHeaderDictionary.set_Item(String key, StringValues value)
         at SecurityMiddleware.Invoke(HttpContext context) in C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Middleware\SecurityMiddleware.cs:line 39
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.HttpProtocol.ProcessRequests[TContext](IHttpApplication`1 application)
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5000/items - 200 - application/json;+charset=utf-8 14.3281ms
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
PS C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3> cd ../Task3.Tests
PS C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3.Tests> dotnet test
Восстановление завершено (0,9 с)
  Task3 net8.0 успешно выполнено с предупреждениями (8) (5,5 с) → C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\bin\Debug\net8.0\Task3.dll
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(10,19): warning CS8618: свойство "Mode", не допускающий значения NULL, должен содержать значение, отличное от NULL, при выходе из конструктора. Рассмотрите возможность добавления модификатора "required" или объявления значения свойство, допускающего значение NULL.
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(11,25): warning CS8618: свойство "AllowedOrigins", не допускающий значения NULL, должен содержать значение, отличное от NULL, при выходе из конструктора. Рассмотрите возможность добавления модификатора "required" или объявления значения свойство, допускающего значение NULL.
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(23,13): warning CS8602: Разыменование вероятной пустой ссылки.
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(27,13): warning CS8602: Разыменование вероятной пустой ссылки.
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(32,17): warning CS8602: Разыменование вероятной пустой ссылки.
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(35,17): warning CS8602: Разыменование вероятной пустой ссылки.
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Services\ConfigService.cs(38,18): warning CS8604: Возможно, аргумент-ссылка, допускающий значение NULL, для параметра "config" в "void ConfigService.Validate(AppConfig config)".
    C:\Users\Kiril\Documents\GitHub\framework_task3_EreminKD\Task3\Middleware\SecurityMiddleware.cs(22,37): warning CS8604: Возможно, аргумент-ссылка, допускающий значение NULL, для параметра "ip" в "bool RateLimiterService.IsAllowed(string ip)".
  Task3.Tests net8.0 успешно выполнено (1,1 с) → bin\Debug\net8.0\Task3.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.5.0.1+5ebf84cd75 (64-bit .NET 8.0.25)
[xUnit.net 00:00:00.10]   Discovering: Task3.Tests
[xUnit.net 00:00:00.15]   Discovered:  Task3.Tests
[xUnit.net 00:00:00.16]   Starting:    Task3.Tests
[xUnit.net 00:00:00.35]   Finished:    Task3.Tests
  Task3.Tests (тест) net8.0 успешно выполнено (1,6 с)

Сводка теста: всего: 2; сбой: 0; успешно: 2; пропущено: 0; длительность: 1,5 с
Сборка успешно выполнено с предупреждениями (8) через 9,8 с
```