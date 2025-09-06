
namespace BussPassApi.ViewModels
{
    public class RouteVm
    {
        public int RouteId { get; set; }
        public string? RouteName { get; set; }
        public int Capacity { get; set; }
        public int Occupied { get; set; }
        public string? Time { get; set; }
    }
}
