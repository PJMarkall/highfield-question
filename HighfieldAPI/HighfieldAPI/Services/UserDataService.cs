using HighfieldAPI.Models;
using Newtonsoft.Json;
using System.Diagnostics;

namespace HighfieldAPI.Services
{
    public class UserDataService
    {
        public static async Task<ResponseDto> GenerateUserData()
        {
            using (var client = new HttpClient())
            {
                try
                {
                    var result = new ResponseDto();
                    HttpResponseMessage response = await client.GetAsync("https://recruitment.highfieldqualifications.com/api/test");

                    var responseContent = await response.Content.ReadAsStringAsync();
                    var userData = JsonConvert.DeserializeObject<UserEntity[]>(responseContent);

                    result.Users = userData;
                    result.TopColours = CalculateTopColours(userData);
                    result.Ages = CalculateAges(userData);

                    return result;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return null;
                }
            }
        }

        private static TopColoursDTO[] CalculateTopColours(UserEntity[] userData)
        {
            var topColours =
                userData
                    .GroupBy(item => item.FavouriteColour)
                    .Select(group => new TopColoursDTO
                    {
                        Colour = group.Key,
                        Count = group.Count()
                    })
                    .OrderByDescending(item => item.Count).ThenBy(item => item.Colour)
                    .ToArray();
            return topColours;
        }

        private static AgePlusTwentyDTO[] CalculateAges(UserEntity[] userData)
        {
            return userData
                .Select(user =>
                {
                    var age = (int)((DateTime.UtcNow - user.DOB.Date).TotalDays / 365.242199);
                    return new AgePlusTwentyDTO
                    {
                        UserId = user.Id,
                        OriginalAge = age,
                        AgePlusTwenty = age + 20
                    };
                })
                .ToArray();
        }
    }
}
