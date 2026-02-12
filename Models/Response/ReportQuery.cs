namespace ChatGPT.Models.Response
{
    public class ReportQuery
    {
        public string? report_prefix { get; set; }
        public string? query { get; set; }
        public string? table_number { get; set; }
    }
}
