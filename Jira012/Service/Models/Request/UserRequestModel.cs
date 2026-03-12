using Newtonsoft.Json;

namespace Service.Models.Request
{
    public class UserRequestModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string Status { get; set; }
    }
}