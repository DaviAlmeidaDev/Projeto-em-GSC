namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class OtimizaSellerPageRes<T>
    {
        public required List<T> Page { get; set; }
        public required int PageNumber { get; set; }
        public required int PageSize { get; set; }
        public required int PageCount { get; set; }
    }
}
