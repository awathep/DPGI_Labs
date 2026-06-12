using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;

namespace WpfApp2laba3
{
    public class CalculationRecord
    {
        [Key]
        public int Id { get; set; }
        public string Expression { get; set; }
        public string Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CalculatorDbContext : DbContext
    {
        public CalculatorDbContext()
            : base("name=CalculatorDb")
        {
            var instance = System.Data.Entity.SqlServer.SqlProviderServices.Instance;
            try
            {
                var factory = typeof(System.Data.SQLite.SQLiteFactory);
            }
            catch { }
        }

        public DbSet<CalculationRecord> CalculationRecords { get; set; }
    }
}