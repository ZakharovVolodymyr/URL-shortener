# REST API

Теоретична частина питання представлена в [Лекції №2](https://www.notion.so/2-HTTP-HTTPS-XML-JSON-REST-API-05e93cbfa414427ab2ab517a35fcb57f?pvs=4)

## Опис вебзастосунку

Даний проєкт це реалізація CRUD сервера для збереження і відображення прогнозу погоди. Реалізація найпростіша без авторизація і тд. Уся інформація зберігаціє в пам'яті комп'ютера, тобто після перезапуску серверу втрачається уся збережена інформація

## Структура проєкту

Проєкт представлений як 2 сервери ([один](./Server.Controllers/) працює за допомогою [контролерів](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-8.0&tabs=visual-studio), [другий](./Server.MinimalApi/) за допомогою [minimal api](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api?view=aspnetcore-8.0&tabs=visual-studio), реалізація яких дуже схоже із реалізацію серверів в [NodeJS](https://medium.com/@holasoymalva/how-to-make-your-first-rest-api-in-node-js-82c05fca9106) або в [Python](https://blog.stoplight.io/python-rest-api))

Окрім цього є приклад [клієнту](./Client/), який представлений у вигляді консольного застосунку

Також можна помітити два проєкти [Server.BusinessLogic](./Server.BusinessLogic/) та [Domain](./Domain/), які слугують бібліотеками для об'єднання певних данних задля уникнення дублювання коду
