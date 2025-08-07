# [Підхід із використанням контролерів](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-8.0&tabs=visual-studio)

Це більш стандартний підхід для створення API і більшість вже написаних серверів використовують як раз цей підхід, саме тому що [minimal api](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api?view=aspnetcore-8.0&tabs=visual-studio) з'явився тільки в [.Net 6](https://github.com/dotnet/docs/blob/main/docs/core/whats-new/dotnet-6.md) і до цього не було інших варіантів.

Цей підід вимагає створення класу, який має бути успадкований від спеціального класу [ControllerBase](https://learn.microsoft.com/en-us/dotnet/api/system.web.mvc.controllerbase?view=aspnet-mvc-5.2) і також методи мають бути поміченими спеціальними атрибутами, щоб ASP.Net зміг знайти і запам'ятати ці методи і як передавати в них дані.

[WeatherForecastController](./Controllers/WeatherForecastController.cs)