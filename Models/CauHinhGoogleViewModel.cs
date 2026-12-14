namespace HeThongVanBangSo.Models
{
    public class CauHinhGoogleViewModel
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string RedirectUri { get; set; } = string.Empty;
        public string OriginUri { get; set; } = string.Empty;
        public string ConsoleUrl { get; set; } = "https://console.cloud.google.com/apis/credentials";
        public bool DaCauHinh { get; set; }
    }
}
