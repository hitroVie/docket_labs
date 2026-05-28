## Lab2

1. Строка подключения к БД передаётся в Compose через `environment`, например `ConnectionStrings__DefaultConnection=Host=db;Database=mydb;Username=postgres;Password=postgres`.

2. Volume для PostgreSQL нужен, чтобы данные базы сохранялись после перезапуска или удаления контейнера.

3. Команду внутри контейнера выполняют через `docker exec`, например `docker exec -it myapi-api-1 bash`.
