using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class ShortUrlEntity
    {
        public int? Id { get; set; }
        public string Url { get; set; } = null!;
        public string ShortenedUrl { get; set; } = null!;

        public override string ToString() => $"{Id}. {Url} - https://localhost:7189/go/{ShortenedUrl}";
    }

}
public interface IShortUrlService
{
    ShortUrlEntity Create(string url);
    ShortUrlEntity? GetByShortenedUrl(string shortenedUrl);
    IReadOnlyCollection<ShortUrlEntity> GetAll();
    void Remove(int id);
}