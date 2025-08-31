using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Department.Queries.List
{

    public class GetDaptsQuery : IRequest<List<DepartmentDto>>
    {
    }

    public class DepartmentDto
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        public string DeptCode { get; set; }
        public string Description { get; set; }
    }


    public class GetDaptsQueryHandler : IRequestHandler<GetDaptsQuery, List<DepartmentDto>>
    {
        private readonly Infrastructure.Data.AppDbContext _appDbContext;
        public GetDaptsQueryHandler(Infrastructure.Data.AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<List<DepartmentDto>> Handle(GetDaptsQuery request, CancellationToken cancellationToken)
        {
            return await _appDbContext.Departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                DeptName = d.DeptName,
                DeptCode = d.DeptCode,
                Description = d.Description
            }).ToListAsync();

        
        }

        public async Task<List<DepartmentDto>> Handle( CancellationToken cancellationToken)
        {
            return await _appDbContext.Departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                DeptName = d.DeptName,
                DeptCode = d.DeptCode,
                Description = d.Description
            }).ToListAsync();


        }



    }

}
