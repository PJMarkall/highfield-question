namespace HighfieldAPI.Models
{
    public class ResponseDto
    {
        public UserEntity[]? Users { get; set; }
        public AgePlusTwentyDTO[]? Ages { get; set; }
        public TopColoursDTO[]? TopColours { get; set; }
    }
}
