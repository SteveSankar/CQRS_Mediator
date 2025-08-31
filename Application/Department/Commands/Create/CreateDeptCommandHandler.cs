using Infrastructure.Data;
using MediatR;
using Domain.Entities;

namespace Application.Department.Commands.Create
{


    public class CreateDeptCommand : IRequest<int>
    {
        public string DeptName { get; init; }
        public string DeptCode { get; init; }
        public string Description { get; init; }
    }
    public class CreateDeptCommandHandler : IRequestHandler<CreateDeptCommand, int>
    {
        private readonly AppDbContext _appDbContext;

        public CreateDeptCommandHandler(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;

        }
        public async Task<int> Handle(CreateDeptCommand request, CancellationToken cancellationToken)
        {
            var deptModel = new Domain.Entities.Department
            {
                DeptName = request.DeptName,
                DeptCode = request.DeptCode,
                Description = request.Description
            };

           await _appDbContext.Departments.AddAsync(deptModel);
           await _appDbContext.SaveChangesAsync();
              return deptModel.Id;
        }

    }
}
