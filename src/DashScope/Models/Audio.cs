namespace DashScope.Models
{
    public class AudioOptions
    {
        public string Voice { get; set; }
        public string Format { get; set; }
        public AudioOptions() { 
            Voice = "Cherry";
            Format = "wav";
        }
    }
}