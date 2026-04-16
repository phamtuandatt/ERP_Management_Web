using ERP_Management_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP_Management_DAL.IRepository
{
    public interface IProjectRepository
    {
        Task<List<ProjectDTO>> GetAllProjectsAsync();
    }
}
