using ChatGPT.Models.Response;
using ChatGPT.Repository.IRepository;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Managers;
using OpenAI.ObjectModels.RequestModels;
using OpenAI_API.Models;
using System.Data;
using System.Reflection;
using System.Text.Json;

namespace ChatGPT.Repository
{
    public class ModelRepository : IModelRepository
    {
        private readonly ISqlFactoryRepository _sqlFactoryRepository;
        private readonly IHttpClientFactory _clientFactory;
        private readonly Settings _settings;

        public ModelRepository(ISqlFactoryRepository sqlFactoryRepository, IHttpClientFactory clientFactory, IOptionsSnapshot<Settings> settings)
        {
            _sqlFactoryRepository = sqlFactoryRepository;
            _clientFactory = clientFactory;
            _settings = settings.Value;
        }

        #region "Gemini"
        public async Task<DataTable> RequestGemini()
        {
            DataTable dataTable = new();

            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("table_number", typeof(string));
            dataTable.Columns.Add("message_source", typeof(string));

            List<ReportQuery> queries = GetQueries();

            foreach (ReportQuery query in queries)
            {
                var request = new Dictionary<string, object>
                {
                    ["contents"] = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = $"{_settings.Promt} {query.query}" } }
                    }
                }
                };

                try
                {
                    HttpClient httpClient = _clientFactory.CreateClient();
                    var response = await httpClient.PostAsJsonAsync(
                        $"https://generativelanguage.googleapis.com/v1beta/models/{_settings.ModelGemini}:generateContent?key={_settings.ApiKeyGemini}",
                        request);


                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadFromJsonAsync<JsonElement>();

                    DataRow DataRow = dataTable.NewRow();

                    DataRow[0] = query.report_prefix;
                    DataRow[1] = query.table_number;
                    DataRow[2] = json.GetProperty("candidates")[0]
                                     .GetProperty("content")
                                     .GetProperty("parts")[0]
                                     .GetProperty("text")
                                     .GetString() ?? string.Empty;

                    dataTable.Rows.Add(DataRow);

                }
                catch (Exception)
                {
                    DataRow DataRow = dataTable.NewRow();

                    DataRow[0] = query.report_prefix;
                    DataRow[1] = query.table_number;
                    DataRow[2] = "Status Code 429";

                    dataTable.Rows.Add(DataRow);
                }

                await Task.Delay(TimeSpan.FromSeconds(10));
            }

            return dataTable;
        }
        #endregion

        #region "ChatGPT"
        public async Task<DataTable> RequestChatGPT()
        {
            string answer = string.Empty;

            DataTable dataTable = new();

            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("table_number", typeof(string));
            dataTable.Columns.Add("message_source", typeof(string));

            var openai = new OpenAIService(new OpenAiOptions
            {
                ApiKey = _settings.ApiKeyChatGPT!
            });

            List<ReportQuery> queries = GetQueries();

            foreach (var query in queries)
            {
                var completionRequest = await openai.ChatCompletion.CreateCompletion
                (
                new ChatCompletionCreateRequest
                {
                    Messages = new List<ChatMessage>
                    {
                        new ChatMessage
                        {
                            Role = "system",
                            Content = _settings.Context
                        },
                        new ChatMessage()
                        {
                            Role = "user",
                            Content = $"{_settings.Promt} {query.query}"
                        }
                    },
                    Model = Model.GPT4_Turbo
                }
                );

                if (completionRequest.Successful && completionRequest is not null)
                    answer = completionRequest.Choices.First().Message.Content!;

                DataRow DataRow = dataTable.NewRow();

                DataRow[0] = query.report_prefix;
                DataRow[1] = query.table_number;
                DataRow[2] = answer;

                dataTable.Rows.Add(DataRow);
            }
            return dataTable;
        }
        #endregion

        #region "Ollama"
        public async Task<DataTable> RequestOllama()
        {
            DataTable dataTable = new();

            dataTable.Columns.Add("Id", typeof(string));
            dataTable.Columns.Add("table_number", typeof(string));
            dataTable.Columns.Add("message_source", typeof(string));

            List<ReportQuery> queries = GetQueries();

            foreach (ReportQuery query in queries)
            {
                var body = new
                {
                    model = "llama3.1:8b",
                    prompt = $"{_settings.Promt} {query.query}" ,
                    stream = false,
                    format = new
                    {
                        type = "object",
                        properties = new
                        {
                            respuesta = new
                            {
                                type = "string"
                            }
                        }
                    },
                    options = new
                    {
                        temperature = 0.1,
                        num_predict = 1500
                    }
                };

                var jsonE = JsonSerializer.Serialize(body);

                try
                {
                    HttpClient httpClient = _clientFactory.CreateClient();
                    var response = await httpClient.PostAsJsonAsync(
                        _settings.UrlOllama,
                        body);


                    response.EnsureSuccessStatusCode();
                    var json = await response.Content.ReadFromJsonAsync<JsonElement>();

                    DataRow DataRow = dataTable.NewRow();

                    DataRow[0] = query.report_prefix;
                    DataRow[1] = query.table_number;
                    DataRow[2] = json.GetProperty("response").GetString() ?? string.Empty;

                    dataTable.Rows.Add(DataRow);

                }
                catch (Exception e)
                {
                    DataRow DataRow = dataTable.NewRow();

                    DataRow[0] = query.report_prefix;
                    DataRow[1] = query.table_number;
                    DataRow[2] = e.ToString();

                    dataTable.Rows.Add(DataRow);
                }
            }

            return dataTable;
        }


        #endregion

        #region "Ultility"
        private List<ReportQuery> GetQueries()
        {

            DataTable dataTable = _sqlFactoryRepository.ExecuteSelect($"SELECT LTRIM(RTRIM(report_prefix)) report_prefix, table_number, LTRIM(RTRIM(query)) query " +
                $"FROM report_queries WHERE [from] = 'query'");

            List<ReportQuery> reportQueries = ConvertDataTableToList<ReportQuery>(dataTable);

            return reportQueries;
        }

        public List<T> ConvertDataTableToList<T>(DataTable dataTable) where T : new()
        {
            List<T> result = new List<T>();

            foreach (DataRow row in dataTable.Rows)
            {
                T obj = new T();

                foreach (DataColumn column in dataTable.Columns)
                {
                    PropertyInfo prop = typeof(T).GetProperty(column.ColumnName);

                    if (prop != null && row[column] != DBNull.Value)
                    {
                        prop.SetValue(obj, Convert.ChangeType(row[column], prop.PropertyType), null);
                    }
                }

                result.Add(obj);
            }

            return result;
        }
        #endregion
    }
}
