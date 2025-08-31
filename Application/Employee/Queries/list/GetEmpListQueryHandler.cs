using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Employee.Queries.list
{
    public class GetEmpListQuery : IRequest<List<Domain.Entities.Employee>>
    {
    }
    public class GetEmpListQueryHandler : IRequestHandler<GetEmpListQuery, List<Domain.Entities.Employee>>
    {
        private readonly Infrastructure.Data.AppDbContext _appDbContext;    
        public GetEmpListQueryHandler(Infrastructure.Data.AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<List<Domain.Entities.Employee>> Handle(GetEmpListQuery request, CancellationToken cancellationToken)
        {
            return  await _appDbContext.Employees.ToListAsync();

        }
    }
}
