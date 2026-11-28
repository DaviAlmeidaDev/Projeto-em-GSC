namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class GetAllBatchsDetailsReq
    {
        public int idUsuario { get; set; }
        public required int pageNumber { get; set; }
    }
}
