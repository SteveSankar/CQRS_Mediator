using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Employee.Commands.Create
{
    public class CreateEmpCommand : IRequest<int>
    {
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string Email { get; init; }
        public DateTime DateOfBirth { get; init; }

    }
    public class CreateEmpCommandHandler : IRequestHandler<CreateEmpCommand, int>
    {
        private readonly Infrastructure.Data.AppDbContext _appDbContext;
        public CreateEmpCommandHandler(Infrastructure.Data.AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> Handle(CreateEmpCommand request, CancellationToken cancellationToken)
        {
            var empModel = new Domain.Entities.Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth,
                Salary = 10000,
                Position = "Developer"
            };
           await _appDbContext.Employees.AddAsync(empModel);
          await  _appDbContext.SaveChangesAsync();
            return empModel.Id;

        }
    }
}
