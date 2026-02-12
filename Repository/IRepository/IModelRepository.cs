using System.Data;

namespace ChatGPT.Repository.IRepository
{
    public interface IModelRepository
    {
        Task<DataTable> RequestChatGPT();
        Task<DataTable> RequestGemini();
        Task<DataTable> RequestOllama();
    }
}
