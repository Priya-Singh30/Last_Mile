using Newtonsoft.Json;
using System.Device.Location;

namespace SwiftTrack.Service
{
    public class DistanceService
    {
        private readonly HttpClient _httpClient;
        public DistanceService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        // 1️⃣ Pincode → Lat/Lng
        public async Task<(double lat, double lng)> GetLatLng(string pincode)
        {
            var url = $"https://api.postalpincode.in/pincode/{pincode}";
            var response = await _httpClient.GetStringAsync(url);
            dynamic data = JsonConvert.DeserializeObject(response);
            var po = data[0].PostOffice[0];
            return (
                Convert.ToDouble(po.Latitude),
                Convert.ToDouble(po.Longitude)
            );
        }
        // 2️⃣ Distance (KM)
        public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var locA = new GeoCoordinate(lat1, lon1);
            var locB = new GeoCoordinate(lat2, lon2);

            double distanceInMeters = locA.GetDistanceTo(locB);
            double distanceInKilometers = distanceInMeters / 1000.0;
            
            return distanceInKilometers;
        }
    }
}
