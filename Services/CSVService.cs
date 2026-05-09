using CsvHelper;
using System.Globalization;
using System.Text;

namespace GreenswampSite.Services
{
    public interface ICsvService
    {
        Task SaveContactAsync(string name, string email, string topic, string message);
    }

    public class CsvService : ICsvService
    {
        private readonly ILogger<CsvService> _logger;
        private readonly string _filePath;

        public CsvService(ILogger<CsvService> logger)
        {
            _logger = logger;
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "contacts.csv");
        }

        public async Task SaveContactAsync(string name, string email, string topic, string message)
        {
            var fileExists = File.Exists(_filePath);
            var record = new ContactCsvRecord
            {
                Timestamp = DateTime.Now,
                Name = name,
                Email = email,
                Topic = topic,
                Message = message
            };

            using (var writer = new StreamWriter(_filePath, append: true, Encoding.UTF8))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                if (!fileExists)
                    csv.WriteHeader<ContactCsvRecord>();
                await csv.NextRecordAsync();
                csv.WriteRecord(record);
                await csv.NextRecordAsync();
            }
        }
    }

    public class ContactCsvRecord
    {
        public DateTime Timestamp { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}