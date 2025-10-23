using Globomantics.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Globomantics.ApiServices
{
    public class ProposalApiService(IHttpClientFactory httpClientFactory) : IProposalApiService
    {
        private readonly HttpClient _client = httpClientFactory.CreateClient("conferences");

        public async Task<IEnumerable<ProposalModel>?> GetAll(int conferenceId)
        {
            return await _client.GetFromJsonAsync<IEnumerable<ProposalModel>>($"/proposal/all/{conferenceId}");
        }

        public async Task Add(ProposalModel model)
        {
            await _client.PostAsJsonAsync("proposal", model);
        }

        public async Task<ProposalModel?> Approve(int proposalId)
        {
            var resp =
                await _client.PutAsync($"/proposal/approve/{proposalId}", null);
            return await resp.Content.ReadFromJsonAsync<ProposalModel>();
        }
    }
}
