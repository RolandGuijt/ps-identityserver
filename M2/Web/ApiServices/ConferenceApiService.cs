using Globomantics.Shared;

namespace Globomantics.ApiServices
{
    public class ConferenceApiService(IHttpClientFactory httpClientFactory) : IConferenceApiService
    {
        private readonly HttpClient _client = 
            httpClientFactory.CreateClient("conferences");

        public async Task<IEnumerable<ConferenceModel>?> GetAll()
        {
            return await _client
                .GetFromJsonAsync<IEnumerable<ConferenceModel>>("/conference");
        }

        public async Task<ConferenceModel?> GetById(int id)
        {
            return await _client
                .GetFromJsonAsync<ConferenceModel>($"/conference/{id}");
        }

        public async Task Add(ConferenceModel model)
        {
            await _client.PostAsJsonAsync("/conference", model);
        }
    }
}
