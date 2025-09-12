using System.Text;
using Domain;
using Microsoft.EntityFrameworkCore;
using Server.Data;

public class ShortUrlService : IShortUrlService
{
    private readonly ApplicationDbContext _context;
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int ShortCodeLength = 6;
    private readonly Random _random = new();

    public ShortUrlService(ApplicationDbContext context)
    {
        _context = context;
    }

    //public ShortUrlEntity Create(string url)
    //{
    //    string code;

    //    // Генерация уникального кода
    //    do
    //    {
    //        code = GenerateShortCode();
    //    } while (_context.ShortUrls.Any(x => x.ShortenedUrl == code));

    //    var entity = new ShortUrlEntity
    //    {
    //        Url = url,
    //        ShortenedUrl = code
    //    };

    //    _context.ShortUrls.Add(entity);
    //    _context.SaveChanges();

    //    return entity;
    //}

    public ShortUrlEntity Create(string Name1, DateTime DateOfBirth1, bool Married1, string Phone1, decimal Salary1)
    {

        var entity = new ShortUrlEntity
        {
            Name = Name1,
            DateOfBirth = DateOfBirth1,
            Married = Married1,
            Phone = Phone1,
            Salary = Salary1
        };

        _context.ShortUrls.Add(entity);
        _context.SaveChanges();

        return entity;
    }

    //public ShortUrlEntity? GetByShortenedUrl(string shortenedUrl)
    //{
    //    return _context.ShortUrls
    //        .AsNoTracking()
    //        .FirstOrDefault(x => x.ShortenedUrl == shortenedUrl);
    //}

    public IReadOnlyCollection<ShortUrlEntity> GetAll()
    {
        return _context.ShortUrls
            .AsNoTracking()
            .ToList();
    }

    private string GenerateShortCode()
    {
        var sb = new StringBuilder(ShortCodeLength);
        for (int i = 0; i < ShortCodeLength; i++)
        {
            sb.Append(Alphabet[_random.Next(Alphabet.Length)]);
        }
        return sb.ToString();
    }

    public void Remove(int id)
    {
        var urlEntity = _context.ShortUrls.Find(id);
        if (urlEntity is not null)
        {
            _context.ShortUrls.Remove(urlEntity);
            _context.SaveChanges();
        }
    }
}