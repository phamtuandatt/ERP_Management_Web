using ERP_Management_DAL.IRepository;
using ERP_Management_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ERP_Management_DAL.Repository
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly HttpClient _httpClient;

        public ProjectRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProjectDTO>> GetAllProjectsAsync()
        {
            // Giả sử Endpoint API của bạn là: api/projects
            var response = await _httpClient.GetFromJsonAsync<List<ProjectDTO>>("api/projects");
            return response ?? new List<ProjectDTO>();
        }
    }
}
