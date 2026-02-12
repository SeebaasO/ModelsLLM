using System.Data;

namespace ChatGPT.Repository.IRepository
{
    public interface ISqlFactoryRepository
    {
        bool BulkInsert(DataTable dataTable, string table);

        bool ExecuteQuery(string query);

        DataTable ExecuteSelect(string query);
    }
}
