namespace Klinik.Basic.API.Shared
{
    public class ResultDto<T> where T : class
    {
        public T? Data { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }
        public bool Success { get; set; }
    }
}
