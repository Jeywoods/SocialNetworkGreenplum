using CsvHelper;
using GreenswampSite.Pages;
using System.Globalization;
using System.Text;

namespace GreenswampSite.Services
{
    public interface ICsvService
    {
        Task SaveContactAsync(ContactInput contact);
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

        public async Task SaveContactAsync(ContactInput contact)
        {
            var fileExists = File.Exists(_filePath);
            //преобразование данные для csv
            var record = new ContactCsvRecord
            {
                Timestamp = DateTime.Now,
                Name = contact.Name,
                Email = contact.Email,
                Topic = contact.Topic,
                Message = contact.Message
            };

            using (var writer = new StreamWriter(_filePath, append: true, Encoding.UTF8))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                if (!fileExists)
                    csv.WriteHeader<ContactCsvRecord>();
                //переходим на новую строку
                await csv.NextRecordAsync();
                //записываем данные
                csv.WriteRecord(record);
                //завершаем строчку
                await csv.NextRecordAsync();
            }
        }
    }

    public class ContactCsvRecord
    {
        public DateTime Timestamp { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Topic { get; set; }
        public string Message { get; set; }
    }
}