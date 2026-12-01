# RepairDesk

Навчальний WinForms-застосунок для обліку заявок сервісного центру. Дані зберігаються у файлі `repairdesk.json` поруч із програмою. Файл створюється під час першого запуску.

## Запуск

Потрібні Windows і .NET SDK 10 або новіший (із .NET 10 Desktop Runtime).

```powershell
dotnet run --project RepairDesk
```

```powershell
dotnet run --project RepairDesk.Tests
```

## Демонстраційні облікові записи

Пароль для всіх: `demo123`. Це тестові дані, не використовуйте їх у справжній системі.

| Роль | Пошта |
|---|---|
| Адміністратор | admin@repair.test |
| Майстер | master1@repair.test, master2@repair.test |
| Клієнт | client1@repair.test, client2@repair.test |

## Структура

- `RepairDesk.Core` — моделі та логіка
- `RepairDesk` — вікна WinForms
- `RepairDesk.Tests` — автотести без сторонніх бібліотек

## Правила роботи з Git

- Гілки створюємо від `develop`: `feature/KAN-<номер>-<короткий-опис>` або `fix/KAN-<номер>-<короткий-опис>`.
- Коміт починаємо з ключа задачі: `KAN-<номер>: що зроблено`.
- Зміни потрапляють у `develop` лише через Pull Request, який перевірив інший учасник.
- У `main` зливаємо тільки `develop` перед релізом.

## Команда

| Роль | Учасник |
|---|---|
| Фронтендер | Дяк |
=======
| Бекендер | Dukh |
