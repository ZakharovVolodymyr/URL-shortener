using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    //public class ShortUrlEntity
    //{
    //    public int? Id { get; set; }
    //    public string Url { get; set; } = null!;
    //    public string ShortenedUrl { get; set; } = null!;

    //    public override string ToString() => $"{Id}. {Url} - https://localhost:7189/go/{ShortenedUrl}";
    //}

    public class ShortUrlEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool Married { get; set; }
        public string Phone { get; set; }
        public decimal Salary { get; set; }

        public override string ToString() => $"{Id}. {Name}, {DateOfBirth}, {Married}, {Phone}, {Salary}";
    }

}
public interface IShortUrlService
{
    ShortUrlEntity Create(string Name, DateTime DateOfBirth, bool Married, string Phone, decimal Salary);
    //ShortUrlEntity? GetByShortenedUrl(string shortenedUrl);
    IReadOnlyCollection<ShortUrlEntity> GetAll();
    void Remove(int id);
}