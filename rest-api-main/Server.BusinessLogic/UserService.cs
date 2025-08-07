using Domain;
using Server.Data;
using Microsoft.EntityFrameworkCore;

namespace Server.BusinessLogic;

public interface IUserService
{
    /// <summary>
    /// Adds forecast to the collection and returns the id of the added forecast.
    /// </summary>
    /// <param name="forecast">The forecast that needs to be added</param>
    /// <returns>ID of the created forecast</returns>
    User Add(User forecast);
    
    /// <summary>
    /// Removes forecast from the collection.
    /// </summary>
    /// <param name="id">ID of forecast that needs to be removed</param>
    void Remove(int id);
    
    /// <summary>
    /// Replaces the forecast with the same ID with the new forecast.
    /// </summary>
    /// <param name="forecast">The forecast to replace</param>
    void Update(User forecast);
    
    /// <summary>
    /// Retrieves the forecast with the specified ID.
    /// </summary>
    /// <param name="id">ID of the forecast to be retrieved</param>
    /// <returns>The forecast if it's found, null otherwise</returns>
    User? Get(string login, string password);
    
    /// <summary>
    /// Retrieves all forecasts.
    /// </summary>
    /// <returns>Collection of forecasts</returns>
    IReadOnlyCollection<User> GetAll();
    
    /// <summary>
    /// Retrieves all forecasts under provided page.
    /// </summary>
    /// <param name="page">The page to retrieve forecasts from</param>
    /// <param name="pageSize">The page size to retrieve forecasts</param>
    /// <returns>Collection of forecasts</returns>
    IReadOnlyCollection<User> GetAll(int page, int pageSize);
}

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    private UserEntity ToEntity(User user)
    {
        return new UserEntity
        {
            Id = user.Id ?? 0, // Assuming a new user has a null or 0 ID
            Login = user.Login,
            Password = user.Password,
            IsConfirmed = user.IsConfirmed
        };
    }

    private User ToDomain(UserEntity entity)
    {
        return new User(entity.Login, entity.Password)
        {
            Id = entity.Id,
            IsConfirmed = entity.IsConfirmed
        };
    }

    /// <inheritdoc />
    public User Add(User user)
    {
        var userEntity = ToEntity(user);
        _context.Users.Add(userEntity);
        _context.SaveChanges();
        return ToDomain(userEntity);
    }

    /// <inheritdoc />
    public void Remove(int id)
    {
        var userEntity = _context.Users.Find(id);
        if (userEntity is not null)
        {
            _context.Users.Remove(userEntity);
            _context.SaveChanges();
        }
    }

    /// <inheritdoc />
    public void Update(User user)
    {
        var userEntity = _context.Users.Find(user.Id);
        if (userEntity is not null)
        {
            // You can use a mapping library like AutoMapper here for complex objects
            userEntity.Login = user.Login;
            userEntity.Password = user.Password;
            userEntity.IsConfirmed = user.IsConfirmed;

            _context.SaveChanges();
        }
    }

    /// <inheritdoc />
    public User? Get(string login, string password)
    {
        var users = _context.Users
        .AsNoTracking()
        .ToList();
        var domainUsers = users.Select(ToDomain).ToList();

        foreach (var user in domainUsers)
        {
            if (user.Login == login && user.Password == password)
            {
                return user;
            }
        }
        return null;
    }

    /// <inheritdoc />
    public IReadOnlyCollection<User> GetAll()
    {
        var users = _context.Users
        .AsNoTracking()
        .ToList();

        var domainUsers = users.Select(ToDomain).ToList();

        return domainUsers;
    }

    /// <inheritdoc />
    public IReadOnlyCollection<User> GetAll(int page, int pageSize)
    {
        return _context.Users
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(entity => ToDomain(entity))
            .ToList();
    }
}
public class UserEntity
{
    public int Id { get; set; }
    public string? Login { get; set; }
    public string? Password { get; set; }
    public bool IsConfirmed { get; set; }
}